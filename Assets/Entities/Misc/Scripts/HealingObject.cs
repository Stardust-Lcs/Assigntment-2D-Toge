using UnityEngine;

public class HealingObject : MonoBehaviour, IInteractable
{
    public bool isOpened { get; private set; }
    public string HealingObjectID { get; private set; }

    [SerializeField] private CombatData combatData;

    void Start()
    {
        HealingObjectID ??= GlobalHelper.GenerateUniqueID(gameObject);
    }


    public bool CanInteract()
    {
        return !isOpened;
    }

    public void Interact()
    {
        UseItem();
    }

    private void UseItem()
    {
        if (combatData.savedPlayerHP > 0 && combatData.savedPlayerHP < 40f )
        {
            combatData.savedPlayerHP += 20.0f;
            combatData.savedPlayerHP = Mathf.Min(combatData.savedPlayerHP, 40);
            AudioManager.instance.PlaySFX(AudioManager.instance.healSound, 1.0f);
            Debug.Log($"HP Healed : +20 ");
        }
        else
        {
            Debug.Log("HP Null or Full");
        }
    }
}
