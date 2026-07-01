using System.Collections.Generic;
using UnityEngine;

public class CombatData : MonoBehaviour
{
    [Header("Resources")]
    [SerializeField] private List<EntityData> enemyResources = new List<EntityData>();
    [SerializeField] private List<EntityData> playerResources = new List<EntityData>();
    [SerializeField] public List<ActiveEntities> activeEntities = new List<ActiveEntities>();

    [Header("References")]
    [SerializeField] private BattleManager battleManager;

    public float savedPlayerHP;

    public void SaveActivePlayer()
    {
        ActiveEntities player = activeEntities.Find(e => e.isPlayer == true);

        if (player != null)
        {
            savedPlayerHP = player.currentHP;
        }
    }

    public void SetUpDatas(GameObject enemy, GameObject player)
    {
       GrabDataResources();

       SpriteRenderer enemySprite = enemy.GetComponent<SpriteRenderer>();
       SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();

       int randomizedIndex = Random.Range(0, enemyResources.Count);

       enemySprite.sprite = enemyResources[randomizedIndex].objectSprite;
       playerSprite.sprite = playerResources[0].objectSprite;

       ActiveEntities activeEnemy = new ActiveEntities(enemyResources[randomizedIndex], false, enemy);
       activeEntities.Add(activeEnemy);
       
        ActiveEntities activePlayer = new ActiveEntities(playerResources[0],true, player);
        if (savedPlayerHP > 0)
        {
            activePlayer.currentHP = savedPlayerHP;
        }
        else
        {
            activePlayer.currentHP = playerResources[0].objectMaxHP;
        }

       activeEntities.Add(activePlayer);
       battleManager.uiBattle.UpdateHPValue();

    }

    public void GrabDataResources()
    {
        if (enemyResources.Count == 0)
        {
            EntityData[] enemyDatas = Resources.LoadAll<EntityData>("Enemy");

            enemyResources.AddRange(enemyDatas);
        }

        if (playerResources.Count == 0)
        {
            EntityData[] playerDatas = Resources.LoadAll<EntityData>("Player");

            playerResources.AddRange(playerDatas);
        }


        //foreach (EntityData data in enemyDatas) 
        //{
        //  Debug.Log($"Found and loaded: {data.objectName}");
        //}
    }
    
    
}
