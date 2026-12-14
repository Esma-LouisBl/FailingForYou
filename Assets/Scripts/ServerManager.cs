using FishNet.Managing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using FishNet;
using FishNet.Connection;
using NUnit.Framework.Constraints;
using UnityEngine.InputSystem;
using ZXing;
using ZXing.QrCode;

public class ServerManager : MonoBehaviour
{
    //NetworkManager reference
    [SerializeField]
    private NetworkManager _networkManager;

    //OtherManager references
    [SerializeField] private GameObject _miniGameManager;
    [SerializeField] private GameObject _gameManagerNetwork;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private CrushCreationManager _crushCreationManager;

	//UI
	[SerializeField]
    private TextMeshProUGUI _codeTextUI;
    [SerializeField]
    private TMP_InputField _writtenAdress;
    [SerializeField]
    private RawImage _cameraZone, _qrCodeImage;
    [SerializeField]
    private AspectRatioFitter _aspectRatioFitter;
    [SerializeField]
    private RectTransform _scanZone;
    [SerializeField]
    private GameObject _mobileCanvas, _desktopCanvas, _serverCanvas;
    [SerializeField]
    private GameObject _connectButton;
    
    //Private
    private bool _isCamAvailable, _canTryScanning = true;
    private WebCamTexture _cameraTexture;
    private Texture2D _storeEncodedTexture;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        //We set the FPS to 60 to avoid InputField lags on mobile
    }

    void Start()
    {
        //Ensures the right canvas is enable, and others are not
        _mobileCanvas.SetActive(false);
        _desktopCanvas.SetActive(false);
        _serverCanvas.SetActive(true);
        
        _storeEncodedTexture = new Texture2D(256, 256);
        
        //Check the device and reacts accordingly
        if (SystemInfo.deviceType == DeviceType.Handheld) //Handheld or Desktop in our case
        {
            //_serverCanvas.SetActive(false);
            //_mobileCanvas.SetActive(true);
            
            _uiManager.GetComponent<PlayerInput>().defaultControlScheme = "Mobile";
            SetUpCamera();
        }
        else if (SystemInfo.deviceType == DeviceType.Desktop)
        {
            //_serverCanvas.SetActive(false);
            //_desktopCanvas.SetActive(true);
            //CreateServer();
            // Debug.Log("Server should start");
        }
        else
        {
            Debug.LogError("Unsupported Device Type");
        }
    }
    
    void Update()
    {
        if (SystemInfo.deviceType == DeviceType.Handheld && _isCamAvailable) //Handheld or Desktop in our case
        {
            UpdateCameraRender();
            Scan();
        }

        _connectButton.SetActive(!string.IsNullOrEmpty(_writtenAdress.text)); //update the connect button according to text written in the input zone / see if the input field script could be overide to leave the update part 
    }
    
    //Start the server connection and show up its IP address at the screen with a string and a QR code
    public void CreateServer()
    {
        _miniGameManager.SetActive(true); //MGmanager is set on false by default
        _gameManagerNetwork.SetActive(true); //same
        _gameManagerNetwork.GetComponent<GameManagerNetwork>().uiManager.selectedUI = Enums.SelectedUI.hostConnectionUIWelcome;
        
        ///////temporary
        _serverCanvas.SetActive(false);
        _desktopCanvas.SetActive(true);
        
        _networkManager.ServerManager.StartConnection();
        if (Dns.GetHostAddresses(Dns.GetHostName())[1].ToString().Length >= 16) //Ipv4 addresses contain 15 characters including "." and numbers
        {
            _codeTextUI.text = "Code : " + Dns.GetHostAddresses(Dns.GetHostName())[3].ToString(); //0 for Ipv6
            EncodeTextToQRCode(Dns.GetHostAddresses(Dns.GetHostName())[3].ToString());
        }
        else
        {
            _codeTextUI.text = "Code : " + Dns.GetHostAddresses(Dns.GetHostName())[1].ToString(); //0 for Ipv6
            EncodeTextToQRCode(Dns.GetHostAddresses(Dns.GetHostName())[1].ToString());
        }
    }

    //Set Mobile UI
    public void SetClientUI()
    {
        ///////temporary
        _serverCanvas.SetActive(false);
        _mobileCanvas.SetActive(true);
    }
    
    //Try to connect as a client
    public void CreateClient()
    {
        if (SystemInfo.deviceType == DeviceType.Handheld) //Stop the camera
        {
            _isCamAvailable = false; //to ensure qr code doesnt scan
            _cameraTexture.Stop();
        }
        
        // Put the line below not in comment if you want to test in SIMULATOR
        // _uiManager.GetComponent<PlayerInput>().defaultControlScheme = "Mobile";
        
        _gameManagerNetwork.GetComponent<GameManagerNetwork>().uiManager.selectedUI = Enums.SelectedUI.clientConnectionUIWelcome;
        if (_writtenAdress.text != "")
        {
            _networkManager.ClientManager.StartConnection(_writtenAdress.text);
        }
        //////////On connection, call GameManagerNetwork to update its PlayerData and get a new Id
    }
    
    //SetUpCamera for the QR code Scan
    private void SetUpCamera()
    {
        WebCamDevice[] devices = WebCamTexture.devices;

        if (devices.Length == 0)
        {
            _isCamAvailable = false;
            StartCoroutine(SetUpCameraWithDelay());
            return;
        }

        for (int i = 0; i < devices.Length; i++)
        {
            if (devices[i].isFrontFacing == false)
            {
                _cameraTexture = new WebCamTexture(devices[i].name, (int)_scanZone.rect.width, (int)_scanZone.rect.height);
            }
            /*
            else
            {
                return;
            }
            */
        }
        
        _cameraTexture.Play();
        _cameraZone.texture = _cameraTexture;
        _isCamAvailable = true;
    }
    
    //Encode a text to create a QR code
    private Color32[] Encode(string textForEncoding, int width, int height)
    {
        BarcodeWriter writer = new BarcodeWriter
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions
            {
                Height = height,
                Width = width,
            }
        };
        return writer.Write(textForEncoding);
    }
    
    //Change the image texture into a QR code
    public void EncodeTextToQRCode(string textWritten)
    {
        Color32[] _convertPixelToTexture = Encode(textWritten, _storeEncodedTexture.width, _storeEncodedTexture.height);
        _storeEncodedTexture.SetPixels32(_convertPixelToTexture);
        _storeEncodedTexture.Apply();
        
        _qrCodeImage.texture = _storeEncodedTexture;
    }
    
    //Update the camera view
    private void UpdateCameraRender()
    {
        if (!_isCamAvailable)
        {
            return;
        }
        float ratio = (float)_cameraTexture.width / (float)_cameraTexture.height;
        _aspectRatioFitter.aspectRatio = ratio;
        
        int orientation = _cameraTexture.videoRotationAngle;
        _cameraZone.rectTransform.localEulerAngles = new Vector3(0, 0, -1*_cameraTexture.videoRotationAngle); //z was orientation
    }
    
    //Use the camera of the phone to try to catch a QR code and connect if an IP is found
    private void Scan()
    {
        if (!_canTryScanning)
        {
            return;
        }
        try
        {
            IBarcodeReader barcodeReader = new BarcodeReader();
            Result result = barcodeReader.Decode(_cameraTexture.GetPixels32(), _cameraTexture.width, _cameraTexture.height);
            if (result != null)
            {
                if (result.Text != "")
                {
                    _canTryScanning = false;
                    StartCoroutine(ConnectionDelay());
                    _writtenAdress.text = result.Text;
                    CreateClient();
                }
            }
        }
        catch
        {
            
        }
    }

    private IEnumerator ConnectionDelay() //Set a delay to avoid second scan of QR code
    {
        yield return new WaitForSeconds(0.5f);
        _canTryScanning = true;
    }
    
    
    private IEnumerator SetUpCameraWithDelay() //Set a delay to avoid second scan of QR code
    {
        yield return new WaitForSeconds(0.5f);
        SetUpCamera();
    }

    private void OnApplicationQuit()
    {
        _isCamAvailable = true;
        _cameraTexture.Play();
    }
}

// Transport Path : Assets/Plugins/FishNet/Runtime/Transporting/Transports/Tugboat/MyTransport.cs
