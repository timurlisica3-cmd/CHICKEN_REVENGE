using UnityEngine;

public class WindowController : MonoBehaviour
{
    // ћетод дл€ вызова по нажатию на UI-кнопку
    public void ToggleFullscreen()
    {
        // ѕереключает состо€ние: если был полный экран Ч станет оконный, и наоборот
        Screen.fullScreen = !Screen.fullScreen;
    }

    // (ќпционально) ѕереключение на кнопку F11 на клавиатуре
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }
}