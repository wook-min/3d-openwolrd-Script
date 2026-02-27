using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStatData", menuName = "Game Data/CharacterStatData")]
public class CharacterStatData : ScriptableObject
{
    public float maxHP;
    public float attackPower;
    public float defense;
    public float criticalChance;
    public float criticalDamage;
    public float walkSpeed;
    public float runSpeed;
    public float rotateSpeed;
    public float detectRange;


    public SkillData[] skills;
}
