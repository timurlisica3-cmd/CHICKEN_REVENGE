using System;
using TMPro;
using UnityEngine;

public class PlayerLevelWidget : MonoBehaviour
{
    public RectTransform progressLine;

    public TextMeshProUGUI playerLevelLabel;

    private void Start()
    {
        StatisticsManager.ExpChanged = (Action)Delegate.Combine(StatisticsManager.ExpChanged, new Action(OnExpChanged));
        OnExpChanged();
    }

    private void OnExpChanged()
    {
        if (playerLevelLabel == null)
        {
            Debug.LogError("В скрипте PlayerLevelWidget не привязан 'playerLevelLabel' в инспекторе");
            return;
        }

        if (DataModel.instance == null)
        {
            Debug.LogWarning("ataModel.instance еще не инициализирован.");
            return;
        }

        playerLevelLabel.text = DataModel.instance.PlayerLevelIndex.ToString();

        if (progressLine != null)
        {
            progressLine.SetLocalPositionX(0f - progressLine.sizeDelta.x + (float)DataModel.PlayerExp * 1f / (float)DataModel.instance.CurrentLevelMaxExp() * progressLine.sizeDelta.x);
        }
    }

    private void OnDestroy()
    {
        StatisticsManager.ExpChanged = (Action)Delegate.Remove(StatisticsManager.ExpChanged, new Action(OnExpChanged));
    }
}