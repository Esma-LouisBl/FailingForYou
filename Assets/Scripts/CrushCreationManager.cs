using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using FishNet.Demo.AdditiveScenes;
using FishNet.Object;
using JetBrains.Annotations;
using NUnit.Framework;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class CrushCreationManager : NetworkBehaviour
{
    #region variables
    [SerializeField] private GameManagerNetwork _gameManagerNetwork;
	//[SerializeField] private UIManager _uiManager;
	
	public GameObject choseCrushPart;
	public List<GameObject> BullePlayers = new List<GameObject>();
	public List<Image> indexCrushCreation = new List<Image>();
	public TextMeshProUGUI partText;
	public Image FrontHairImage;
    public Image BackHairImage;
    public Image accessoriesImage;
	public Image faceImage;
	public Image FrontClothesImage;
    public Image BackClothesImage;
    public Image crushImage;
    public Image CrushImageBack;
    public List<Sprite> crushSprites = new List<Sprite>();
    public List<Sprite> CrushSpritesBack = new List<Sprite>();
    public List<Sprite> FrontHairSprites = new List<Sprite>();
    public List<Sprite> BackHairSprites = new List<Sprite>();
    public List<Sprite> accessoriesSprites = new List<Sprite>();
	public List<Sprite> facesSprites = new List<Sprite>();
	public List<Sprite> FrontClothesSprites = new List<Sprite>();
	public List<Sprite> BackClothesSprites = new List<Sprite>();
	public List<List<Sprite>> CrushImages = new List<List<Sprite>>();
    
    [SerializeField] private List<string> _crushParts = new List<string>();
	public List<string> indexParts = new List<string>();
	private string partEnvoie;
    public int index = 0;
    public int PlayerCount = 0;
	public int Answer = 0;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
	{
		//crushCreationUI.SetActive(false);
		//HairSprite = GetComponent<Image>();
		//hairImage.sprite = hairSprites[index];
		indexCrushCreation[index].color = new Color32(91, 85, 175, 255);
	}
	// Update is called once per frame
	void Update()
	{

	}

	
	
    public void StartCrush()
	{
        _gameManagerNetwork.uiManager.OpenCrushCreationPC();
        Invoke("StartList", 5f);


        /*
        PlayerCount = PlayerCount + Player;
        Debug.Log("PlayerCount : " + PlayerCount);
        if (PlayerCount == 4)
        {
            _gameManagerNetwork.uiManager.OpenCrushCreationPC();
            Invoke("StartList", 5f);
        }
        */
    }

	public void StartList()
    {
		CrushList();
    }
	
    public void CrushList()
	{
		for (int i = 0; i < 4; i++) {

			int randomIndex = Random.Range(0, indexParts.Count);

			_crushParts[i] = indexParts[randomIndex];
			string part = indexParts[randomIndex];
			indexParts.RemoveAt(randomIndex);
		}
        initializationCrushCreation(_crushParts);

        switch (_crushParts[3])
        {
            case "Faces":
                _gameManagerNetwork.RandomPartSelection(_crushParts[3], facesSprites, BackHairSprites);
                break;
            case "Hair":
                _gameManagerNetwork.RandomPartSelection(_crushParts[3], FrontHairSprites, BackHairSprites);
                break;
            case "Accessories":
                _gameManagerNetwork.RandomPartSelection(_crushParts[3], accessoriesSprites, BackHairSprites);
                break;
            case "Clothes":
                _gameManagerNetwork.RandomPartSelection(_crushParts[3], FrontClothesSprites, BackClothesSprites);
                break;
        }
    }

	[ObserversRpc]
	public void initializationCrushCreation([NotNull] List<string> allPartsOnServer)
	{
		_gameManagerNetwork.uiManager.OpenCrushCreation();
		

        // GetPlayerNetwork();
        Debug.Log("try is, playernumber : " + _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
		partEnvoie = allPartsOnServer[_gameManagerNetwork.myLocalPlayer.playerData.playerNumber -1];
		Debug.Log("my part is : "+partEnvoie);
        _gameManagerNetwork.uiManager.ShowPartsClients(partEnvoie);
        switch (partEnvoie)
		{
			case "Faces":
                //afficher tout ce qui est relatif à Face
                faceImage.enabled = true;
                IndicationDressCrush(partEnvoie);
                crushImage = faceImage;
                crushSprites = facesSprites;
                Debug.Log("Part: " + partEnvoie);
                break;
			case "Hair":
                //afficher tout ce qui est relatif à Hair
                FrontHairImage.enabled = true;
                BackHairImage.enabled = true;
                IndicationDressCrush(partEnvoie);
                crushImage = FrontHairImage;
                crushSprites = FrontHairSprites;

                CrushImageBack = BackHairImage;
                CrushSpritesBack = BackHairSprites;

                Debug.Log("Part: " + partEnvoie);
                break;
			case "Accessories":
                //afficher tout ce qui est relatif à Accessories
                accessoriesImage.enabled = true;
                IndicationDressCrush(partEnvoie);
                crushImage = accessoriesImage;
                crushSprites = accessoriesSprites;
                Debug.Log("Part: " + partEnvoie);
                break;
			case "Clothes":
                //afficher tout ce qui est relatif à Clothes
                FrontClothesImage.enabled = true;
                BackClothesImage.enabled = true;

                IndicationDressCrush(partEnvoie);
                crushImage = FrontClothesImage;
                crushSprites = FrontClothesSprites;

                CrushImageBack = BackClothesImage;
                CrushSpritesBack = BackClothesSprites;
                Debug.Log("Part: " + partEnvoie);
                break;
        }

		
    }

    public void IndicationDressCrush(string part)
	{
		if (part == "Hair")
		{
			partText.text = "Tu dois choisir les <b>cheveux</b>\n de la poupée";
		}
		else if (part == "Accessories")
		{
			partText.text = "Tu dois choisir <b>l'accessoire</b>\n de la poupée";
		}
		else if (part == "Faces")
		{
			partText.text = "Tu dois choisir la <b>tête</b>\n de la poupée";
		}
		else if (part == "Clothes")
		{
			partText.text = "Tu dois choisir la <b>tenue</b>\n de la poupée";
		}
	}
	public void RightListSprite()
	{
		indexCrushCreation[index].color = Color.white;
		if (index >= 5)
		{
			index = 0;
		}
		else
		{
			index++;
		}
		Debug.Log("Index: " + index);
		indexCrushCreation[index].color = new Color32(91, 85, 175, 255);
		crushImage.sprite = crushSprites[index];

        CrushImageBack.sprite = CrushSpritesBack[index];
    }
	public void LeftListSprite()
	{
		indexCrushCreation[index].color = Color.white;
		if (index <= 0)
		{
			index = 5;
		}
		else
		{
			index--;
		}
		Debug.Log("Index: " + index);
		indexCrushCreation[index].color = new Color32(91, 85, 175, 255);
		crushImage.sprite = crushSprites[index];

        CrushImageBack.sprite = CrushSpritesBack[index];
    }

	public void Confirm()
	{
		Debug.Log("Part: " + partEnvoie);
		Debug.Log("PlayerNumber: " + _gameManagerNetwork.myLocalPlayer.playerData.playerNumber);
        
        //_uiManager.CrushPC();
        if (partEnvoie == "Hair")
		{
            EndReflectionPlayer(_gameManagerNetwork.myLocalPlayer.playerData.playerNumber - 1, partEnvoie, index);
            NumberOfAnswer(1);
            _gameManagerNetwork.uiManager.WaitForCrushCreation();
            //int valeurSprite = index + 1;
            //Debug.Log("Number: " + valeurSprite);
        }
		else if (partEnvoie == "Accessories")
		{

            EndReflectionPlayer(_gameManagerNetwork.myLocalPlayer.playerData.playerNumber - 1, partEnvoie, index);
            NumberOfAnswer(1);
            _gameManagerNetwork.uiManager.WaitForCrushCreation();
            //int valeurSprite = index + 7;
            //Debug.Log("Number: " + valeurSprite);

        }
		else if (partEnvoie == "Faces")
		{

            EndReflectionPlayer(_gameManagerNetwork.myLocalPlayer.playerData.playerNumber - 1, partEnvoie, index);
            NumberOfAnswer(1);
            _gameManagerNetwork.uiManager.WaitForCrushCreation();
            //int valeurSprite = index + 13;
            //Debug.Log("Number: " + valeurSprite);

        }
		else if (partEnvoie == "Clothes")
		{

            EndReflectionPlayer(_gameManagerNetwork.myLocalPlayer.playerData.playerNumber - 1, partEnvoie, index);
			NumberOfAnswer(1);
            _gameManagerNetwork.uiManager.WaitForCrushCreation();
            //int valeurSprite = index + 19;
            //Debug.Log("Number: " + valeurSprite);

        }

       

    }
	
	[ServerRpc(RequireOwnership = false)]
    public void EndReflectionPlayer(int playerNumber, string partPlayer, int index)
    {
        //Debug.Log("Player: " + playerNumber);
        BullePlayers[playerNumber].SetActive(false);
        //Debug.Log("NumPlayer V2: " + playerNumber);
        switch (partPlayer)
        {
            case "Hair":
                Debug.Log("Switch :" + partPlayer);
				Debug.Log("Index : " + index);

                _gameManagerNetwork.uiManager.SpriteCrush(FrontHairSprites[index], partPlayer);
                _gameManagerNetwork.uiManager.SpriteCrush(BackHairSprites[index], "HairBack");
                break;
            case "Accessories":
                Debug.Log("Switch :" + partPlayer);
                Debug.Log("Index : " + index);
                _gameManagerNetwork.uiManager.SpriteCrush(accessoriesSprites[index], partPlayer);
                break;
            case "Faces":
                Debug.Log("Switch :" + partPlayer);
                Debug.Log("Index : " + index);
                _gameManagerNetwork.uiManager.SpriteCrush(facesSprites[index], partPlayer);
                break;
            case "Clothes":
                Debug.Log("Switch :" + partPlayer);
                Debug.Log("Index : " + index);
                _gameManagerNetwork.uiManager.SpriteCrush(FrontClothesSprites[index], partPlayer);
                _gameManagerNetwork.uiManager.SpriteCrush(BackClothesSprites[index], "ClothesBack");
                break;
        }

    }
	[ServerRpc(RequireOwnership = false)]
	public void NumberOfAnswer(int countAnswer)
	{
		Answer = Answer + countAnswer;
		Debug.Log("Answer : " + Answer);
		Debug.Log("PlayerCount : " + _gameManagerNetwork.players.Count);
        if (Answer == _gameManagerNetwork.players.Count ) 
		{

			_gameManagerNetwork.uiManager.OpenCabinePoupee();
            

            Invoke("MiniGameLunch", 5f);
            

        }
	}
    [ObserversRpc]
    public void CloseCrushCreation()
    {
        _gameManagerNetwork.uiManager.CloseCrushCreation();
    }


    public void MiniGameLunch()
    {
        _gameManagerNetwork.uiManager.CloseCrushCreationPC();
        CloseCrushCreation();
        _gameManagerNetwork.miniGameManager.ChooseMiniGames(3);
        
        _gameManagerNetwork.miniGameManager.StartMiniGame();
        
    }

}

