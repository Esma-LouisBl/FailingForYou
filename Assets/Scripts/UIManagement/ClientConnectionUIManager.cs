using UnityEngine;
using UnityEngine.UI;

public class ClientConnectionUIManager : MonoBehaviour
{
    [SerializeField] private GameObject _clientConnectionUICode, _clientConnectionUIQRCode, _clientConnectionUICharacterSelection, _clientConnectionUINameSelection, _clientConnectionUIWelcome, _clientConnectionUIConnecting;
    [SerializeField] private GameObject _launchGameButton, _player1ConnectedSlot, _player2ConnectedSlot, _player3ConnectedSlot, _player4ConnectedSlot;
    [SerializeField] private Button _BoubouButton, _BogButton, _KoucButton, _PaccButton, _PitoButton, _KameButton;
    [SerializeField] UIManager _uiManager;
    
    public void HideClientConnectionUIQRCode()
    {
        _clientConnectionUIQRCode.SetActive(false);
    }
    
    public void HideClientConnectionUICode()
    {
        _clientConnectionUICode.SetActive(false);
    }
    
    public void HideClientConnectionUIWelcome()
    {
        _clientConnectionUIWelcome.SetActive(false);
    }
    
    public void HideClientConnectionUICharacterSelection()
    {
        _clientConnectionUICharacterSelection.SetActive(false);
    }
    
    public void HideClientConnectionUINameSelection()
    {
        _clientConnectionUINameSelection.SetActive(false);
    }
    
    public void ShowClientConnectionUICode()
    {
        _clientConnectionUICode.SetActive(true);
        _uiManager.selectedUI = Enums.SelectedUI.clientConnectionUICode;
    }
    
    public void ShowClientConnectionUICharacterSelection()
    {
        _clientConnectionUICharacterSelection.SetActive(true);
    }
    
    public void ShowClientConnectionUINameSelection()
    {
        _clientConnectionUINameSelection.SetActive(true);
    }
    
    public void ShowClientConnectionUIConnecting()
    {
        _clientConnectionUIConnecting.SetActive(true);
    }

    public void UpdateClientConnectingUI(int playersConnected)
    {
        if (playersConnected >= 1)
        {
            _player1ConnectedSlot.GetComponent<RawImage>().color = Color.darkBlue;
            if (playersConnected >= 2)
            {
                _player2ConnectedSlot.GetComponent<RawImage>().color = Color.darkBlue;
                if (playersConnected >= 3)
                {
                    if (_uiManager.gameManagerNetwork.myLocalPlayer.playerData.playerNumber == 1)
                    {
                        _launchGameButton.SetActive(true);
                    }
                    _player3ConnectedSlot.GetComponent<RawImage>().color = Color.darkBlue;
                    if (playersConnected >= 4)
                    {
                        _player4ConnectedSlot.GetComponent<RawImage>().color = Color.darkBlue;
                    }
                }
            }
        }
    }
    
    public void UpdateCharacterChosen(Enums.CharacterName selectedCharacter)
    {
        switch (selectedCharacter)
        {
            case Enums.CharacterName.Boubou :
                _BoubouButton.enabled = false;
                break;
            case Enums.CharacterName.Bog :
                _BogButton.enabled = false;
                break;
            case Enums.CharacterName.Kouc :
                _KoucButton.enabled = false;
                break;
            case Enums.CharacterName.Pacc :
                _PaccButton.enabled = false;
                break;
            case Enums.CharacterName.Pito :
                _PitoButton.enabled = false;
                break;
            case Enums.CharacterName.Kame :
                _KameButton.enabled = false;
                break;
        }
    }
}
