using Code.CoreSystem;
using Code.Inventories;
using Code.Player;
using JES.Code.SoundSystem;
using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEngine;
using Work.JES.Code.Event;

[Serializable]
public class BuildingData
{
    public BuildingSO buildingSO;
    public bool isBuildable;
}

[Serializable]
public class UpgradeSet
{
    public int level;
    public List<BuildingSO> buildingSO;
}

public class BuildingManager : MonoBehaviour
{
    [SerializeField] private List<UpgradeSet> upgrades;
    [SerializeField] private InventoryManagerSO inventory;

    [SerializeField] private PlayerInputSO playerInputSO;

    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private BuildingListUI buildingListUI;
    [SerializeField] private BuildingSelectUI buildingSelectUI;
    [SerializeField] private List<BuildingData> buildingDatas;
    [SerializeField] private NavMeshSurface navMeshSurface;

    private Dictionary<int, List<BuildingSO>> _buildingUpgradeDict;
    private Building selectedBuilding;
    private bool isInBuildMode = false;
    private bool isBlock = false;

    private List<Building> buildings = new List<Building>();

    private void Awake()
    {
        _buildingUpgradeDict = new Dictionary<int, List<BuildingSO>>();
        for (int i = 0; i < upgrades.Count; i++)
        {
            _buildingUpgradeDict.Add(upgrades[i].level, upgrades[i].buildingSO);
        }
        
        if (buildingSelectUI != null)
        {
            buildingSelectUI.SetActive(false, false);
            UpdateBuildingIcons();
        }
        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),false));
        Bus<EnvPointUpEvent>.OnEvent += HandleEnvPointUpEvent;
        Bus<BuildingBuildedEvent>.OnEvent += HandleBuildingBuildedEvent;
        Bus<BlockEscEvent>.OnEvent += HandleBlockEscEvent;
    }

    private void HandleBuildingBuildedEvent(BuildingBuildedEvent evt)
    {
        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(), false));
        buildings.Add(evt.BuiltBuilding);
    }

    private void HandleEnvPointUpEvent(EnvPointUpEvent evt)
    {
        if (_buildingUpgradeDict.TryGetValue(evt.CurrentPoint, out List<BuildingSO> buildingList))
        {
            for (int i = 0; i < buildingList.Count; i++)
            {
                SetBuildingState(buildingList[i], true);
            }
        }
    }

    private void OnEnable()
    {
        if (playerInputSO == null) return;

        playerInputSO.OnBuildModePressedEvent += HandleBuildModePressed;
        playerInputSO.OnSelectBuildingEvent += HandleSelectBuilding;
        playerInputSO.OnInteractPressedEvent += StartPreview;
        playerInputSO.OnTabPressedEvent += HandleBuildingListKeyPressed;

    }

    private void HandleBuildingListKeyPressed()
    {
        if (buildingListUI == null) return;
        if (buildingListUI.IsOpen == -1) return;
        Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
        if (buildingListUI.IsOpen == 0)
        {
            RefrashBuildingListUI();

            buildingListUI.Open();
            Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(), true));
        }
        else
        {
            cam.gameObject.SetActive(false);
            buildingListUI.Close();
            Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(), false));
        }
    }

    public void RefrashBuildingListUI()
    {
        if (buildingListUI == null) return;
        buildingListUI.Clear();
        foreach (var building in buildings)
        {
            BuildingSO buildingSO = building.GetData();
            if (building.isUpgradable)
            {
                int price = 1000 * (building.currentUpgradeLevel + 1);
                buildingListUI.AddBuildingContent(buildingSO.buildingSprite, buildingSO.buildingName, buildingSO.buildingDescription
                    , () => DeleateBuilding(building), () => SearchBuilding(building)
                    , () => { building.UpgradeBuilding(price); RefrashBuildingListUI(); navMeshSurface.BuildNavMesh(); }
                    , price);
            }
            else
            {
                buildingListUI.AddBuildingContent(buildingSO.buildingSprite, buildingSO.buildingName, buildingSO.buildingDescription
                    , () => DeleateBuilding(building), () => SearchBuilding(building));
            }
        }
    }

    public void DeleateBuilding(Building building)
    {
        if (building == null) return;
        Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
        buildings.Remove(building);
        Destroy(building.gameObject);
        RefrashBuildingListUI();
    }

    public void SearchBuilding(Building building)
    {
        Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
        cam.gameObject.SetActive(false);
        cam.Follow = building.transform;
        cam.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        Bus<BlockEscEvent>.OnEvent -= HandleBlockEscEvent;
        Bus<EnvPointUpEvent>.OnEvent -= HandleEnvPointUpEvent;
        Bus<BuildingBuildedEvent>.OnEvent -= HandleBuildingBuildedEvent;
    }

    private void HandleBlockEscEvent(BlockEscEvent evt)
    {
        isBlock = evt.IsBlock;
    }

    private void StartPreview()
    {
        if (isInBuildMode)
        {
            if (selectedBuilding.TryStartBuild())
            {
                isInBuildMode = false;
            }
            return;
        }

        if (buildingSelectUI == null) return;
        if (buildingSelectUI.IsOn == false) return;

        BuildingSO currentBuildingSO = buildingSelectUI.GetCurrentBuilding();
        if (currentBuildingSO == null) return;

        // Check if player has enough resources to build
        if (!CheckCanBuild(currentBuildingSO))
        {
            return;
        }

        var cam = Camera.main;
        Vector3 spawnPos = Vector3.zero;
        if (cam != null)
        {
            spawnPos = cam.transform.position + cam.transform.forward * 5f;
        }

        selectedBuilding = Instantiate(currentBuildingSO.buildingPrefab, spawnPos, Quaternion.identity).GetComponent<Building>();
        if (selectedBuilding == null) return;

        selectedBuilding.SetBuildingSO(currentBuildingSO);

        buildingSelectUI.SetActive(false, true);

        selectedBuilding.StartPreviewMode(cam, playerInputSO, navMeshSurface);
        isInBuildMode = true;
        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),true));
    }

    private bool CheckCanBuild(BuildingSO buildingSO)
    {
        if (buildingSO == null || buildingSO.requireItems == null || buildingSO.requireItems.Count == 0)
            return true;

        if (inventory == null)
        {
            Debug.LogWarning("Inventory is not assigned!");
            return false;
        }

        for (int i = 0; i < buildingSO.requireItems.Count; i++)
        {
            var requirement = buildingSO.requireItems[i];
            if (requirement == null || requirement.item == null) continue;

            int currentCount = inventory.GetItemCount(requirement.item.Type, requirement.item);
            if (currentCount < requirement.amount)
            {
                // Show failure message
                if (buildingSelectUI != null)
                {
                    buildingSelectUI.ShowFailedMessage($"{requirement.item.Name} 부족 (필요: {requirement.amount}, 보유: {currentCount})");
                }
                return false;
            }
        }

        for (int i = 0; i < buildingSO.requireItems.Count; i++)
        {
            var requirement = buildingSO.requireItems[i];
            if (requirement == null || requirement.item == null) continue;
            inventory.RemoveItem(requirement.item, requirement.amount);
        }

        return true;
    }

    private void OnDisable()
    {
        if (playerInputSO == null) return;

        playerInputSO.OnBuildModePressedEvent -= HandleBuildModePressed;
        playerInputSO.OnSelectBuildingEvent -= HandleSelectBuilding;
        playerInputSO.OnInteractPressedEvent -= StartPreview;
        playerInputSO.OnTabPressedEvent -= HandleBuildingListKeyPressed;
    }

    private void HandleBuildModePressed()
    {
        if (buildingSelectUI == null) return;
        if (isInBuildMode)
        {
            selectedBuilding.CancelBuild();
            isInBuildMode = false;
            return;
        }

        if (isBlock)
        {
            if (buildingSelectUI.IsOn)
            {
                buildingSelectUI.SetActive(false, true);
                if (buildingSelectUI.IsOn)
                    UpdateBuildingIcons();
                Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(), buildingSelectUI.IsOn));
            }
            return;
        }
        buildingSelectUI.SetActive(!buildingSelectUI.IsOn, true);
        if (buildingSelectUI.IsOn)
            UpdateBuildingIcons();

        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),buildingSelectUI.IsOn));
        Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Basic));
    }

    private void HandleSelectBuilding(int direction)
    {
        if (buildingSelectUI == null) return;
        if (!buildingSelectUI.IsOn) return;

        buildingSelectUI.SelectIcon(direction);
    }

    private void UpdateBuildingIcons()
    {
        if (buildingSelectUI == null) return;

        buildingSelectUI.ClearIcons();

        if (buildingDatas == null || buildingDatas.Count == 0) return;

        foreach (var data in buildingDatas)
        {
            if (data == null) continue;
            if (!data.isBuildable) continue;
            if (data.buildingSO == null) continue;

            buildingSelectUI.AddBuildingIcon(data.buildingSO);
        }
    }

    public void SetBuildingState(BuildingSO buildingSO, bool state)
    {
        if (buildingSO == null) return;
        if (buildingDatas == null || buildingDatas.Count == 0) return;

        var changed = false;

        for (int i = 0; i < buildingDatas.Count; i++)
        {
            var data = buildingDatas[i];
            if (data != null && data.buildingSO == buildingSO)
            {
                if (data.isBuildable != state)
                {
                    data.isBuildable = state;
                    changed = true;
                }
                break;
            }
        }

        if (changed && buildingSelectUI != null && buildingSelectUI.IsOn)
        {
            UpdateBuildingIcons();
        }
    }
}