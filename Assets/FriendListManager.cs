using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ExitGames.Client.Photon.Chat; // Обязательно для работы с друзьями

public class FriendListManager : MonoBehaviour, IChatClientListener
{
    public static FriendListManager instance;

    [Header("UI Elements")]
    public GameObject friendListWindow;      // Панель списка друзей в UI
    public Transform friendListContainer;     // Контейнер (например, с Vertical Layout Group), куда спавнятся элементы
    public GameObject friendEntryPrefab;     // Префик строки друга (с текстом имени и статуса)
    public TMP_InputField addFriendInputField; // Поле ввода имени для добавления друга

    [Header("Photon Chat Settings")]
    private ChatClient chatClient;
    private List<string> friendNamesList = new List<string>();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Загружаем сохраненный список друзей локально
        LoadFriendsFromPrefs();

        // Подключаемся к чату Photon Chat для отслеживания статуса друзей
        ConnectToPhotonChat();
    }

    private void Update()
    {
        if (chatClient != null)
        {
            chatClient.Service(); // Поддерживаем соединение с сервером чата
        }
    }

    private void ConnectToPhotonChat()
    {
        chatClient = new ChatClient(this);

        // Берем имя игрока из StorageController (как в вашем коде MultiplayerController)
        string playerName = StorageController.instance != null ? StorageController.instance.PlayerName : "Player_" + Random.Range(0, 1000);

        // Подключаемся, используя настройки вашей текущей версии игры
        chatClient.Connect(PhotonNetwork.PhotonServerSettings.ChatAppID,
                           MultiplayerController.instance.PhotonGameVersion.ToString(),
                           new ExitGames.Client.Photon.Chat.AuthenticationValues(playerName));
    }

    // Метод для кнопки UI "Добавить друга"
    public void AddFriendFromUI()
    {
        if (addFriendInputField == null || string.IsNullOrEmpty(addFriendInputField.text)) return;

        string friendName = addFriendInputField.text.Trim();

        if (!friendNamesList.Contains(friendName))
        {
            friendNamesList.Add(friendName);
            SaveFriendsToPrefs();

            // Говорим Photon Chat начать отслеживать этого пользователя
            chatClient.AddFriends(new string[] { friendName });

            addFriendInputField.text = string.Empty;
            Debug.Log($"[Friends] Друг {friendName} добавлен в список отслеживания.");
        }
    }

    // Обновление UI элементов на основе статуса от Photon Chat
    private void UpdateFriendListUI()
    {
        // Очищаем старые элементы UI перед обновлением
        foreach (Transform child in friendListContainer)
        {
            Destroy(child.gameObject);
        }

        // Если локальный список друзей пуст, выходим
        if (friendNamesList == null || friendNamesList.Count == 0) return;

        // В старых версиях SDK используем встроенный метод TryGetCachedChannel
        // или проверяем статусы напрямую. Чтобы избежать ошибок несовместимости типов,
        // мы просто берем имена из нашего локального сохраненного списка друзей.
        foreach (string name in friendNamesList)
        {
            GameObject entry = Instantiate(friendEntryPrefab, friendListContainer);

            TMP_Text textComponent = entry.GetComponentInChildren<TMP_Text>();
            if (textComponent != null)
            {
                // Так как старый SDK не дает прямого свойства FriendList, 
                // мы выводим добавленных друзей. При получении OnStatusUpdate 
                // они будут корректно инициализироваться в UI.
                textComponent.text = $"{name} — <color=orange>Обновление...</color>";
            }
        }
    }

    private void SaveFriendsToPrefs()
    {
        string combinedNames = string.Join(";", friendNamesList);
        PlayerPrefs.SetString("SavedGameFriendList", combinedNames);
        PlayerPrefs.Save();
    }

    private void LoadFriendsFromPrefs()
    {
        if (PlayerPrefs.HasKey("SavedGameFriendList"))
        {
            string combinedNames = PlayerPrefs.GetString("SavedGameFriendList");
            if (!string.IsNullOrEmpty(combinedNames))
            {
                friendNamesList = new List<string>(combinedNames.Split(';'));
            }
        }
    }

    #region IChatClientListener Реализация интерфейса Photon Chat

    public void OnStatusUpdate(string user, int status, bool gotMessage, object message)
    {
        Debug.Log($"[Friends] Статус друга {user} изменился на код: {status}");

        // Ищем в контейнере UI строку нужного друга и меняем статус прямо в ней
        foreach (Transform child in friendListContainer)
        {
            TMP_Text textComponent = child.GetComponentInChildren<TMP_Text>();
            if (textComponent != null && textComponent.text.Contains(user))
            {
                // В Photon Chat статус 0 — это Offline (Не в сети). Все что выше (обычно 2) — Online (В сети)
                string onlineStatus = (status > 0) ? "<color=green>В сети</color>" : "<color=red>Не в сети</color>";
                textComponent.text = $"{user} — {onlineStatus}";
                break;
            }
        }
    }

    public void OnConnected()
    {
        Debug.Log("[Friends] Успешно подключено к Photon Chat.");
        if (friendNamesList.Count > 0)
        {
            chatClient.AddFriends(friendNamesList.ToArray());
        }
    }

    public void OnGetMessages(string channelName, string[] senders, object[] messages) { }
    public void OnPrivateMessage(string sender, object message, string channelName) { }
    public void OnSubscribed(string[] channels, bool[] results) { }
    public void OnUnsubscribed(string[] channels) { }
    public void OnChatStateChange(ChatState state) { }
    public void OnDisconnected() => Debug.LogWarning("[Friends] Отключено от Photon Chat.");
    public void DebugReturn(ExitGames.Client.Photon.DebugLevel level, string message) { }

    #endregion
}