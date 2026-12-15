using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet.CodeGenerating;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;
using Random = UnityEngine.Random;

public class MiniGameManager : NetworkBehaviour
{
    #region Variables

    public List<MiniGameData> miniGamesDrawn = new List<MiniGameData>();
    [SerializeField]
    public List<MiniGameData> allMiniGames = new List<MiniGameData>();
    [SerializeField]
    public List<MiniGameData> tieQuestions = new List<MiniGameData>();
    public MiniGameData currentTieQuestion;
    
    public int amountOfMiniGames = 3;

    public int time = 60;
    private bool _timerIsOn;
    
    // This list stocks text answers ordered like the players (textAnswers[2] -> player2's answer)
    [AllowMutableSyncType]
    public SyncList<string> textAnswers = new();
    public Dictionary<string, int> votes = new Dictionary<string, int>();

    public int collectedAnswers, collectedVotes;
    
    public List<int> playersInTie = new List<int>();
    public List<float> collectedTieAnswers = new List<float>(); //list of answers ordered like players
    
    //ABOUT HINTS
    [SerializeField] private List<Hints> _allHints;
    private List<Enums.ItemCategory> _crushTastes = new List<Enums.ItemCategory>();

    #endregion
    
    #region ScriptReferences

    [SerializeField]
    private UIManager _uiManager;
    [SerializeField]
    private GameManagerNetwork _gameManagerNetwork;

    #endregion

    private void Start()
    {
        textAnswers.GetCollection(true).Capacity = 5;
        for (int i = 0; i < 5; i++)
        {
            textAnswers.Add("");
        }
    }

    public void SendGamePhaseToGameManagerNetwork(Enums.GamePhase phase)
    {
        _gameManagerNetwork.UpdateGamePhaseOnServer(phase);
    }
    
    //Add to miniGamesDrawn [numberOfMiniGames -> depends if short or long game] from _allMiniGames
    public void ChooseMiniGames(int numberOfMiniGames)
    {
        for (int i = 0; i < numberOfMiniGames; i++)
        {
            int r = Random.Range(0, allMiniGames.Count);
            miniGamesDrawn.Add(allMiniGames[r]);
            allMiniGames.RemoveAt(r); //we don't want two times the same question in the game
        }
    }

    public void StartMiniGame()
    {
        if (_gameManagerNetwork.sabotagedPlayers.Count != 0)
        {
            foreach (int playerTargeted in _gameManagerNetwork.sabotagedPlayers) //Send sabotages to targeted players
            {
                _gameManagerNetwork.TransmitSabotage(playerTargeted);
            }
            _gameManagerNetwork.sabotagedPlayers.Clear(); //Clear the list after sabotages have been sent
        }
        SetMiniGame(miniGamesDrawn[0]);
        miniGamesDrawn.RemoveAt(0);
        
        // Reset some variables here
        for (int i = 0; i < 5; i++)
        {
            textAnswers[i] = "";
        }

        collectedAnswers = 0;
    }
    
    public void SetMiniGame(MiniGameData miniGame)
    {
        _uiManager.ShowHostUI();
        _uiManager.HideConnectionUI();
        _uiManager.UpdateMiniGameUIHost(miniGame);
        
        SetSabotageUIOnClient(_gameManagerNetwork.players.Count);

        time = 60;
        _timerIsOn = true;
        StartCoroutine(Timer());

        SendGamePhaseToGameManagerNetwork(Enums.GamePhase.answeringQuestion);
        
        LaunchMiniGameToClient(miniGame);
    }

    public void SetCrushTastes()
    {
        int r = Random.Range(0, 2);
        if (r == 0) {_crushTastes.Add(Enums.ItemCategory.sweet);}
        else {_crushTastes.Add(Enums.ItemCategory.salted);}
        r = Random.Range(0, 2);
        if (r == 0) {_crushTastes.Add(Enums.ItemCategory.hot);}
        else {_crushTastes.Add(Enums.ItemCategory.cold);}
        r = Random.Range(0, 2);
        if (r == 0) {_crushTastes.Add(Enums.ItemCategory.fat);}
        else {_crushTastes.Add(Enums.ItemCategory.healthy);}
    }

