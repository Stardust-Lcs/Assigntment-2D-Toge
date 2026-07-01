using UnityEngine;
//using UnityEditor.Animations;

[System.Serializable]
public class ActiveEntities
{
    public string name;
    public float currentHP;
    public float maxHP;
    public float attack;
    public bool isPlayer;
    //public AnimatorController animation;
    public float defend;

    public GameObject realObject;

    public ActiveEntities(EntityData data, bool isPlayer, GameObject realObject)
    {
        name = data.objectName;
        maxHP = data.objectMaxHP;
        currentHP = data.objectMaxHP;
        attack = data.objectAtkPower;
        this.isPlayer = isPlayer;
        //animation = data.objectAnimation;
        this.realObject = realObject;
        this.defend = data.objectDefend;
    }
}
