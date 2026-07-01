using NUnit.Framework.Internal.Commands;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TurnOrder : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BattleManager battleManager;
    public enum Turn {Player, Enemy, Win, Lose }
    public Turn currentTurn = Turn.Player;

    private void EnemyTurn()
    {
        if (currentTurn == Turn.Enemy) 
        {
            battleManager.battleFunctions.DealDamage();
        }
        else
        {
            return;
        }
    }

    public void ChangeState()
    {
        ActiveEntities enemyEntity = battleManager.combatData.activeEntities.Find(e => e.isPlayer == false);
        ActiveEntities playerEntity = battleManager.combatData.activeEntities.Find(e => e.isPlayer == true);

        if (enemyEntity.currentHP <= 0)
        {
            currentTurn = Turn.Win;
            battleManager.HideUIButtons(false);
        }
        else if(playerEntity.currentHP <= 0)
        {
            currentTurn = Turn.Lose;
            battleManager.HideUIButtons(false);
        }

        else if (currentTurn == Turn.Player)
        {
            currentTurn = Turn.Enemy;
            battleManager.HideUIButtons(false);
        }
        else
        {
           currentTurn = Turn.Player;
           battleManager.HideUIButtons(true);
        }
    }

    public void EndTurn()
    {
        if (currentTurn == Turn.Win)
        {
            battleManager.global.StartCoroutine(battleManager.global.ChangeSceneOverworld());
            
        }
        else if (currentTurn == Turn.Lose)
        {
            return;
        }
        else if (currentTurn == Turn.Enemy)
        { 
            EnemyTurn();
        }
       
    }

    public void LoseState()
    {
        SceneManager.LoadScene("TitleScreen");
    }
}