    private IEnumerator Timer()
    {
        time = 60;
        for (int i = 0; i < 41; i++)
        {
            if (time == 0)
            {
                ForceClientsToSend();
                _timerIsOn = false;
            }
            for (int j = 0; j < 10; j++)
            {
                if (_timerIsOn)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                else
                {
                    break;
                }
            }

            if (_timerIsOn)
            {
                time--;
                _uiManager.UpdateTimer(time);

                if (time < 11)
                {
                    _gameManagerNetwork.soundManager.PlaySound(Enums.Sound.bip);
                }
            }
        }

        yield return null;
    }

    [ObserversRpc]
    public void ForceClientsToSend()
    {
        if (!_gameManagerNetwork.playerIsWaiting)
        {
            _gameManagerNetwork.SendButton();
        }
    }
    
    [ObserversRpc]
    public void LaunchMiniGameToClient(MiniGameData miniGame)
    {
        _gameManagerNetwork.ResetVariablesOnStartMiniGame();
        _uiManager.UpdateMiniGameUIClient(miniGame);
    }

    public void CollectTextAnswers(string answer, int playerNumber)
    {
        collectedAnswers++;
        textAnswers[playerNumber] = answer;
    }


    #region Vote

    public void StartVotePhase()
    {
        _timerIsOn = false;
        time = 60;
        _uiManager.UpdateTimer(time);
        collectedVotes = 0; //variable reset
        votes.Clear();
        for (int i = 1; i < textAnswers.Count; i++)
        {
            votes.Add(textAnswers[i], 0);
        }
        
        SendGamePhaseToGameManagerNetwork(Enums.GamePhase.voting);
        StartVotePhaseHost();
        StartCoroutine(WaitBeforeVoteOnClient()); 
    }

    private IEnumerator WaitBeforeVoteOnClient()
    {
        if (_gameManagerNetwork.players.Count < 4)
        {
            yield return new WaitForSeconds(textAnswers[1].Length/20f + textAnswers[2].Length/20f + textAnswers[3].Length/20f +3f);
            StartVotePhaseToClient(textAnswers[1], textAnswers[2], textAnswers[3], textAnswers[4]);
        }
        else
        {
            yield return new WaitForSeconds(textAnswers[1].Length/20f + textAnswers[2].Length/20f + textAnswers[3].Length/20f + textAnswers[4].Length/20f +4f);
            StartVotePhaseToClient(textAnswers[1], textAnswers[2], textAnswers[3], textAnswers[4]);
        }

        _uiManager.ShowHostMainUIWhilePlayersAreVoting();
    }
    
    public void StartVotePhaseHost()
    {
        if (_gameManagerNetwork.players.Count < 4)
        {
            _uiManager.ShowHostVotingPhase(false, textAnswers[1], textAnswers[2], textAnswers[3], textAnswers[4]);
        }
        else
        {
            _uiManager.ShowHostVotingPhase(true, textAnswers[1], textAnswers[2], textAnswers[3], textAnswers[4]);
        }
    }

    [ObserversRpc]
    public void StartVotePhaseToClient(string answer1, string answer2, string answer3, string answer4)
    {
        _gameManagerNetwork.playerIsWaiting = false;
        switch (_gameManagerNetwork.myLocalPlayer.playerData.playerNumber)
        {
            case 1:
                _uiManager.ShowClientVotingArea(answer2, answer3, answer4);
                break;
            case 2:
                _uiManager.ShowClientVotingArea(answer1, answer3, answer4);
                break;
            case 3:
                _uiManager.ShowClientVotingArea(answer1, answer2, answer4);
                break;
            case 4:
                _uiManager.ShowClientVotingArea(answer1, answer2, answer3);
                break;
        }
    }

    public void CollectTextVotes(string answerVoted, int playerNumber)
    {
        collectedVotes++;
        votes[answerVoted]++;
        
        if (collectedVotes == 1)
        {
            _timerIsOn = true;
            StartCoroutine(Timer());
        }
    }

