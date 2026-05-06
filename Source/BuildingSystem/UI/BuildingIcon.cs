using TMPro;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.UI;
using System;

public class BuildingIcon : MonoBehaviour
{
    [SerializeField] private TMP_Text buildingNameText;
    [SerializeField] private Image iconImage;

    [SerializeField] private RectTransform information;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Transform requirementsParent;
    [SerializeField] private ResourceIcon requirementPrefab;

    public BuildingSO BuildingSO { get; private set; }

    public void SetBuildingIcon(BuildingSO buildingSO)
    {
        if (buildingSO == null)
        {
            iconImage.sprite = null;
            buildingNameText.text = "";
            descriptionText.text = "";
            foreach (Transform child in requirementsParent)
                Destroy(child.gameObject);
            return;
        }

        BuildingSO = buildingSO;

        iconImage.sprite = buildingSO.buildingSprite;
        buildingNameText.text = buildingSO.buildingName;
        descriptionText.text = buildingSO.buildingDescription;

        foreach (Transform child in requirementsParent)
        {
            Destroy(child.gameObject);
        }

        var requirements = buildingSO.requireItems;
        if (requirements == null) return;

        foreach (var item in requirements)
        {
            if (item == null || item.item == null) continue;

            var reqIcon = Instantiate(requirementPrefab, requirementsParent);
            reqIcon.SetIcon(item.item.Icon);
            reqIcon.SetAmount(item.amount);
        }
    }

    public void SetInformationPopup(bool active, bool useAnimation = false)
    {
        if (useAnimation == false)
        {
            information.gameObject.SetActive(active);
        }
        else
        {
            if (active)
                information.gameObject.SetActive(true);

            Vector2 from = active ? Vector2.zero : Vector2.one;
            Vector2 to = active ? Vector2.one : Vector2.zero;

            LMotion.Create(from, to, 0.2f)
                .WithEase(Ease.InOutSine)
                .WithOnComplete(() =>
                {
                    if (!active)
                        information.gameObject.SetActive(false);
                })
                .BindToLocalScaleXY(information);
        }
    }
}
