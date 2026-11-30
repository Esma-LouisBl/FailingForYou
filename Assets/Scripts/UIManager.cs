using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using JetBrains.Annotations;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    #region UI
    
    [SerializeField] private GameObject _hostUI, _clientMainUI, _hostMainUI, _crushCreationUI;
    [SerializeField] private GameObject _hostConnectionUI, _clientConnectionUI;
    

    [SerializeField]
    private GameObject _clientWaitingScreen;

    [Space(20)]

    [SerializeField] private GameObject _clothImage, _hairImage, _accessoriesImage, _faceImage, _crushImage;
    [SerializeField] private List<Sprite> _crushSprites = new List<Sprite>();
    [SerializeField] public Image _hairDestockImage, _faceDestockImage, _accessoriesDestockImage, _clothesDestockImage;
    [SerializeField] private GameObject _partHair, _partFace, _partAccessorie, _partClothe;
    [SerializeField] private GameObject _cabinePoupee;
    public GameObject crushCreationUI, crushCreationPC, intropresenter, codeBackgroundImage;
    public TextMeshProUGUI codeTextBackground;
    public GameObject choseCrushPart;
    
    

    #endregion

    #region OtherSerializeFields

    
    [SerializeField]  private GameManagerNetwork _gameManagerNetwork;
    


    [SerializeField] private InputActionReference _return;
    [SerializeField] private InputActionReference _space;
    [SerializeField] private InputActionReference _touchScreen;
    [SerializeField] private InputActionReference _asterisk;

    [SerializeField] private Button _deselectionButton;
    [SerializeField] private TMP_InputField _nameEntered;
    
    #endregion

    #region Managers
    
    [SerializeField] private HostConnectionUIManager  _hostConnectionUIManager;
    [SerializeField] private ClientConnectionUIManager _clientConnectionUIManager;
    public MiniGameUIManager miniGameUIManager;
    
    #endregion
    
    public Enums.SelectedUI selectedUI;
    private string _selectedCharacterName;
    private bool _canSelectName = true; //false when player selected its name (local)



    #region inputSystem
    
    private void OnEnable()
    {
        _return.action.started += Return;
        _space.action.started += Space;
        _touchScreen.action.started += TouchScreen;
        _asterisk.action.started += Asterisk;
    }
    
    private void OnDisable()
    {
        _return.action.started -= Return;
        _space.action.started -= Space;
        _touchScreen.action.started -= TouchScreen;
        _asterisk.action.started -= Asterisk;
    }
    
    private void Space(InputAction.CallbackContext obj)
    {
        switch (selectedUI)
        {
            case Enums.SelectedUI.hostConnectionUIWelcome :
                _hostConnectionUIManager.HideHostConnectionUIWelcome();
                _hostConnectionUIManager.ShowHostConnectionUIMenu();
                break;
            case Enums.SelectedUI.clientConnectionUIWelcome :
                SwitchOnCodeUI();
                break;
        }
    }

    private void TouchScreen(InputAction.CallbackContext obj)
    {
        switch (selectedUI)
        {
            case Enums.SelectedUI.clientConnectionUIWelcome :
                SwitchOnCodeUI();
                break;
        }
    }

    private void Return(InputAction.CallbackContext obj)
    {
        switch (selectedUI)
        {
            case Enums.SelectedUI.hostConnectionUIConnecting :
                //not implemented
                break;
            case Enums.SelectedUI.hostConnectionUICredits :
                _hostConnectionUIManager.HideHostConnectionUICredits();
                _hostConnectionUIManager.ShowHostConnectionUIMenu();
                break;
            case Enums.SelectedUI.hostConnectionUIMenu :
                _hostConnectionUIManager.HideHostConnectionUIMenu();
                _hostConnectionUIManager.ShowHostConnectionUIWelcome();
                break;
            case Enums.SelectedUI.hostConnectionUIOptions :
                _hostConnectionUIManager.HideHostConnectionUIOptions();
                _hostConnectionUIManager.ShowHostConnectionUIMenu();
                break;
            case Enums.SelectedUI.hostConnectionUIWelcome :
                break;
        }
    }

    private void Asterisk(InputAction.CallbackContext obj)
    {
        FindFirstObjectByType<DebugManager>().ShowHideDebugUI();
    }
    
    #endregion

    public void SwitchOnCharacterSelectionUI()
    {
        _clientConnectionUIManager.HideClientConnectionUIQRCode();
        _clientConnectionUIManager.HideClientConnectionUICode();
        _clientConnectionUIManager.ShowClientConnectionUICharacterSelection();
    }
    
    public void SwitchOnHostConnectingUI()
    {
        _gameManagerNetwork.sceneManager.UpdateScene(Enums.MiniGamePlace.tv, Enums.MiniGameGenre.none, Enums.MiniGameType.none);
        _gameManagerNetwork.sceneManager.ShowConnectingAssets();
        _gameManagerNetwork.sceneManager.SwitchOnCamera(2);

        _hostConnectionUIManager.HideHostConnectionUIMenu();
        _hostConnectionUIManager.ShowHostConnectionUIConnecting();
    }
    
    public void SwitchOnHostOptionsUIFromMenu()
    {
        _hostConnectionUIManager.HideHostConnectionUIMenu();
        _hostConnectionUIManager.ShowHostConnectionUIOptions();
        selectedUI = Enums.SelectedUI.hostConnectionUIOptions;
    }

    public void SwitchOnCreditsUI()
    {
        _hostConnectionUIManager.HideHostConnectionUIMenu();
        _hostConnectionUIManager.ShowHostConnectionUICredits();
        selectedUI =  Enums.SelectedUI.hostConnectionUICredits;
    }

    private void SwitchOnCodeUI()
    {
        _clientConnectionUIManager.HideClientConnectionUIWelcome();
        _clientConnectionUIManager.ShowClientConnectionUICode();
    }
    
    public void SwitchOnNameSelectionUI()
    {
        _clientConnectionUIManager.HideClientConnectionUICharacterSelection();
        _clientConnectionUIManager.ShowClientConnectionUINameSelection();  
    }

    public void SwitchOnClientConnectingUI()
    {
        _clientConnectionUIManager.HideClientConnectionUINameSelection();
        _clientConnectionUIManager.ShowClientConnectionUIConnecting();
    }
    
    public void ShowConnectionUI()
    {
        _hostConnectionUI.SetActive(true);
        _clientConnectionUI.SetActive(true);
    }

    public void HideConnectionUI()
    {
        _hostConnectionUI.SetActive(false);
        _clientConnectionUI.SetActive(false);
    }

    public void LeaveGame()
    {
        Application.Quit();
    }
    
    public void ShowHostUI()
    {
        _hostUI.SetActive(true);
        _clientMainUI.SetActive(false);
    }

    public void ShowClientMainUI()
    {
        _clientMainUI.SetActive(true);
        _hostUI.SetActive(false);
        
        _clientConnectionUI.SetActive(false);
    }

    #region MiniGame

    public void UpdateTimer(int time)
    {
        miniGameUIManager.UpdateTimer(time);
    }
    public void UpdateMiniGameUIHost(MiniGameData miniGame)
    {
        miniGameUIManager.UpdateMiniGameUIHost(miniGame);
        _hostMainUI.SetActive(true);
    }
    public void UpdateMiniGameUIClient(MiniGameData miniGame)
    {
        HideConnectionUI();
        ShowClientMainUI();
        miniGameUIManager.UpdateMiniGameUIClient(miniGame);
        _clientWaitingScreen.SetActive(false);
    }

    public void ShowHostVotingPhase(bool fourPlayers, string ans1, string ans2, string ans3, string ans4)
    {
        _hostMainUI.SetActive(false);
        miniGameUIManager.ShowHostVotingPhase(fourPlayers, ans1, ans2, ans3, ans4);
    }

    public void ShowClientVotingArea(string answer1, string answer2, string answer3)
    {
        miniGameUIManager.ShowClientVotingArea(answer1, answer2, answer3);
        _clientWaitingScreen.SetActive(false);
    }
    public void ShowHostMainUIWhilePlayersAreVoting()
    {
        miniGameUIManager.ShowHostMainUIWhilePlayersAreVoting();
        _hostMainUI.SetActive(true);
        // _hostTextAnswersRevelationUI.SetActive(false);
    }

    public void ShowMiniGameWinner(int answer1Votes, int answer2Votes, int answer3Votes, int answer4Votes)
    {
        miniGameUIManager.ShowMiniGameWinner(answer1Votes, answer2Votes, answer3Votes, answer4Votes);
        _hostMainUI.SetActive(false);
    
        StartCoroutine(ShowTokens(answer1Votes, answer2Votes, answer3Votes, answer4Votes));
    }

    private IEnumerator ShowTokens(int answer1Votes, int answer2Votes, int answer3Votes, int answer4Votes)
    {
        List<int> votes = new List<int>();
        votes.Add(0);
        votes.Add(answer1Votes);
        votes.Add(answer2Votes);
        votes.Add(answer3Votes);
        votes.Add(answer4Votes);

        if (votes[_randomOrderOfAnswersOnScreen[1]] > 0)    //check if the answer on top left on screen has votes
        {
            for (int i = 0; i < votes[_randomOrderOfAnswersOnScreen[1]]; i++)
            {
                _answer1VoteTokens[i].SetActive(true);
                yield return new WaitForSeconds(1f);
            }
        }
        if (votes[_randomOrderOfAnswersOnScreen[2]] > 0)    //check if the answer on top right on screen has votes
        {
            for (int i = 0; i < votes[_randomOrderOfAnswersOnScreen[2]]; i++)
            {
                _answer2VoteTokens[i].SetActive(true);
                yield return new WaitForSeconds(1f);
            }
        }
        if (votes[_randomOrderOfAnswersOnScreen[3]] > 0)    //check if the answer on bottom left on screen has votes
        {
            for (int i = 0; i < votes[_randomOrderOfAnswersOnScreen[3]]; i++)
            {
                _answer3VoteTokens[i].SetActive(true);
                yield return new WaitForSeconds(1f);
            }
        }
        if (_randomOrderOfAnswersOnScreen.Count > 4)
        {
            if (votes[_randomOrderOfAnswersOnScreen[4]] > 0)    //check if the answer on bottom right on screen has votes
            {
                for (int i = 0; i < votes[_randomOrderOfAnswersOnScreen[4]]; i++)
                {
                    _answer4VoteTokens[i].SetActive(true);
                    yield return new WaitForSeconds(1f);
                }
            }
        }
    }

    #region Tie

    public void ShowTieOnHost(List<int> playersInTie, List<string> playersInTieNames, string question)
    {
        miniGameUIManager.ShowTieOnHost(playersInTie, playersInTieNames, question);
        _hostMainUI.SetActive(true);
    }
    public void ShowTieOnClient(string tieQuestion)
    {
        miniGameUIManager.ShowTieOnClient(tieQuestion);
        _clientWaitingScreen.SetActive(false);
    }

    public void ShowTieWinner(int winnerNumber)
    {
        miniGameUIManager.ShowTieWinner(winnerNumber, _gameManagerNetwork.miniGameManager.playersInTie,
            _gameManagerNetwork.miniGameManager.collectedTieAnswers, _gameManagerNetwork.miniGameManager.currentTieQuestion.answer);
    }
    #endregion
    

    #endregion

    public void ShowWaitingScreenAndShutDownEverythingElse()
    {
        _clientWaitingScreen.SetActive(true);
        miniGameUIManager.ShowWaitingScreenAndShutDownEverythingElse();
    }

    #region CharacterSelection

    public void SetSelectedCharacter(string characterName) //Set a selected character when click on Button
    {
        _selectedCharacterName = characterName;
    }

    public void OnSelectCharacter() //When confirmed
    {
        switch (_selectedCharacterName)
        {
            case "Boubou" :
                _gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Boubou, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Bog" :
                _gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Bog, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Kouc" :
                _gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Kouc, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Pacc" :
                _gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Pacc, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Pito" :
                _gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Pito, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Kame" :
                _gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Kame, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
        }
    }

    public void ResetButtonCharacterSelection() //Deselect every buttons by selecting another
    {
        _deselectionButton.Select();
    }

    public void SelectName()
    {
        if (_nameEntered.text != "" && _canSelectName)
        {
            _canSelectName = false;
            _gameManagerNetwork.myLocalPlayer.RegisterName(_nameEntered.text, _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
            _gameManagerNetwork.myLocalPlayer.playerData.playerName = _nameEntered.text;
        }
    }
    
    #endregion

    public void OnSabotageClicked()
    {
        _gameManagerNetwork.myLocalPlayer.TryToSendASabotage(1);
    }
    
    #region LaunchGame

    public void OnLaunchGame()
    {
        _gameManagerNetwork.myLocalPlayer.SwitchOnServerRpc();
    }
    
    #endregion
    public void Hair(string part, int Numplayer, int indexCrushPart)
    {
        if (indexCrushPart == Numplayer - 1)
        {
            _hairImage.SetActive(true);
            _crushImage = _hairImage;
            _crushSprites = _gameManagerNetwork.crushCreationManager.hairSprites;
        }
    }

        public void Accesories(string part, int Numplayer, int indexCrushPart)
    {
        if (indexCrushPart == Numplayer - 1)
        {
           _accessoriesImage.SetActive(true);
            //IndicationDressCrush(part);
            
            _crushImage = _accessoriesImage;
            _crushSprites = _gameManagerNetwork.crushCreationManager.accessoriesSprites;
            
            
        }
    }

    public void Faces(string part, int Numplayer, int indexCrushPart)
    {
        if (indexCrushPart == Numplayer - 1)
        {
            _faceImage.SetActive(true);
            //IndicationDressCrush(part);

            _crushImage = _faceImage;
            _crushSprites = _gameManagerNetwork.crushCreationManager.facesSprites;
        }
    }

    public void Clothes(string part, int Numplayer, int indexCrushPart)
    {
        if (indexCrushPart == Numplayer - 1)
        {
            _clothImage.SetActive(true);
            //IndicationDressCrush(part);
            
            _crushImage = _clothImage;
            _crushSprites = _gameManagerNetwork.crushCreationManager.clothesSprites;
            
        }

    }
    public void SpriteCrush(Sprite crush, string part)
    {
        
        
        switch (part)
        {
            case "Hair":
                
                _hairDestockImage.sprite = crush;
                

                break;
            case "Accessories":

               _accessoriesDestockImage.sprite = crush;
               
                break;
            case "Faces":
               
                _faceDestockImage.sprite = crush;
                
                break;
            case "Clothes":
                
                _clothesDestockImage.sprite = crush;
                
                break;

        }
        
    }

    public void ShowPartsClients(string part)
    {
        switch (part)
        {
            case "Hair":
                _hairDestockImage.enabled = true;
                _partHair.SetActive(true);
                
                break;
            case "Accessories":
                _accessoriesDestockImage.enabled = true;
                _partAccessorie.SetActive(true);
                ;
                break;
            case "Faces":
                _faceDestockImage.enabled = true;
                _partFace.SetActive(true);
                
                break;
            case "Clothes":
                _clothesDestockImage.enabled = true;
                _partClothe.SetActive(true);
                
                break;
        }
    }

    
    public void CloseCrushCreationPC()
    {
        crushCreationPC.SetActive(false);
        codeBackgroundImage.SetActive(false);
    }

    public void ChangeCrushScreen()
    {
        intropresenter.SetActive(false);
        choseCrushPart.SetActive(true);
        codeTextBackground.text = "Créer ensemble la poupée !";
    }
    public void OpenCrushCreationPC()
    {
        
        crushCreationPC.SetActive(true);
        codeBackgroundImage.SetActive(true);
        


        codeBackgroundImage.SetActive(true);
        codeTextBackground.text = "Avant de commencer...";
        Invoke("ChangeCrushScreen", 5f);
    }
     

    public void OpenCrushCreation()
    {
        crushCreationUI.SetActive(true);
        
    }
    public void CloseCrushCreation()
    {
        crushCreationUI.SetActive(false);
    }


    public void OpenCabinePoupee()
    {
        Debug.Log("Open cabine poupe");
        _cabinePoupee.SetActive(false);
    }


    internal void SpriteCrush(object value, string partPlayer)
    {
        throw new System.NotImplementedException();
    }
}

    


