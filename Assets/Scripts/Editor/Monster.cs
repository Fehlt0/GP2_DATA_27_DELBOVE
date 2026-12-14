using UnityEngine;

public enum Element
{
    Fire,
    Water,
    Earth,
    Air
}

// Une résistance : "ce monstre encaisse X % de dégâts en moins venant de cet élément".
[System.Serializable]
public class Resistance
{
    public Element element;
    [Range(0, 100)] public int percent;
}

[CreateAssetMenu(fileName = "NewMonster", menuName = "Exercice/Monster")]
public class Monster : ScriptableObject
{
    public const int MaxLife = 200;
    public const int DefaultLife = 50;
    public const int DefaultAttack = 10;

    public string monsterName;
    public Sprite icon;
    [Range(1, MaxLife)] public int life = DefaultLife;
    public int attack = DefaultAttack;
    public Resistance[] resistances = new Resistance[0];

    public int GetDamageTaken(Element pElement, int pPower)
    {
        int lPercent = 0;
        foreach (Resistance lResistance in resistances)
        {
            if (lResistance.element == pElement && lResistance.percent > lPercent)
                lPercent = lResistance.percent;
        }
        return pPower * (100 - lPercent) / 100;
    }
}