    public void MiniGameWinnerElection()
    {
        _timerIsOn = false;
        time = 60;
        _uiManager.UpdateTimer(time);
        
        Dictionary<int, int> ranking = new Dictionary<int, int>();  //acts like a podium : the first int is the PLAYER, the second int is the RANK associated
        ranking.Clear();
        int votesToCheck = 3; //maximum of votes to check while ranking the players
        int occupiedPlaces = 0; //just to know where are we when ranking the players
        bool occupiedPlacesHasChanged = false;
        
        List<int> votesOrdered = new List<int>();
        votesOrdered.Clear();
        for (int i = 0; i < 5; i++) //lists initialization
        {
            votesOrdered.Add(0);
        }

        //this for loop orders all the votes like textAnswers (so 1 is for player1 etc.)
        for (int i = 0; i < textAnswers.Count; i++)
        {
            if (votes.ContainsKey(textAnswers[i]))
            {
                votesOrdered[i] = votes[textAnswers[i]];
            }
        }

        while (ranking.Count < _gameManagerNetwork.players.Count)
        {
            for (int i = 1; i < votesOrdered.Count; i++)
            {
                if (votesOrdered[i] == votesToCheck)
                {
                    ranking.Add(i, occupiedPlaces+1);
                    occupiedPlacesHasChanged = true;
                }
            }

            if (occupiedPlacesHasChanged)
            {
                occupiedPlaces++;
            }
            votesToCheck--;
        }

        //check if there are ties
        for (int i = 1; i <= 4; i++)     //we check for all the 4 possible ranks
        {
            playersInTie.Clear();
            foreach (var values in ranking)
            {
                if (values.Value == i)  //if someone is in that rank, we add em to playersInTie
                {
                    playersInTie.Add(values.Key);
                }
            }

            if (playersInTie.Count >= 1) //if there are multiple people on the same rank, there is a tie OR there is a person
            {                            //who is alone but superior to the others, so the inferior ties aren't important
                break;
            }
        }

        _uiManager.ShowMiniGameWinner(votesOrdered[1], votesOrdered[2], votesOrdered[3], votesOrdered[4]);
        
        
        foreach (var player in ranking)     //attribute rewards
        {
            if (playersInTie.Count < 2)
            {
                if (_gameManagerNetwork.players.Count == 4){SendPlayerReward(true, player.Key, player.Value);}
                else{SendPlayerReward(false, player.Key, player.Value);}
            }
            else
            {
                if (!playersInTie.Contains(player.Key))
                {
                    if (_gameManagerNetwork.players.Count == 4){SendPlayerReward(true, player.Key, player.Value);}
                    else{SendPlayerReward(false, player.Key, player.Value);}
                }
            }
        }
        if (playersInTie.Count > 1)
        {
            StartCoroutine(WaitBeforeTie());
        }
        else
        {
            FinishMiniGame();
        }
    }

