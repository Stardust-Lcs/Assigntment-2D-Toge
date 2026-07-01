using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.EventSystems.EventTrigger;

public class BattleManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public GameObject sceneRoot;
    [SerializeField] public TurnOrder turnOrder;
    [SerializeField] public BattleFunctions battleFunctions;
    [SerializeField] public CombatSpawner combatSpawner;
    [SerializeField] public CombatData combatData;
    [SerializeField] public UIBattle uiBattle;
    [SerializeField] public Global global;
    
    void Start()
    {
        //InstantiateBattle();
    }

    void Update()
    {
        //if (Input.GetKeyUp(KeyCode.Escape))
        //{
          //  HideUIButtons();
        //}
    }

    public void InstantiateBattle() 
    {
        combatSpawner.SpawnEntities();
        turnOrder.currentTurn = TurnOrder.Turn.Player;
        HideUIButtons(true);
    }
    
   public void HideUIButtons(bool isOn)
   {
        Transform buttonsContainer = uiBattle.transform.Find("ButtonsContainer");
        buttonsContainer.gameObject.SetActive(isOn);
  
    }
   
   
}
 