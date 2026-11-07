using System.Collections;
using ExitGames.Client.Photon;
using UnityEngine;

public class PhotonBotController : MonoBehaviour
{
    [Header("Настройки бота")]
    public string botName = "AI_Manager_Bot";
    public string targetRoomName = "CustomBotRoom";

    [Header("Параметры комнаты (для создания ботом)")]
    public GameMode currentBotMode = GameMode.PvP;
    public MapID currentBotMap = MapID.Dust2;
    public string roomPassword = ""; // Оставьте пустым, если пароль не нужен

    [Header("Копировать из MultiplayerController")]
    public string serverIsolationKey = "default_key_Game";
    public int gameVersion = 376479;

    private string FullGameVersion => gameVersion + "_" + serverIsolationKey;
    private bool isAttemptingToJoin = false;

    private void Start()
    {
        PhotonNetwork.playerName = botName;
        PhotonNetwork.offlineMode = false;
        PhotonNetwork.autoCleanUpPlayerObjects = true;

        StartCoroutine(ConnectionLifecycleRoutine());
    }

    private IEnumerator ConnectionLifecycleRoutine()
    {
        while (true)
        {
            if (PhotonNetwork.connectionState == ConnectionState.Disconnected)
            {
                Debug.Log($"[{botName}] Подключение к Photon с ключом версии: {FullGameVersion}");
                PhotonNetwork.ConnectUsingSettings(FullGameVersion);
            }
            yield return new WaitForSeconds(5f);
        }
    }

    private void OnConnectedToMaster()
    {
        Debug.Log($"[{botName}] Подключен к Master. Входим в лобби...");
        PhotonNetwork.JoinLobby();
    }

    private void OnJoinedLobby()
    {
        Debug.Log($"[{botName}] Вошел в лобби.");
        isAttemptingToJoin = false;
    }

    #region Публичные методы управления (можно вызывать из других скриптов бота)

    /// <summary>
    /// Заставляет бота войти в уже существующую комнату.
    /// </summary>
    public void CmdJoinRoom(string roomName)
    {
        if (!PhotonNetwork.connectedAndReady || isAttemptingToJoin) return;

        targetRoomName = roomName;
        isAttemptingToJoin = true;
        Debug.Log($"[{botName}] Запрос на вход в комнату: {targetRoomName}");
        PhotonNetwork.JoinRoom(targetRoomName);
    }

    /// <summary>
    /// Бот создает свою собственную комнату с текущими настройками карты, режима и пароля.
    /// </summary>
    public void CmdCreateCustomRoom(string roomName, GameMode mode, MapID map, string password = "")
    {
        if (!PhotonNetwork.connectedAndReady) return;

        targetRoomName = roomName;
        currentBotMode = mode;
        currentBotMap = map;
        roomPassword = password;

        Debug.Log($"[{botName}] Создание комнаты '{roomName}' | Режим: {mode} | Карта: {map} | Пароль: {(string.IsNullOrEmpty(password) ? "НЕТ" : "ЕСТЬ")}");

        string[] customRoomPropertiesForLobby = new string[] { "starttime", "mode", "map", "pass" };

        // Явно указываем Photon.Hashtable во избежание конфликта с System.Collections
        ExitGames.Client.Photon.Hashtable roomProps = new ExitGames.Client.Photon.Hashtable();
        roomProps.Add("mode", (int)currentBotMode);
        roomProps.Add("map", (int)currentBotMap);
        roomProps.Add("pass", roomPassword);

        RoomOptions roomOptions = new RoomOptions();
        roomOptions.IsVisible = true;
        roomOptions.IsOpen = true;
        roomOptions.MaxPlayers = 10;
        roomOptions.CustomRoomProperties = roomProps;
        roomOptions.CustomRoomPropertiesForLobby = customRoomPropertiesForLobby;

        PhotonNetwork.CreateRoom(targetRoomName, roomOptions, TypedLobby.Default);
    }

    /// <summary>
    /// Заставляет бота покинуть текущую комнату, чтобы сменить её.
    /// </summary>
    public void CmdLeaveCurrentRoom()
    {
        if (PhotonNetwork.inRoom)
        {
            Debug.Log($"[{botName}] Покидаю текущую комнату...");
            PhotonNetwork.LeaveRoom();
        }
    }

    #endregion

    #region Обработка результатов Photon

    private void OnPhotonJoinRoomFailed(object[] codeAndMessage)
    {
        isAttemptingToJoin = false;
        Debug.LogWarning($"[{botName}] Ошибка входа в '{targetRoomName}': {codeAndMessage[1]}");
    }

    private void OnPhotonCreateRoomFailed(object[] codeAndMessage)
    {
        Debug.LogError($"[{botName}] Ошибка создания комнаты '{targetRoomName}': {codeAndMessage[1]}");
    }

    private void OnJoinedRoom()
    {
        isAttemptingToJoin = false;
        Debug.Log($"[{botName}] Успешно находится в комнате: {PhotonNetwork.room.Name}");

        // Считываем параметры текущей комнаты (будь то созданная ботом или чужая)
        if (PhotonNetwork.room.CustomProperties.ContainsKey("map") && PhotonNetwork.room.CustomProperties.ContainsKey("mode"))
        {
            int mapId = int.Parse(PhotonNetwork.room.CustomProperties["map"].ToString());
            int modeId = int.Parse(PhotonNetwork.room.CustomProperties["mode"].ToString());
            string pass = PhotonNetwork.room.CustomProperties["pass"].ToString();

            Debug.Log($"[{botName}] Параметры комнаты внутри: Карта ID={mapId}, Режим ID={modeId}, Пароль='{pass}'");
        }
    }

    private void OnLeftRoom()
    {
        Debug.Log($"[{botName}] Вышел из комнаты. Возврат в Лобби.");
        // PUN автоматически возвращает клиента на Master-сервер/Лобби после OnLeftRoom
    }

    #endregion
}
