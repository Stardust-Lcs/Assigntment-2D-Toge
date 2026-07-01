using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class UIBattle : MonoBehaviour
{
    //public enum Mode { Targeting, ChooseActions }
    //public Mode currentMode = Mode.ChooseActions;

    [Header("References")]
    [SerializeField] GameObject buttonPrefab;
    [SerializeField] Transform buttonsContainer;
    [SerializeField] Text playerHPText;
    [SerializeField] Text enemyHPText;
    [SerializeField] BattleManager battleManager;

    private List<GameObject> spawnedButtonsMenu = new List<GameObject>();
    private int currentButtonMenu = 0;

    private List<string> battleOptions = new List<string>() {"Attack", "Defend" };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InstantiateButtons(battleOptions);
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnedButtonsMenu.Count == 0) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
        currentButtonMenu = (currentButtonMenu + 1) % spawnedButtonsMenu.Count;
        UpdateVisual();
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentButtonMenu = (currentButtonMenu - 1 + spawnedButtonsMenu.Count) % spawnedButtonsMenu.Count;
            UpdateVisual();
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            ExecuteSelectedButton();
        }
        
    }

    public void InstantiateButtons(List<string> actions)
    {
        foreach(GameObject btn in spawnedButtonsMenu) Destroy(btn);
        spawnedButtonsMenu.Clear();

        foreach (string optionName in actions)
        {
            GameObject newBtn = Instantiate(buttonPrefab, buttonsContainer);
            newBtn.GetComponentInChildren<Text>().text = optionName;
            spawnedButtonsMenu.Add(newBtn);
            
            Button newBtnComponent = newBtn.GetComponentInChildren<Button>();

            switch(optionName)
            {
                case "Attack":
                    newBtnComponent.onClick.AddListener(Attack);
                    break;
                case "Defend":
                    newBtnComponent.onClick.AddListener(Defend);
                    break;
            }
        }

        currentButtonMenu = 0;
        UpdateVisual();
    }

    public void UpdateHPValue()
    {
        ActiveEntities player = null;
        ActiveEntities enemy = null;

        player = battleManager.combatData.activeEntities.Find(e => e.isPlayer == true);
        enemy = battleManager.combatData.activeEntities.Find(e => e.isPlayer == false);

        playerHPText.text = $"{player.currentHP}";
        enemyHPText.text = $"{enemy.currentHP}";
    }

    private void UpdateVisual()
    {
        for (int i = 0; i < spawnedButtonsMenu.Count; i++)
        {
            Image btnImage = spawnedButtonsMenu[i].GetComponent<Image>();
            if (i == currentButtonMenu)
            {
                btnImage.color = Color.yellow;
            }
            else
            {
                btnImage.color = Color.white;
            }
        }
    }

    private void ExecuteSelectedButton()
    {
        Button currentBtn = spawnedButtonsMenu[currentButtonMenu].GetComponent<Button>();
        battleManager.HideUIButtons(true);
        currentBtn.onClick.Invoke();
    }

    private void Attack()
    {
        battleManager.battleFunctions.DealDamage();
        Debug.Log("Attack");
    }

    private void Defend()
    {
        battleManager.battleFunctions.DoDefend();
        Debug.Log("Defend");
    }
}
