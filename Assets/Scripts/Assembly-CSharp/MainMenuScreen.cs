using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuScreen : BaseScreen
{
    public Transform CameraPosForThisScreen;
    public Text playerNamePlaceHolder;
    public InputField playerNameInput;
    public Transform playerPosForThisScreen;
    public IDamageReciver fuck;
    public Text gameVersionLabel;
    public GameObject vkButton;
    public GameObject rateButton;

    [SerializeField] private GameObject nameSuggestionWidget;
    [SerializeField] private Dropdown namesDropDown;
    [SerializeField] private GameObject threeDTitle;
    [SerializeField] private GameObject noInternetAlert;

    private const int playerNameLength = 13;
    private bool autoJoinGameAfterConnection;
    public Transform ScreenSetting;

    public override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        if (gameVersionLabel != null)
        {
            gameVersionLabel.text = Application.version;
        }

        if (CameraPosForThisScreen != null && Camera.main != null)
        {
            Camera.main.transform.position = CameraPosForThisScreen.position;
            Camera.main.transform.rotation = CameraPosForThisScreen.rotation;
        }
        if (StorageController.instance != null)
        {
            if (StorageController.instance.PlayerName != "Player")
            {
                if (StorageController.instance.PlayerName.Length > 13)
                {
                    StorageController.instance.PlayerName = StorageController.instance.PlayerName.Substring(0, 13);
                }
                if (playerNameInput != null) playerNameInput.text = StorageController.instance.PlayerName;
                if (playerNamePlaceHolder != null) playerNamePlaceHolder.gameObject.SetActive(false);
            }
            if (playerNameInput != null) playerNameInput.text = StorageController.instance.PlayerName;
        }
        MultiplayerController.PhotonConnected = (Action)Delegate.Combine(MultiplayerController.PhotonConnected, new Action(OnConnectedToPhoton));
        MultiplayerController.JoinedToLobby = (Action)Delegate.Combine(MultiplayerController.JoinedToLobby, new Action(OnJoinedToPhotonLobby));

        if (MultiplayerController.instance != null)
        {
            MultiplayerController instance = MultiplayerController.instance;
            instance.ConnectionFailed = (Action)Delegate.Combine(instance.ConnectionFailed, new Action(OnConnectionFail));
        }
        OnShow();
    }

    private void OnDestroy()
    {
        MultiplayerController.PhotonConnected = (Action)Delegate.Remove(MultiplayerController.PhotonConnected, new Action(OnConnectedToPhoton));
        MultiplayerController.JoinedToLobby = (Action)Delegate.Remove(MultiplayerController.JoinedToLobby, new Action(OnJoinedToPhotonLobby));
        if (MultiplayerController.instance != null)
        {
            MultiplayerController instance = MultiplayerController.instance;
            instance.ConnectionFailed = (Action)Delegate.Remove(instance.ConnectionFailed, new Action(OnConnectionFail));
        }
    }

    protected override void OnShow()
    {
        if (ShopController.instance != null)
        {
            ShopController.instance.CreateMenuPlayer();
        }
        if (CameraPosForThisScreen != null && Camera.main != null)
        {
            Camera.main.transform.position = CameraPosForThisScreen.position;
            Camera.main.transform.rotation = CameraPosForThisScreen.rotation;
        }
        if (threeDTitle != null)
        {
            threeDTitle.SetActive(true);
        }
        if (MultiplayerController.instance != null)
        {
            MultiplayerController.instance.DisconnectToPhoton();
        }
    }

    protected override void OnHide()
    {
        base.OnHide();
        if (Camera.main != null)
        {
            Camera.main.transform.SetParent(null);
        }
        if (threeDTitle != null)
        {
            threeDTitle.SetActive(false);
        }
    }

    public void OnShopBtnClick()
    {
        ShowAdsOnMenubtnsClick();
        if (ScreenManager.instance != null) ScreenManager.instance.ShowScreen(ScreenManager.instance.shopScreen);
    }

    public void OnMultiplayerBtnClick()
    {
        ShowAdsOnMenubtnsClick();
        MultiplayerController.gameType = GameMode.TeamFight;
        if (DataModel.instance != null && MultiplayerController.instance != null)
        {
            MultiplayerController.instance.selectedMapID = DataModel.instance.GetRandomMap(GameMode.TeamFight);
        }
        if (ScreenManager.instance != null) ScreenManager.instance.ShowScreen(ScreenManager.instance.gameConnectionScreen);
    }

    public void OnTeamFightBtnClick()
    {
        ShowAdsOnMenubtnsClick();
        autoJoinGameAfterConnection = true;
        if (ScreenManager.instance != null) ScreenManager.instance.ShowLoading(true);
        MultiplayerController.gameType = GameMode.TeamFight;
        if (DataModel.instance != null && MultiplayerController.instance != null)
        {
            MultiplayerController.instance.selectedMapID = DataModel.instance.GetRandomMap(GameMode.TeamFight);
            MultiplayerController.instance.ConnectToPhoton();
        }
    }

    public void OnBattleRoyaleBtnClick()
    {
        ShowAdsOnMenubtnsClick();
        autoJoinGameAfterConnection = true;
        if (ScreenManager.instance != null) ScreenManager.instance.ShowLoading(true);
        MultiplayerController.gameType = GameMode.BattleRoyalePvP;
        if (DataModel.instance != null && MultiplayerController.instance != null)
        {
            MultiplayerController.instance.selectedMapID = DataModel.instance.GetRandomMap(GameMode.BattleRoyalePvP);
            MultiplayerController.instance.ConnectToPhoton();
        }
    }

    public void OnOfflineBtnClick()
    {
    }

    private void ShowAdsOnMenubtnsClick()
    {
    }

    private void OnConnectedToPhoton()
    {
    }

    private void OnConnectionFail()
    {
        if (ScreenManager.instance != null) ScreenManager.instance.ShowLoading(false);
    }

    private void OnJoinedToPhotonLobby()
    {
        if (base.isActiveAndEnabled && autoJoinGameAfterConnection)
        {
            if (MultiplayerController.instance != null)
            {
                MultiplayerController.instance.JoinRandomGame();
            }
            autoJoinGameAfterConnection = true;
        }
    }

    public void handlePlayerNameInput()
    {
    }

    public void OnEndNameInputEdit()
    {
        if (playerNameInput != null && !string.IsNullOrEmpty(playerNameInput.text))
        {
            string text = playerNameInput.text;
            if (text.Length > 13)
            {
                text = text.Substring(0, 13);
            }
            if (StorageController.instance != null)
            {
                StorageController.instance.PlayerName = text;
            }
        }
    }

    public void OnFacebookBtn()
    {
        Application.OpenURL("https://facebook.com");
    }

    public void OnVKBtn()
    {
        Application.OpenURL("https://vk.com");
    }

    public void OnRateAppBtn()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            Application.OpenURL("https://google.com");
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            Application.OpenURL("https://apple.com");
        }
        else
        {
            Application.OpenURL("https://google.com");
        }
    }

    public void OpenGamblingScreen()
    {
        if (ScreenManager.instance != null) ScreenManager.instance.ShowScreen(ScreenManager.instance.gamblingScreen);
    }

    public void OnScreenSettingBtnClick()
    {
        ShowAdsOnMenubtnsClick();
        if (ScreenManager.instance != null && ScreenManager.instance.SettingScreen != null)
        {
            ScreenManager.instance.ShowScreen(ScreenManager.instance.SettingScreen);
        }
    }
 public void OnJoinByNameBtnClick()
    {
        ShowAdsOnMenubtnsClick();
        if (ScreenManager.instance != null && ScreenManager.instance.JoinByNameScreenMenu != null)
        {
            ScreenManager.instance.ShowScreen(ScreenManager.instance.JoinByNameScreenMenu);
        }
    }
}