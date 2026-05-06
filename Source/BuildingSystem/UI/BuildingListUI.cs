using UnityEngine;
using LitMotion;
using LitMotion.Extensions;
using System;

public class BuildingListUI : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private Transform contentParent;
    [SerializeField] private BuildingContent buildingContentPrefab;

    // 1이면 열림, 0이면 닫힘, -1이면 애니메이션 중
    public int IsOpen { get; private set; }

    public void Open()
    {
        IsOpen = -1;

        LMotion.Create(-500f, 0f, 0.3f)
            .WithEase(Ease.InOutCubic)
            .WithOnComplete(() => IsOpen = 1)
            .BindToAnchoredPositionX(panel);
    }

    public void Close()
    {
        IsOpen = -1;

        LMotion.Create(0f, -500f, 0.3f)
            .WithEase(Ease.InOutCubic)
            .WithOnComplete(() => IsOpen = 0)
            .BindToAnchoredPositionX(panel);
    }

    public void Clear()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
    }
    public void AddBuildingContent(Sprite icon, string name, string desc, Action deleateAction, Action serchAction)
    {
        BuildingContent newContent = Instantiate(buildingContentPrefab, contentParent);
        newContent.SetIcon(icon);
        newContent.SetName(name);
        newContent.SetDesc(desc);
        newContent.SetDeleateBtn(() => deleateAction?.Invoke());
        newContent.SetSerchBtn(() => serchAction?.Invoke());
    }
    public void AddBuildingContent(Sprite icon, string name, string desc, Action deleateAction, Action serchAction, Action upgradeAction, int price)
    {
        BuildingContent newContent = Instantiate(buildingContentPrefab, contentParent);
        newContent.SetIcon(icon);
        newContent.SetName(name);
        newContent.SetDesc(desc);
        newContent.SetDeleateBtn(() => deleateAction?.Invoke());
        newContent.SetSerchBtn(() => serchAction?.Invoke());
        newContent.SetUpgradeBtn(() => upgradeAction?.Invoke(), price);
    }
}
