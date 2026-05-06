using Code.Animals;
using System.Collections.Generic;
using UnityEngine;

public enum GachaRarity
{
    Common = 70,
    Rare = 20,
    Epic = 9,
    Legendary = 1
}

[System.Serializable]
public class GachaItem
{
    public Animal AnimalPrefab;
    public GachaRarity Rarity;
}

[CreateAssetMenu(fileName = "GachaData", menuName = "SO/GachaData")]
public class GachaDataSO : ScriptableObject
{
    public List<GachaItem> AnimalPrefabs;
}
