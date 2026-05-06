using System.Collections.Generic;
using LitMotion;
using LitMotion.Extensions;
using TMPro;
using UnityEngine;

public class BuildingSelectUI : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Transform buildingIconParent;
    [SerializeField] private BuildingIcon buildingIconPrefab;
    [SerializeField] private TMP_Text faildMessage;

    private List<BuildingIcon> buildingIcons = new List<BuildingIcon>();
    private int currentIndex = -1;

    public bool IsOn { get; private set; }

    public void SetActive(bool active, bool useAnimation = false)
    {
        IsOn = active;

        if (active)
            gameObject.SetActive(true);

        Vector2 from = active ? new Vector2(0, -200) : Vector2.zero;
        Vector2 to = active ? Vector2.zero : new Vector2(0, -200);

        if (useAnimation)
        {
            LMotion.Create(from, to, 0.2f)
                .WithEase(Ease.InOutSine)
                .WithOnComplete(() =>
                {
                    if (active == false)
                        gameObject.SetActive(false);
                })
                .BindToAnchoredPosition(rectTransform);
        }
        else
        {
            rectTransform.anchoredPosition = to;
            if (active == false)
                gameObject.SetActive(false);
        }
    }

    public void ClearIcons()
    {
        currentIndex = -1;
        buildingIcons.Clear();
        foreach (Transform child in buildingIconParent)
        {
            Destroy(child.gameObject);
        }
    }

    public void AddBuildingIcon(BuildingSO buildingSO)
    {
        var icon = Instantiate(buildingIconPrefab, buildingIconParent);
        buildingIcons.Add(icon);
        icon.SetBuildingIcon(buildingSO);

        if (currentIndex == -1)
        {
            currentIndex = 0;
            icon.SetInformationPopup(true, true);
        }
        else
        {
            icon.SetInformationPopup(false);
        }
    }

    /// <param name="direction">선택 항목을 이동할 방향. 양수 값을 지정하면 다음 아이콘을 선택하고, 음수 값을 지정하면 이전 아이콘을 선택.
    /// 0인 경우 선택 항목 변경이 발생하지 않음.</param>
    public void SelectIcon(int direction)
    {
        if (IsOn == false) return;
        if (direction == 0) return;
        if (buildingIcons.Count == 0) return;

        if (currentIndex < 0 || currentIndex >= buildingIcons.Count)
        {
            currentIndex = 0;
        }
        else
        {
            buildingIcons[currentIndex].SetInformationPopup(false, false);
        }

        currentIndex += direction > 0 ? 1 : -1;

        if (currentIndex >= buildingIcons.Count)
        {
            currentIndex = 0;
        }
        else if (currentIndex < 0)
        {
            currentIndex = buildingIcons.Count - 1;
        }

        buildingIcons[currentIndex].SetInformationPopup(true, true);
    }

    public void ShowFailedMessage(string message)
    {
        if (faildMessage == null) return;
        faildMessage.gameObject.SetActive(false);
        faildMessage.alpha = 1f;
        faildMessage.text = message;
        faildMessage.gameObject.SetActive(true);
        LMotion.Create(1f, 0f, 1f)
            .WithEase(Ease.OutSine)
            .WithOnComplete(() =>
            {
                faildMessage.gameObject.SetActive(false);
            })
            .Bind(alpha => faildMessage.alpha = alpha);
    }

    public BuildingSO GetCurrentBuilding()
    {
        if (currentIndex < 0 || currentIndex >= buildingIcons.Count)
            return null;
        return buildingIcons[currentIndex] != null ? buildingIcons[currentIndex].BuildingSO : null;
    }
}
