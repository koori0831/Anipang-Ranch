using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingContent : MonoBehaviour
{
    [SerializeField] private Image Icon;
    [SerializeField] private TMP_Text NameText, DescText, UpgPriceText;
    [SerializeField] private Button DeleateBtn, UpgradeBtn, SerchBtn;

    public void SetIcon(Sprite sprite)
    {
        Icon.sprite = sprite;
    }
    public void SetName(string name)
    {
        NameText.text = name;
    }
    public void SetDesc(string desc)
    {
        DescText.text = desc;
    }

    
    public void SetDeleateBtn(UnityEngine.Events.UnityAction action)
    {
        DeleateBtn.onClick.RemoveAllListeners();
        DeleateBtn.onClick.AddListener(action);
    }
    public void SetUpgradeBtn(UnityEngine.Events.UnityAction action, int price)
    {
        UpgradeBtn.gameObject.SetActive(true);
        UpgradeBtn.onClick.RemoveAllListeners();
        UpgradeBtn.onClick.AddListener(action);
        UpgPriceText.text = price.ToString();
    }
    public void SetSerchBtn(UnityEngine.Events.UnityAction action)
    {
        SerchBtn.onClick.RemoveAllListeners();
        SerchBtn.onClick.AddListener(action);
    }
}
