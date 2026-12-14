using System;
using System.Collections;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerNetwork : NetworkBehaviour
{
    #region ScriptReferences

    public GameManagerNetwork gameManagerNetwork;
    public PlayerData playerData;

    #endregion

    private int _instanceId;
    #region Initilization
    
    private void Awake()
    {
        gameManagerNetwork = FindFirstObjectByType<GameManagerNetwork>();
    }

    private void Start()
    {
        StartCoroutine(StartWithDelay());

        GetGameManagerNetworkLocally();
    }
    
    private new IEnumerator StartWithDelay() //Start after a delay to avoid trying to get an uncreated asset
    {
        yield return new WaitForSeconds(0.1f);
        if (IsOwner)
        {
            _instanceId = FindFirstObjectByType<NetworkManager>().ClientManager.GetInstanceID();
            RegisterPlayerOnServer(_instanceId);
        }
    }

    #endregion

    // The function below is useful to let the mobiles use the GameManagerNetwork
    // For example when we want to use OnClick with a button, we need to assign a GameObject from the hierarchy
    // (PlayerNetwork is not available in the hierarchy cause it is spawned later in game)
    public void GetGameManagerNetworkLocally()
    {
        if (IsOwner)
        {
            gameManagerNetwork = FindFirstObjectByType<GameManagerNetwork>();
            gameManagerNetwork.myLocalPlayer = this;
            gameManagerNetwork.uiManager.SwitchOnCharacterSelectionUI(); //Update UI
            gameManagerNetwork.uiManager.selectedUI = Enums.SelectedUI.clientConnectionUICode;
        }
    }

    [ServerRpc]
    public void SendPlayerTextAnswer(string answer, int playerNumber)
    {
        gameManagerNetwork.ReceivePlayerTextAnswer(answer, playerNumber);
    }

    [ServerRpc]
    public void SendPlayerTieAnswer(float answer, int playerNumber)
    {
        gameManagerNetwork.ReceivePlayerTieAnswer(answer, playerNumber);
    }
    
    [ServerRpc]
    public void SendPlayerTextVote(string votedAnswer)
    {
        gameManagerNetwork.ReceivePlayerTextVote(votedAnswer, playerData.playerNumber);
    }

    [ServerRpc]
    public void RegisterPlayerOnServer(int instanceToSend)
    {
        gameManagerNetwork.AddPlayer(this, instanceToSend);
    }

    [ObserversRpc]
    public void AssignMyPlayerNumber(int myPlayerNumber)
    {
        playerData.playerNumber = myPlayerNumber;
        playerData.playerSabotages = 1;
    }

    
    #region CharacterSelection

    [ServerRpc]
    public void TrySelectCharacter(Enums.CharacterName characterName, int sentPlayerNumber)
    {
        gameManagerNetwork.CheckIfCharacterIsSelected(characterName, sentPlayerNumber);
    }

    [ServerRpc]
    public void RegisterName(string playerName, int sentPlayerNumber)
    {
        gameManagerNetwork.RegisterNameOnServer(playerName, sentPlayerNumber);
    }
    
    #endregion
    
    #region Sabotages

    public void TryToSendASabotage(int targetNumber) //Check if player can send a sabotage
    {
        if (playerData.playerSabotages > 0)
        {
            SendSabotageToPlayer(targetNumber);
        }
    }

    [ServerRpc]
    public void SendSabotageToPlayer(int targetNumber) //Send a sabotage on server to apply next round
    {
        gameManagerNetwork.ReceiveSabotage(targetNumber);
    }
    
    #endregion
    
    #region LaunchGame

    public void SwitchOnServerRpc()
    {
        LaunchGameOnServer();
    }

    [ServerRpc]
    private void LaunchGameOnServer()
    {
        gameManagerNetwork.PlayGame();
    }
    
    #endregion
}
