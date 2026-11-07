using UnityEngine;
using TMPro;

public class FPSManager : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown fpsDropdown;

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        int savedIndex = PlayerPrefs.GetInt("FPS_Setting_Index", 1);
        if (fpsDropdown != null)
        {
            fpsDropdown.value = savedIndex;
        }
        ApplyFPS(savedIndex);
    }

    // Этот метод будет вызываться при смене значения в Dropdown
    public void OnFPSChanged(int index)
    {
        ApplyFPS(index);

        // Сохраняем выбор игрока, чтобы он не сбрасывался при перезапуске
        PlayerPrefs.SetInt("FPS_Setting_Index", index);
        PlayerPrefs.Save();
    }

    private void ApplyFPS(int index)
    {
        switch (index)
        {
            case 0:
                Application.targetFrameRate = 30;
                break;
            case 1:
                Application.targetFrameRate = 60;
                break;
            case 2:
                Application.targetFrameRate = 120;
                break;
            case 3:
                Application.targetFrameRate = 144;
                break;
            case 4:
                Application.targetFrameRate = -1; // Без ограничений
                break;
        }
    }
}