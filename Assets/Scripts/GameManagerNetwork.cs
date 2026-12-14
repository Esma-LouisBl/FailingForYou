using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using FishNet.Object;
using System.Collections;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManagerNetwork : NetworkBehaviour
{
    #region ScriptReferences

    public MiniGameManager miniGameManager;
    public CharacterManager characterManager;
    public UIManager uiManager;
    public SceneManager sceneManager;
    public SabotageManager sabotageManager;
    public CrushCreationManager crushCreationManager;
	

    #endregion

    #region Variables

    public List<PlayerNetwork> players;
    public PlayerNetwork myLocalPlayer;
    
    public Enums.GamePhase gamePhase;
    
    [SerializeField]    //Required for function ConfirmTextAnswer & ConfirmTieAnswer
    private TextMeshProUGUI _playerTextAnswer, _playerTieAnswer;
    
    [SerializeField]    //Required for function ConfirmVote
    private TextMeshProUGUI _answer1, _answer2, _answer3;
    private int _voteAnswerNumber;

    public bool playerIsWaiting;
    

    private Dictionary<int, int> _instanceIdRepertory = new Dictionary<int, int>();
    private Dictionary<int, string> _playerNames = new Dictionary<int, string>();
    private List<Enums.CharacterName> _selectedCharacters = new List<Enums.CharacterName>();

    private bool _canSelectCharacter = true; //false when player selected its character (local)
    
    public List<int> sabotagedPlayers = new List<int>();
    
    #region CharacterSelection
    
    [SerializeField]
    private TextMeshPro _player1NameText, _player2NameText, _player3NameText,  _player4NameText;
    [SerializeField]
    private List<Transform> _playerTransforms = new List<Transform>();
    [SerializeField]
    private GameObject _batPrefab, _bunnyPrefab, _chickenPrefab, _catPrefab, _chameleonPrefab, _axolotlPrefab;
    
    #endregion
    
    private int _rounds = 6;
    
    #endregion

    [SerializeField] private GameObject _sendButton; //Ref to unactive it
    private int _incrementalValue = 0;
    
    public void PlayGame()
    {

        uiManager.HideConnectionUI();
        HideClientConnection();
        crushCreationManager.StartCrush();
        

    }
    [ObserversRpc]
    public void HideClientConnection()
    {
        uiManager.HideConnectionUI();
    }
    
    
    public void AddPlayer(PlayerNetwork playerToAdd, int instanceIdReceived)
    {
        players.Add(playerToAdd);
        _incrementalValue++;
        //_instanceIdRepertory.Add(instanceIdReceived, _instanceIdRepertory.Count+1);
        
        //Debug
        // foreach (KeyValuePair<int, int> entry in _instanceIdRepertory)
        // {
        //     Debug.Log(entry.Key + " : " + entry.Value);
        // }
        
        playerToAdd.AssignMyPlayerNumber(_incrementalValue);//_instanceIdRepertory[instanceIdReceived]
        
        if (_selectedCharacters.Count > 0)
        {
            for (int i = 0; i < _selectedCharacters.Count; i++)
            {
                UpdateCharacterChosenOnClient(_selectedCharacters[i]);
            }
        }
        UpdateConnectingUIOnClient(players.Count);
    }
    
    public string GetPlayerName(int playerNumberToGet)
    {
        return _playerNames[playerNumberToGet];
    }
    
    /*
    public void SetPlayerNames()
    {
        SetPlayerNamesOnClient(_playerNames);
    }
    */

    [ObserversRpc]
    public void SetPlayerNamesOnClient(Dictionary<int, string> playerNames)
    {
        _playerNames = playerNames;
    }
    
    public void UpdateGamePhaseOnServer(Enums.GamePhase phase)
    {
        gamePhase = phase;
        UpdateGamePhaseLocally(gamePhase);
    }

    [ObserversRpc]
    public void UpdateGamePhaseLocally(Enums.GamePhase phase)
    {
        gamePhase = phase;
    }
    

    #region SendButton

    public void ResetVariablesOnStartMiniGame()
    {
        _playerTextAnswer.text = "";
        _playerTieAnswer.text = "";
        _answer1.text = "";
        _answer2.text = "";
        _answer3.text = "";
        _voteAnswerNumber = 1;

        playerIsWaiting = false;
        _sendButton.GetComponent<Button>().enabled = true;
    }
    
    // Used by a LOCAL GameManagerNetwork
    // When player click on the Send Button
    // The function that is trigger changes according to the current game phase
    public void SendButton()
    {
        switch (gamePhase)
        {
            case Enums.GamePhase.answeringQuestion:
                ConfirmTextAnswer();
                break;
            case Enums.GamePhase.voting:
                ConfirmVote();
                break;
            case Enums.GamePhase.tie:
                ConfirmTieAnswer();
                break;
        }
        miniGameManager.WaitingScreenOnClient();
        playerIsWaiting = true;
        _sendButton.GetComponent<Button>().enabled = false;
    }
    
    public void ConfirmTextAnswer()
    {
        string answer = _playerTextAnswer.text;
        myLocalPlayer.SendPlayerTextAnswer(answer, myLocalPlayer.playerData.playerNumber);
    }

    public void ConfirmTieAnswer()
    {
        //need to do some shenanigans in order to convert into float without bugs
        string s = _playerTieAnswer.text;
        s = Regex.Replace(_playerTieAnswer.text, @"[^0-9.,-]", "");
        s.Replace(",", ".");
        float answer = float.Parse(s);
        
        myLocalPlayer.SendPlayerTieAnswer(answer, myLocalPlayer.playerData.playerNumber);
    }

    public void ConfirmVote()
    {
        string votedAnswer = "";
        switch (_voteAnswerNumber)
        {
            case 1:
                votedAnswer = _answer1.text;
                break;
            case 2:
                votedAnswer = _answer2.text;
                break;
            case 3:
                votedAnswer = _answer3.text;
                break;
        }
        myLocalPlayer.SendPlayerTextVote(votedAnswer);
    }

    public void SetVote(int answerNumber)   //called by the three answer buttons
    {
        _voteAnswerNumber = answerNumber;
    }
    #endregion
    
    
    public void ReceivePlayerTextAnswer(string answer, int playerNumber)
    {
        miniGameManager.CollectTextAnswers(answer, playerNumber);
        
        //If all answers are collected :
        if (miniGameManager.collectedAnswers == players.Count)
        {
            miniGameManager.StartVotePhase();
        }
    }

    public void ReceivePlayerTieAnswer(float answer, int playerNumber)
    {
        //check if the answer has already been entered by someone else
        if (miniGameManager.collectedTieAnswers.Contains(answer))
        {
            miniGameManager.CollectTieAnswer(answer, playerNumber, true);
        }
        else
        {
            miniGameManager.CollectTieAnswer(answer, playerNumber, false);
        }
    }

    // [ObserversRpc]
    // private void CannotReceiveAnswer(int playerNumber)
    // {
    //     if (myLocalPlayer.playerData.playerNumber == playerNumber)
    //     {
    //         uiManager.ShowTieOnClientAfterBadAnswer();
    //     }
    // }
    public void ReceivePlayerTextVote(string votedAnswer, int playerNumber)
    {
        miniGameManager.CollectTextVotes(votedAnswer, playerNumber);
        
        //If all votes are collected :
        if (miniGameManager.collectedVotes == players.Count)
        {
            miniGameManager.MiniGameWinnerElection();
        }
    }

    public void RandomPartSelection(string part, List<Sprite> sprites, List<Sprite> backSprites)
    {
        int randomIndex = UnityEngine.Random.Range(0, 2);
        if (players.Count == 3)
        {
            uiManager.SpriteCrush(sprites[randomIndex], part);

            uiManager.SpriteCrush(backSprites[randomIndex], part + "Back");

        }
    }

    #region CharacterSelection

    public void CheckIfCharacterIsSelected(Enums.CharacterName characterName, int playerNumber) //Check if character called is already selected by a player
    {
        if (!_selectedCharacters.Contains(characterName))
        {
            _selectedCharacters.Add(characterName);
            //Show the player on Screen
            Instantiate(_batPrefab, _playerTransforms[playerNumber - 1].transform); //Temporary
            _playerTransforms[0].gameObject.SetActive(true);
            ReturnSelectedCharacter(characterName, playerNumber);
        }
        else
        {
            ReturnSelectedCharacter(Enums.CharacterName.None, playerNumber);
        }
    }

    [ObserversRpc]
    private void ReturnSelectedCharacter(Enums.CharacterName selectedCharacter, int playerNumber) //return to player and update its data if character is already selected
    {
        if (myLocalPlayer.playerData.playerNumber == playerNumber && _canSelectCharacter)
        {
            if (selectedCharacter == Enums.CharacterName.None)
            {
                uiManager.DeselectOnClient();
            }
            else
            {
                _canSelectCharacter = false;
                myLocalPlayer.playerData.character = selectedCharacter;
                uiManager.SwitchOnNameSelectionUI();
            }
        }
        else
        {
            uiManager.clientConnectionUIManager.UpdateCharacterChosen(selectedCharacter);
        }
    }

    public void RegisterNameOnServer(string playerName, int sentPlayerNumber)
    {
        _playerNames.Add(sentPlayerNumber, playerName);
        switch (sentPlayerNumber)
        {
            case 1:
                _player1NameText.text = playerName;
                break;
            case 2:
                _player2NameText.text = playerName;
                break;
            case 3:
                _player3NameText.text = playerName;
                break;
            case 4:
                _player4NameText.text = playerName;
                break;
        }
    }

    #endregion

    #region Sabotages
    
    public void ReceiveSabotage(int targetNumber)
    {
        if (!sabotagedPlayers.Contains(targetNumber))
        {
            ReturnIfSabotageWorked(true, targetNumber);
            sabotagedPlayers.Add(targetNumber);
        }
        else
        {
            ReturnIfSabotageWorked(false, targetNumber);
        }
    }

    [ObserversRpc]
    public void TransmitSabotage(int targetNumber)
    {
        sabotageManager.SelectSabotageToApply(targetNumber);
    }
    
    [ObserversRpc]
    private void ReturnIfSabotageWorked(bool sabotageWorked, int targetNumber) //Get the information if sabotage worked
    {
        if (targetNumber == myLocalPlayer.playerData.playerNumber)
        {
            switch (sabotageWorked)
            {
                case true:
                    myLocalPlayer.playerData.playerSabotages -= 1;
                    break;
                case false:
                    break;
            }
        }
    }

    #endregion

    [ObserversRpc]
    public void UpdateConnectingUIOnClient(int playersConnected)
    {
        uiManager.clientConnectionUIManager.UpdateClientConnectingUI(playersConnected);
    }

    [ObserversRpc]
    public void UpdateCharacterChosenOnClient(Enums.CharacterName characterName)
    {
        uiManager.clientConnectionUIManager.UpdateCharacterChosen(characterName);
    }
}
