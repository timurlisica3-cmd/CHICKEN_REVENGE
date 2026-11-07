using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject interFace;
    public GameObject copyOfSettings;
    public bool cameraModeTurned = false;

    public void CameraModeChange()
    {
        if (cameraModeTurned == false)
        {
            // Если режим выключен — гасим интерфейс, включаем настройки и ставим флаг в true
            interFace.SetActive(false);
            copyOfSettings.SetActive(true);
            cameraModeTurned = true;
        }
        else
        {
            // Если режим уже включен — возвращаем интерфейс, гасим настройки и ставим флаг в false
            interFace.SetActive(true);
            copyOfSettings.SetActive(false);
            cameraModeTurned = false;
        }
    }
}