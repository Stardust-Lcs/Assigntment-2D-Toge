using System.Collections.Generic;
using UnityEngine;

public class CombatSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] BattleManager battleManager;

    [Header("Marker")]
    [SerializeField] private Transform enemyMarker;
    [SerializeField] private Transform playerMarker;

    [Header("Prefabs")]
    [SerializeField] private GameObject enemyCombatPrefab;
    [SerializeField] private GameObject playerCombatPrefab;

    public void SpawnEntities()
    {
        var spawnedPlayer = Instantiate(playerCombatPrefab, playerMarker.position, Quaternion.identity, playerMarker);
        var spawnedEnemy = Instantiate(enemyCombatPrefab, enemyMarker.position, Quaternion.identity, enemyMarker);

        battleManager.combatData.SetUpDatas(spawnedEnemy, spawnedPlayer);
    }
}
