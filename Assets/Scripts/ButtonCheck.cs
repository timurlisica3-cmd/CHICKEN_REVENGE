using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonCheck : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Мышка навелась прямо на кнопку настроек!");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Мышка физически кликнула по кнопке настроек!");
    }
}