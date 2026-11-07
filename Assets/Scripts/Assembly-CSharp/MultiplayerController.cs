using ExitGames.Client.Photon;
using Photon;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MultiplayerController : Photon.MonoBehaviour
{
    public delegate void PhotonRoomPropertiesChanged();

    public static MultiplayerController instance;

    [Header("Room Connection UI Links")]
    public UnityEngine.Object roomNameFieldObject;
    public GameObject errorWindow;
    public TMPro.TMP_Text errorTextDisplay;
    public UnityEngine.Object roomPasswordFieldObject;
    [Tooltip("Перетащите сюда InputField/TMP_InputField для ключа сервера")]
    public TMP_InputField serverKeyTMPField;
    public Action ConnectionFailed;
    public Action RoomListUpdated;
    public Action PhotonJoinRoomFailed;
    public Action PhotonCreateRoomFailed;
    public static Action PhotonConnected;
    public static Action MasterClientChanged;
    public static Action JoinedToLobby;
    public UnityEngine.UI.InputField roomNameInputField;
    public UnityEngine.UI.InputField roomPasswordInputField;

    [Header("Server Isolation Key")]
    [Tooltip("Этот ключ изолирует сервер. Вы можете менять его прямо здесь в Инспекторе или через UI!")]
    public string myPrivateServerKey = "default_key_Game";

    [Header("Photon Settings")]
    public int photonGameVersion = 376479;

    // Свойство собирает полную версию для Photon
    private string FullGameVersion => photonGameVersion + "_" + myPrivateServerKey;

    public static GameMode gameType;
    public MapID selectedMapID;
    public string newGameRoomName;
    public string password = string.Empty;
    public TeamID playerSelectedTeamID;
    public byte MAX_PLAYER_COUNT = 10;

    [Header("Room Connection UI Links (TextMeshPro)")]
    [Tooltip("Перетащите сюда TMP_InputField для названия комнаты")]
    public TMP_InputField roomNameTMPField;
    [Tooltip("Перетащите сюда TMP_InputField для пароля комнаты")]
    public TMP_InputField roomPasswordTMPField;


    public static TypedLobby lobby = new TypedLobby("BallsWars", LobbyType.SqlLobby);

    public int PhotonGameVersion => photonGameVersion;

    public static event PhotonRoomPropertiesChanged RoomPropertiesChanged;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        PhotonNetwork.offlineMode = false;
        PhotonNetwork.BackgroundTimeout = 38f;
    }

    private void Start()
    {
        playerSelectedTeamID = TeamID.None;
        PhotonNetwork.autoCleanUpPlayerObjects = true;
    }

    public void ShowError(string message)
    {
        Debug.LogError("[Game Error]: " + message);

        // Если игрок в этот момент находился на экране загрузки ScreenManager, 
        // возвращаем его на экран ввода имени, чтобы он видел ошибку
        if (ScreenManager.instance != null && ScreenManager.instance.JoinByNameScreenMenu != null)
        {
            ScreenManager.instance.ShowScreen(ScreenManager.instance.JoinByNameScreenMenu);
        }

        if (errorWindow != null && errorTextDisplay != null)
        {
            errorTextDisplay.text = message;
            errorWindow.SetActive(true); // Показываем окно ошибки
        }
        else if (GameConnectionScreen.instance != null)
        {
            // Запасной вариант, если окно не привязано — выводим в общий лог подключения
            GameConnectionScreen.instance.PrintLog("Error: " + message);
        }
    }

    public void JoinRoomFromUI()
    {
        // Проверяем само поле, но не падаем, если его забыли привязать — берем защищенную проверку
        if (roomNameTMPField == null)
        {
            Debug.LogError("[MultiplayerController] roomNameTMPField не привязан в Инспекторе объекта " + gameObject.name);
            return;
        }

        // Защита от пустых или некорректных строк TMP
        string roomName = !string.IsNullOrEmpty(roomNameTMPField.text) ? roomNameTMPField.text.Trim() : string.Empty;
        string roomPass = (roomPasswordTMPField != null && !string.IsNullOrEmpty(roomPasswordTMPField.text)) ? roomPasswordTMPField.text.Trim() : string.Empty;
        string serverKey = (serverKeyTMPField != null && !string.IsNullOrEmpty(serverKeyTMPField.text)) ? serverKeyTMPField.text.Trim() : string.Empty;

        Debug.Log($"[JoinRoomFromUI] Клик зафиксирован! Комната: '{roomName}', Ключ: '{serverKey}'");

        // 1. Обновляем ключ сервера
        if (!string.IsNullOrEmpty(serverKey))
        {
            ProcessKeyChange(serverKey);

            // Вместо простой отправки лога в консоль — показываем красивое окно ошибки игроку
            if (string.IsNullOrEmpty(roomName))
            {
                ShowError("Название комнаты не может быть пустым!");
                return;
            }
        }

        // 2. Проверяем имя комнаты
        if (string.IsNullOrEmpty(roomName))
        {
            Debug.LogWarning("[MultiplayerController] Имя комнаты пустое!");
            if (GameConnectionScreen.instance != null)
                GameConnectionScreen.instance.PrintLog("Room name is empty!");
            return;
        }

        this.password = roomPass;

        // 3. Открываем экран логов
        if (ScreenManager.instance != null && GameConnectionScreen.instance != null)
        {
            ScreenManager.instance.ShowScreen(GameConnectionScreen.instance);
        }

        if (GameConnectionScreen.instance != null)
        {
            GameConnectionScreen.instance.PrintLog($"Connecting to room '{roomName}'...");
        }

        JoinRandomRoomWithThisName(roomName);
    }
    /// <summary>
    /// Этот метод вызывается из UI для подключения по приватному ключу комнаты.
    /// Он считывает текст из активного InputField и ищет комнату, не меняя глобальный ключ сервера.
    /// </summary>
    public void UpdatePrivateServerKeyFromUI()
    {
        // Ищем объект ввода, который сейчас активен в интерфейсе игрока
        GameObject currentInputObj = UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;

        if (currentInputObj != null)
        {
            // Работаем строго с TextMeshPro InputField
            TMP_InputField tmpInput = currentInputObj.GetComponent<TMP_InputField>();
            if (tmpInput != null)
            {
                string secretRoomKey = tmpInput.text;

                if (string.IsNullOrEmpty(secretRoomKey))
                {
                    Debug.LogWarning("[MultiplayerController] Введен пустой секретный ключ комнаты!");
                    return;
                }

                // ВАЖНО: Введенный ключ мы используем как ПАРОЛЬ для входа в приватную комнату,
                // а не как глобальный ключ изоляции кластера Photon!
                this.password = secretRoomKey;

                // Переключаем экран на загрузку лобби через ScreenManager, чтобы игрок видел процесс
                if (ScreenManager.instance != null && GameConnectionScreen.instance != null)
                {
                    ScreenManager.instance.ShowScreen(GameConnectionScreen.instance);
                }

                if (GameConnectionScreen.instance != null)
                {
                    GameConnectionScreen.instance.PrintLog($"Поиск приватной комнаты по ключу...");
                }

                // Так как у нас есть только ключ доступа, мы ищем комнату. 
                // Если имя комнаты совпадает с ключом или вводится в соседнее поле:
                if (roomNameTMPField != null && !string.IsNullOrEmpty(roomNameTMPField.text))
                {
                    JoinRandomRoomWithThisName(roomNameTMPField.text.Trim());
                }
                else
                {
                    // Запасной вариант: если имя комнаты не введено отдельно, 
                    // пробуем искать комнату, название которой совпадает с ключом
                    JoinRandomRoomWithThisName(secretRoomKey);
                }
                return;
            }
        }

        Debug.LogWarning("[MultiplayerController] Не удалось считать ключ: TMP_InputField не сфокусирован или не найден.");
    }


    private void ProcessKeyChange(string newKey)
    {
        if (string.IsNullOrEmpty(newKey))
        {
            myPrivateServerKey = "default_key_Game";
        }
        else
        {
            myPrivateServerKey = newKey;
        }

        PlayerPrefs.SetString("SavedPrivateServerKey", myPrivateServerKey);
        PlayerPrefs.Save();

        Debug.Log("[MultiplayerController] Глобальный ключ изоляции сервера установлен: " + myPrivateServerKey);
    }
    private bool IsKitayPlayer()
    {
        if (Application.systemLanguage == SystemLanguage.Chinese ||
            Application.systemLanguage == SystemLanguage.ChineseSimplified ||
            Application.systemLanguage == SystemLanguage.ChineseTraditional)
        {
            return true;
        }
        return false;
    }

    public void ConnectToPhoton()
    {
        if (PhotonNetwork.connectionState == ConnectionState.Connected)
        {
            PhotonNetwork.JoinLobby();
            return;
        }

        GameConnectionScreen.instance.PrintLog("Connecting to cluster with key: " + myPrivateServerKey);
        Debug.Log("Connecting with full version string: " + FullGameVersion);

        if (!PhotonNetwork.ConnectUsingSettings(FullGameVersion))
        {
            ConnectionFailed?.Invoke();
            Debug.LogError("Fail to connect");
        }
    }

    public void DisconnectToPhoton()
    {
        if (PhotonNetwork.connectionState == ConnectionState.Connected ||
            PhotonNetwork.connectionState == ConnectionState.Connecting)
        {
            PhotonNetwork.Disconnect();
        }
    }

    public void JoinRandomGame()
    {
        Hashtable filter = new Hashtable();
        filter.Add("mode", (int)gameType);
        filter.Add("pass", string.Empty);
        PhotonNetwork.JoinRandomRoom(filter, MaxPlayersCountPerMode(gameType));
    }

    public void JoinRandomRoomWithThisName(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
    }

    public void JoinRandomRoom(GameMode mode)
    {
        Hashtable filter = new Hashtable();
        filter.Add("mode", (int)mode);
        filter.Add("pass", string.Empty);
        PhotonNetwork.JoinRandomRoom(filter, MaxPlayersCountPerMode(mode));
    }

    private void OnPhotonJoinRoomFailed()
    {
        PhotonJoinRoomFailed?.Invoke();
        ShowError("Не удалось подключиться к комнате. Возможно, её не существует или она заполнена.<sprite=5>");
    }

    private void OnPhotonCreateRoomFailed()
    {
        PhotonCreateRoomFailed?.Invoke();
        ShowError("Комната с таким названием уже существует.<sprite=5>");
    }

    private void OnPhotonRandomJoinFailed()
    {
        GameConnectionScreen.instance.PrintLog("OnPhotonRandomJoinFailed");
        CreateRoomWithSelectedParams(MaxPlayersCountPerMode(gameType));
    }

    private void OnJoinedLobby()
    {
        GameConnectionScreen.instance.PrintLog("JoinedLobby");
        GameConnectionScreen.instance.OnJoinedLobby();
        JoinedToLobby?.Invoke();
    }

    private void OnConnectedToPhoton()
    {
        GameConnectionScreen.instance.PrintLog("OnConnectedToPhoton");
        PhotonConnected?.Invoke();
    }

    private void OnConnectionFail()
    {
        ConnectionFailed?.Invoke();
        ShowError("Ошибка подключения к серверу. Проверьте интернет-соединение или ключ изоляции.<sprite=5>");
    }

    private void OnJoinedRoom()
    {
        MapID mapID = (MapID)int.Parse(PhotonNetwork.room.CustomProperties["map"].ToString());
        GameConnectionScreen.instance.PrintLog("JoinedRoom");
        LoadLocation(mapID);
    }

    private void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    private void OnCreatedRoom() { }

    private void OnLeftRoom()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void OnReceivedRoomListUpdate()
    {
        RoomListUpdated?.Invoke();
    }

    private void OnMasterClientSwitched()
    {
        MasterClientChanged?.Invoke();
    }

    private void OnPhotonMaxCccuReached() { }

    private void OnPhotonCustomRoomPropertiesChanged()
    {
        RoomPropertiesChanged?.Invoke();
    }

    public void CreateRoom(string roomname, int maxPlayers, string password = "")
    {
        this.password = password;
        MAX_PLAYER_COUNT = (byte)maxPlayers;
        newGameRoomName = roomname;
        CreateRoomWithSelectedParams((byte)maxPlayers);
    }

    public void CreateRoom(string roomname, int maxPlayers, bool isSavedGame)
    {
        MAX_PLAYER_COUNT = (byte)maxPlayers;
        newGameRoomName = roomname;
        CreateRoomWithSelectedParams((byte)maxPlayers);
    }

    public void CreateRoomWithSelectedParams(byte maxPlayers)
    {
        GameConnectionScreen.instance.PrintLog("CreateRoomWithSelectedParams");
string[] customRoomPropertiesForLobby = new string[] { "starttime", "mode", "map", "pass" };
        Hashtable roomProps = new Hashtable();
        if (string.IsNullOrEmpty(newGameRoomName))
        {
            newGameRoomName = StorageController.instance.PlayerName + "'game";
        }
        roomProps.Add("mode", (int)gameType);
        roomProps.Add("map", (int)selectedMapID);
        roomProps.Add("pass", password);
        password = string.Empty;
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.IsVisible = true;
        roomOptions.IsOpen = true;
        roomOptions.MaxPlayers = maxPlayers;
        roomOptions.CustomRoomProperties = roomProps;
        roomOptions.CustomRoomPropertiesForLobby = customRoomPropertiesForLobby;
        PhotonNetwork.CreateRoom(newGameRoomName, roomOptions, TypedLobby.Default);
    }
    public void LoadLocation(MapID mapID)
    {
        string sceneName = GetSceneNameByMapID(mapID);
        PhotonNetwork.LoadLevel(sceneName);
    }
    private string GetSceneNameByMapID(MapID mapID)
    {
        switch (mapID)
        {
            case MapID.ChaloHouse: return "ChaloHouse";
            case MapID.Dust2: return "Dust2";
            case MapID.Lava: return "Lava";
            case MapID.Proto07: return "Proto07";
            case MapID.Dungeons: return "Dungeons";
            case MapID.DanceClub: return "DanceClub";
            case MapID.DiveBar: return "DiveBar";
            case MapID.NightClub: return "NightClub";
            case MapID.RooftopBar: return "RooftopBar";
            default: return "Dust2";
        }
    }
    public void OnGameSceneLeave()
    {
        playerSelectedTeamID = TeamID.None;
        if (PhotonNetwork.connectionState != 0 &&
        PhotonNetwork.connectionState != ConnectionState.Disconnecting)
        {
            PhotonNetwork.LeaveRoom();
        }
    }
    public void JoinToTeam(TeamID teamID)
    {
        playerSelectedTeamID = teamID;
        GameController.instance.OnCompletlyConnected();
    }
    public string GetTeamCustomName(TeamID teamID)
    {
        return teamID == TeamID.None ? "none" : teamID.ToString();
    }
    public int GetTeamIconIndex(TeamID teamID)
    {
        if (teamID == TeamID.None) return 0;
        string key = (teamID == TeamID.TeamA) ? "taicon" : "tbicon";
        string val = PhotonNetwork.room.CustomProperties[key].ToString();
        return (!string.IsNullOrEmpty(val)) ? int.Parse(val) : 0;
    }
    public void SetTeamCustomName(string name) { }
    public void SetTeamCustomIcon(int iconIndex) { }
    public bool IsTeamNameCustomized(TeamID team) => true;
    public void OnPhotonPlayerConnected(PhotonPlayer player) { }
    public void OnPhotonPlayerDisconnected(PhotonPlayer player) { }
    public byte MaxPlayersCountPerMode(GameMode mode)
    {
        switch (mode)
        {
            case GameMode.PvP: return 10;
            case GameMode.TeamFight: return 10;
            case GameMode.BattleRoyalePvP: return 1;
            case GameMode.BattleRoyaleTeams: return 14;
            default: return 10;
        }
    }
}