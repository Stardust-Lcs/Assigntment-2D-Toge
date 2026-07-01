//using UnityEditor.Animations;
using UnityEngine;

[CreateAssetMenu(fileName = "EntityData", menuName = "Scriptable Objects/EntityData")]
public class EntityData : ScriptableObject
{
    [Header("Identity")]
    public string objectName;
    public Sprite objectSprite;
    //public AnimatorController objectAnimation;

    [Header("Stats")]
    public int objectMaxHP;
    public float objectAtkPower;
    public float objectDefend;
}
