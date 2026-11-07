using System;
using UnityEngine;

public class GameModeSelectionMenu : MonoBehaviour
{
    public Action<GameMode> OnGameModeSelected;

    // ВАЖНО: Эта строка должна быть внутри класса!
    public GameMode CurrentGameMode { get; private set; } = GameMode.PvP;

    private void Start()
    {
        DeathmatchSelected();
    }

    public void DeathmatchSelected()
    {
        CurrentGameMode = GameMode.PvP; // Запоминаем режим
        if (OnGameModeSelected != null)
        {
            OnGameModeSelected(GameMode.PvP);
        }
    }

    public void TeamfightSelected()
    {
        CurrentGameMode = GameMode.TeamFight; // Запоминаем режим
        if (OnGameModeSelected != null)
        {
            OnGameModeSelected(GameMode.TeamFight);
        }
    }

    public void BattleRoyalePvPSelected()
    {
        CurrentGameMode = GameMode.BattleRoyalePvP; // Запоминаем режим
        if (OnGameModeSelected != null)
        {
            OnGameModeSelected(GameMode.BattleRoyalePvP);
        }
    }

    public void BattleRoyaleTeamsSelected()
    {
        CurrentGameMode = GameMode.BattleRoyaleTeams; // Запоминаем режим
        if (OnGameModeSelected != null)
        {
            OnGameModeSelected(GameMode.BattleRoyaleTeams);
        }
    }
}