    [ObserversRpc]
    private void SendPlayerReward(bool fourPlayers, int playerNumber, int reward)
    {
        if (_gameManagerNetwork.myLocalPlayer.playerData.playerNumber == playerNumber)
        {
            switch (reward)
            {
                case 1:
                    _gameManagerNetwork.myLocalPlayer.playerData.playerMoney += 3;
                    AskForHint(playerNumber);
                    break;
                case 2:
                    _gameManagerNetwork.myLocalPlayer.playerData.playerMoney += 3;
                    break;
                case 3:
                    _gameManagerNetwork.myLocalPlayer.playerData.playerMoney += 2;
                    if (!fourPlayers){_gameManagerNetwork.myLocalPlayer.playerData.playerSabotages++;} //earn a sabotage
                    break;
                case 4:
                    _gameManagerNetwork.myLocalPlayer.playerData.playerMoney += 1;
                    _gameManagerNetwork.myLocalPlayer.playerData.playerSabotages++;
                    break;
            }
            
            _uiManager.UpdateMoney();
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void AskForHint(int playerNumber)
    {
        Hints hintToSend = ScriptableObject.CreateInstance<Hints>();
        foreach (var hint in _allHints)
        {
            if (_crushTastes.Contains(hint.category))
            {
                hintToSend = hint;
                _allHints.Remove(hint);
                break;
            }
        }
        EarnHint(playerNumber, hintToSend);
    }

    [ObserversRpc]
    public void EarnHint(int playerNumber, Hints hint)
    {
        if (_gameManagerNetwork.myLocalPlayer.playerData.playerNumber == playerNumber)
        {
            _gameManagerNetwork.myLocalPlayer.playerData.hints.Add(hint);
            _uiManager.AddHint(hint, _gameManagerNetwork.myLocalPlayer.playerData.hints.Count); //to update it on UI
        }
    }

    private IEnumerator WaitBeforeTie()
    {
        yield return new WaitForSeconds(5f);
        Tie();
    }
    public void Tie()
    {
        collectedAnswers = 0;
        collectedTieAnswers.Clear(); //reset variable
        for (int i = 0; i < 5; i++) //list init
        {
            collectedTieAnswers.Add(0);
        }
        SendGamePhaseToGameManagerNetwork(Enums.GamePhase.tie);
        currentTieQuestion = tieQuestions[Random.Range(0, tieQuestions.Count)];

        StartTieOnClient(playersInTie, currentTieQuestion.question);
        List<string> playersNames = new List<string>(); //to get players in tie names
        playersNames.Clear();
        for (int i = 0; i < playersInTie.Count; i++)
        {
            Debug.Log("num de joueur en tie : " + playersInTie[i]);
            playersNames.Add(_gameManagerNetwork.GetPlayerName(i+1));
        }
        _uiManager.ShowTieOnHost(playersInTie, playersNames, currentTieQuestion.question);
    }

    [ObserversRpc]
    public void StartTieOnClient(List<int> playersConcerned, string question)
    {
        if (playersConcerned.Contains(_gameManagerNetwork.myLocalPlayer.playerData.playerNumber)) //to launch only on concerned players
        {
            _gameManagerNetwork.playerIsWaiting = false;
            _uiManager.ShowTieOnClient(question);
        }
    }

    public void CollectTieAnswer(float answer, int playerNumber, bool alreadyPicked)
    {
        collectedAnswers++;
        if (alreadyPicked)
        {
            collectedTieAnswers[playerNumber] = -67.67f;    //Special value to identify easily an answer already entered
        }
        else
        {
            collectedTieAnswers[playerNumber] = answer;
        }

        if (collectedAnswers == 1)
        {
            _timerIsOn = true;
            StartCoroutine(Timer());
        }
        
        if (collectedAnswers == playersInTie.Count)
        {
            TieWinnerElection();
            _timerIsOn = false;
            time = 60;
            _uiManager.UpdateTimer(time);
        }
    }

    public void TieWinnerElection()
    {
        int winner = playersInTie[0];
        float closerAnswer = collectedTieAnswers[playersInTie[0]];
        for (int i = 1; i < collectedTieAnswers.Count; i++)
        {
            if (collectedTieAnswers[i] != -67.67f) //Detect if the answer has already been entered by someone faster
            {
                if (Math.Abs(currentTieQuestion.answer - collectedTieAnswers[i]) < Math.Abs(currentTieQuestion.answer - closerAnswer) && playersInTie[i-1] > 0)
                {
                    winner = i;
                    closerAnswer = collectedTieAnswers[i];
                }
            }
        }
        
        _uiManager.ShowTieWinner(winner);
        
        //send rewards to those who cannot receive it yet
        if (_gameManagerNetwork.players.Count == 4) { SendPlayerReward(true, winner, 1);}
        else {SendPlayerReward(false, winner, 1);}
        playersInTie.Remove(winner);
        if (_gameManagerNetwork.players.Count == 4)
        {
            foreach (var player in playersInTie)
            {
                SendPlayerReward(true, player, 2);
            }
        }
        else
        {
            foreach (var player in playersInTie)
            {
                SendPlayerReward(false, player, 2);
            }
        }
        Invoke(nameof(FinishMiniGame), 4f);
    }

    public void FinishMiniGame()
    {
        //var reset
        for (int i = 0; i < 5; i++)
        {
            textAnswers[i] = "";
        }
        votes.Clear(); 
        
        Invoke(nameof(StartMiniGame), 5f);//Temporary
    }

    #endregion

    public void WaitingScreenOnClient()
    {
        _uiManager.ShowWaitingScreenAndShutDownEverythingElse();
    }

    [ObserversRpc]
    public void SetSabotageUIOnClient(int playersCount)
    {
        _uiManager.miniGameUIManager.SetSabotageUI(playersCount);
    }
}
