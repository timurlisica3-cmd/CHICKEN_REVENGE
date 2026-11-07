using UnityEngine;
using UnityEngine.UI;
using TMPro; // Подключаем библиотеку TextMeshPro

public class LanButtonHandler : MonoBehaviour
{
    [Header("UI элементы")]
    // Сюда в инспекторе перетащите текстовое поле ввода IP (InputField)
    public InputField ipInputField;

    // Сюда в инспекторе перетащите текст TextMeshPro для вывода ошибок
    public TMP_Text errorStatusText;

    private void Start()
    {
        // Очищаем текст ошибки при старте сцены
        if (errorStatusText != null)
        {
            errorStatusText.text = string.Empty;
        }
    }

    // Этот метод привяжите к кнопке "Создать Хост"
    public void OnClickCreateHost()
    {
        ClearErrorText();
        MultiplayerController.instance.ConnectAsLANHostExtension(this);
    }

    // Этот метод привяжите к кнопке "Подключиться к Хосту"
    public void OnClickConnectToClient()
    {
        ClearErrorText();
        if (ipInputField != null && !string.IsNullOrEmpty(ipInputField.text))
        {
            MultiplayerController.instance.ConnectAsLANClientExtension(ipInputField.text, this);
        }
        else
        {
            ShowError("Ошибка: Введите IP-адрес хоста!");
        }
    }

    // Метод, который мы будем вызывать при любой сетевой ошибке
    public void ShowError(string message)
    {
        if (errorStatusText != null)
        {
            errorStatusText.gameObject.SetActive(true);
            errorStatusText.text = message;
        }
        Debug.LogError(message);
    }

    private void ClearErrorText()
    {
        if (errorStatusText != null)
        {
            errorStatusText.text = string.Empty;
        }
    }
}

// Класс-расширение, который перехватывает ошибки Photon и выводит их через UI
public static class MultiplayerControllerExtensions
{
    public static void ConnectAsLANHostExtension(this MultiplayerController controller, LanButtonHandler uiHandler)
    {
        controller.DisconnectToPhoton();
        GameConnectionScreen.instance.PrintLog("Запуск локального сервера...");

        // Подписываемся на событие неудачи
        controller.ConnectionFailed = () => {
            uiHandler.ShowError("Не удалось запустить локальный сервер. Проверьте PhotonControl!");
        };

        string localIP = "127.0.0.1";
        int port = 5055;

        bool isConnecting = PhotonNetwork.ConnectToMaster(localIP, port, "v" + controller.photonGameVersion, MultiplayerController.lobby.Name);

        if (!isConnecting)
        {
            uiHandler.ShowError("Критическая ошибка: Сервер PhotonControl не запущен на ПК!");
        }
    }

    public static void ConnectAsLANClientExtension(this MultiplayerController controller, string serverIP, LanButtonHandler uiHandler)
    {
        controller.DisconnectToPhoton();
        GameConnectionScreen.instance.PrintLog("Подключение к LAN хосту...");

        // Подписываемся на событие неудачи подключения к хосту
        controller.ConnectionFailed = () => {
            uiHandler.ShowError($"Не удалось подключиться к {serverIP}. Неверный IP или хост закрыл игру.");
        };

        controller.PhotonJoinRoomFailed = () => {
            uiHandler.ShowError("Комната локальной сети полная или больше не существует.");
        };

        int port = 5055;

        bool isConnecting = PhotonNetwork.ConnectToMaster(serverIP, port, "v" + controller.photonGameVersion, MultiplayerController.lobby.Name);

        if (!isConnecting)
        {
            uiHandler.ShowError("Ошибка: Неверный формат IP-адреса или сеть недоступна.");
        }
    }
}