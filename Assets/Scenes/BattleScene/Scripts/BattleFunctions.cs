using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleFunctions : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private GameObject damagePopupPrefab;

    private List<GameObject> activePopups = new List<GameObject>();
    private TurnOrder turnOrderScript;
    private float timerCountdown = 0;
    private bool isTimerRunning = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       turnOrderScript = battleManager.turnOrder.GetComponent<TurnOrder>();
    }

    private void Update()
    {
        if (isTimerRunning)
        {
            timerCountdown -= Time.deltaTime;

            if (timerCountdown <= 0.0f)
            {
                foreach (GameObject popUP in activePopups) 
                {
                    if (popUP != null)
                    {
                        Destroy(popUP);
                    }
                }
                activePopups.Clear();

                isTimerRunning = false;
                turnOrderScript.EndTurn();
            }
        }
    }

    public void DealDamage()
    {
        ActiveEntities dealer = null;
        ActiveEntities target = null;

        if (turnOrderScript.currentTurn == TurnOrder.Turn.Player)
        {
            dealer = battleManager.combatData.activeEntities.Find(e => e.isPlayer == true);
            target = battleManager.combatData.activeEntities.Find(e => e.isPlayer == false);
        }
        else
        {
            dealer = battleManager.combatData.activeEntities.Find(e => e.isPlayer == false);
            target = battleManager.combatData.activeEntities.Find(e => e.isPlayer == true);
        }

        float finalDamage = dealer.attack - target.defend;
        finalDamage = Mathf.Max(finalDamage, 1);

        target.currentHP -= finalDamage;
        AudioManager.instance.PlaySFX(AudioManager.instance.attackSound, 0.8f);
        battleManager.uiBattle.UpdateHPValue();

        //Animator activeAnimation = dealer.realObject.GetComponent<Animator>();
        //activeAnimation.Play("Attack");

        turnOrderScript.ChangeState();

        GameObject popupInstance = Instantiate(damagePopupPrefab, battleManager.uiBattle.transform);
        popupInstance.transform.position = target.realObject.transform.position + new Vector3(0, 100, 0);
        popupInstance.GetComponentInChildren<Text>().text = $"-{finalDamage}";

        activePopups.Add(popupInstance);

        if (target.defend > 0)
        {
            target.defend = 0;
        }

        timerCountdown = 2.5f;
        isTimerRunning = true;
    }

    public void DoDefend()
    {
        ActiveEntities player = null;

        player = battleManager.combatData.activeEntities.Find(e => e.isPlayer == true);

        player.defend += 20.0f;

        turnOrderScript.ChangeState();
        timerCountdown = 2.5f;
        isTimerRunning = true;

    }

    //public IEnumerator PlayDeathAnimation()
    //{
    //
    //}

    //public IEnumerator PlayAnimationCoroutine(ActiveEntities dealer)
    //{
      //  Animator activeAnimator = dealer.realObject.GetComponent<Animator>();

       // activeAnimator.Play("Attack");

       // yield return new WaitUntil(() => activeAnimator.GetCurrentAnimatorStateInfo(0).IsName("Attack") == false);

       // yield return new WaitForSeconds(1.0f);

        
   // }
}
