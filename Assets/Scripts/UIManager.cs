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

    //[SerializeField] private GameObject _clothImage, _hairImage, _accessoriesImage, _faceImage, _crushImage;
    [SerializeField] private List<Sprite> _crushSprites = new List<Sprite>();
    [SerializeField] public Image _frontHairDestockImage, _backHairDestockImage, _faceDestockImage, _accessoriesDestockImage, _frontClothesDestockImage, _backClothesDestockImage;
    [SerializeField] private GameObject _partHair, _partFace, _partAccessorie, _partClothe;
    [SerializeField] private GameObject _cabinePoupee;
    public GameObject crushCreationUI, crushCreationPC, intropresenter, codeBackgroundImage;
    [SerializeField] private GameObject _WaitPlayerPart;
    public TextMeshProUGUI codeTextBackground;
    public GameObject choseCrushPart;
    
    

    #endregion

    #region OtherSerializeFields

    
    public GameManagerNetwork gameManagerNetwork;
    


    [SerializeField] private InputActionReference _return;
    [SerializeField] private InputActionReference _space;
    [SerializeField] private InputActionReference _touchScreen;
    [SerializeField] private InputActionReference _asterisk;

    [SerializeField] private Button _deselectionButton;
    [SerializeField] private TMP_InputField _nameEntered;

    [Header("Player informations")]
    [SerializeField] [Tooltip("Where you see the player's money on mobile")]
    private TextMeshProUGUI _moneyTMP;

    [SerializeField]
    private GameObject _hintsUI;
    [SerializeField]
    private List<GameObject> _hints = new List<GameObject>();
    [SerializeField]
    private List<TextMeshProUGUI> _hintTexts = new List<TextMeshProUGUI>();
    private int _hintsToShow;
    
    #endregion

    #region Managers
    
    [SerializeField] private HostConnectionUIManager  _hostConnectionUIManager;
    public ClientConnectionUIManager clientConnectionUIManager;
    public MiniGameUIManager miniGameUIManager;
    
    #endregion
    
    public Enums.SelectedUI selectedUI;
    private string _selectedCharacterName;
    private bool _canSelectName = true; //false when player selected its name (local)

    private int _sabotageTargetPlayer = 0;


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
        clientConnectionUIManager.HideClientConnectionUIQRCode();
        clientConnectionUIManager.HideClientConnectionUICode();
        clientConnectionUIManager.ShowClientConnectionUICharacterSelection();
    }
    
    public void SwitchOnHostConnectingUI()
    {
        gameManagerNetwork.sceneManager.UpdateScene(Enums.MiniGamePlace.tv, Enums.MiniGameGenre.none, Enums.MiniGameType.none);
        gameManagerNetwork.sceneManager.ShowConnectingAssets();
        gameManagerNetwork.sceneManager.SwitchOnCamera(2);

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
        clientConnectionUIManager.HideClientConnectionUIWelcome();
        clientConnectionUIManager.ShowClientConnectionUICode();
    }
    
    public void SwitchOnNameSelectionUI()
    {
        clientConnectionUIManager.HideClientConnectionUICharacterSelection();
        clientConnectionUIManager.ShowClientConnectionUINameSelection();  
    }

    public void SwitchOnClientConnectingUI()
    {
        clientConnectionUIManager.HideClientConnectionUINameSelection();
        clientConnectionUIManager.ShowClientConnectionUIConnecting();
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
        _hintsUI.SetActive(false);
        foreach (var hint in _hints)
        {
            hint.SetActive(false);
        }

        for (int i = 0; i < _hintsToShow; i++)
        {
            _hints[i].SetActive(true);
        }
        _clientMainUI.SetActive(true);
        _hostUI.SetActive(false);
        
        _clientConnectionUI.SetActive(false);
    }

    public void AddHint(Hints hintToAdd, int numberOfHints)
    {
        _hintTexts[numberOfHints - 1].text = hintToAdd.sentence;
        string word = hintToAdd.wordEmphased;
        string text = _hintTexts[numberOfHints - 1].text;
        for (int i = 0; i < text.Length; i++)
        {
            bool notHere = false;
            if (text[i] == word[0])
            {
                var firstId = i;
                for (int j = 0; j < word.Length; j++) //check all the word
                {
                    if (text[i] != word[j])
                    {
                        notHere = true;
                    }

                    i++;
                }

                if (!notHere)
                {
                    i = firstId;
                    var secondId = i+word.Length;
                    _hintTexts[numberOfHints - 1].text = _hintTexts[numberOfHints - 1].text.Insert(secondId, "</b>");
                    _hintTexts[numberOfHints - 1].text = _hintTexts[numberOfHints - 1].text.Insert(firstId, "<b>");
                    break;
                }

                i = firstId;
            }
        }
        _hintsToShow++;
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
        miniGameUIManager.ShowTieWinner(winnerNumber, gameManagerNetwork.miniGameManager.playersInTie,
            gameManagerNetwork.miniGameManager.collectedTieAnswers, gameManagerNetwork.miniGameManager.currentTieQuestion.answer);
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
                gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Boubou, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Bog" :
                gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Bog, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Kouc" :
                gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Kouc, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Pacc" :
                gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Pacc, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Pito" :
                gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Pito, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
            case "Kame" :
                gameManagerNetwork.myLocalPlayer.TrySelectCharacter(Enums.CharacterName.Kame, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
                break;
        }
    }

    public void SelectName()
    {
        if (_nameEntered.text != "" && _canSelectName)
        {
            _canSelectName = false;
            gameManagerNetwork.myLocalPlayer.RegisterName(_nameEntered.text, gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
            gameManagerNetwork.myLocalPlayer.playerData.playerName = _nameEntered.text;
        }
    }
    
    #endregion

    public void OnSabotageClicked()
    {
        if (_sabotageTargetPlayer != 0)
        {
            if (_sabotageTargetPlayer >= gameManagerNetwork.myLocalPlayer.playerData.playerNumber)
            {
                gameManagerNetwork.myLocalPlayer.TryToSendASabotage(_sabotageTargetPlayer+1);
            }
            else
            {
                gameManagerNetwork.myLocalPlayer.TryToSendASabotage(_sabotageTargetPlayer);
            }
            DeselectOnClient();
        }
    }

    //Launched on clients after they earn money (and after they spend it)
    public void UpdateMoney()
    {
        _moneyTMP.text = gameManagerNetwork.myLocalPlayer.playerData.playerMoney +" $";
    }
    
    public void OnPlayerToSabotageClicked(int targetPlayer)
    {
        _sabotageTargetPlayer = targetPlayer;
    }
    
    #region LaunchGame

    public void OnLaunchGame()
    {
        gameManagerNetwork.myLocalPlayer.SwitchOnServerRpc();
    }
    /*
    #endregion
    public void Hair(string part, int Numplayer, int indexCrushPart)
    {
        if (indexCrushPart == Numplayer - 1)
        {
            _hairImage.SetActive(true);
            _crushImage = _hairImage;
            _crushSprites = _gameManagerNetwork.crushCreationManager.FrontHairSprites;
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
            _crushSprites = _gameManagerNetwork.crushCreationManager.FrontClothesSprites;
            
        }

    }
    */
    public void SpriteCrush(Sprite crush, string part)
    {
        
        
        switch (part)
        {
            case "Hair":
                
                _frontHairDestockImage.sprite = crush;
                

                break;
            case "Accessories":

               _accessoriesDestockImage.sprite = crush;
               
                break;
            case "Faces":
               
                _faceDestockImage.sprite = crush;
                
                break;
            case "Clothes":
                
                _frontClothesDestockImage.sprite = crush;
                
                break;
            case "HairBack":

                _backHairDestockImage.sprite = crush;

                break;
            case "ClothesBack":
                _backClothesDestockImage.sprite = crush;
                break;
        }
        
    }

    public void ShowPartsClients(string part)
    {
        switch (part)
        {
            case "Hair":
                _frontHairDestockImage.enabled = true;
                _backHairDestockImage.enabled = true;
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
                _frontClothesDestockImage.enabled = true;
                _backClothesDestockImage.enabled = true;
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
     
    public void WaitForCrushCreation()
    {
        _WaitPlayerPart.SetActive(true);
    }
    public void OpenCrushCreation()
    {
        crushCreationUI.SetActive(true);
        
    }
    public void CloseCrushCreation()
    {
        crushCreationUI.SetActive(false);
    }

    public void WaitForPlayerToCreateCrush()
    {
        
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
    public void DeselectOnClient()//Deselect every buttons by selecting another hidden one
    {
        _deselectionButton.Select();
    }
}




    #endregion