using System.Collections.Generic;
using UnityEngine;
using Work.JES.Code.Items;

[System.Serializable]
public class BuildingRequirement
{
    public ResourceDataSO item;
    public int amount;
}

[CreateAssetMenu(fileName = "BuildingData", menuName = "SO/BuildingSystem/BuildingData")]
public class BuildingSO : ScriptableObject
{
    public string buildingName;
    public string buildingDescription;
    public int point;
    public Sprite buildingSprite;
    public List<BuildingRequirement> requireItems;
    public GameObject buildingPrefab;
    public BuildingSO upgradeBuilding;
}
