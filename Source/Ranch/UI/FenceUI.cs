using TMPro;
using UnityEngine;
using Work.JES.Code.Notes;

public class FenceUI : MonoBehaviour
{
    [SerializeField] private Transform myAnimalIconParent;
    [SerializeField] private Transform fenceAnimalIconParent;
    [SerializeField] private AnimalIcon myAnimalIconPrefab;
    [SerializeField] private AnimalIcon fenceAnimalIconPrefab;
    [SerializeField] private TMP_Text animalCount;

    //private bool _isAddAnimal;
    
    public void SetAnimalCount(int currentCount, int maxCount)
    {
        animalCount.text = $"{currentCount} / {maxCount}";
    }

    public void ClearMyAnimalIcons()
    {
        foreach (Transform child in myAnimalIconParent)
        {
            Destroy(child.gameObject);
        }
    }
    public void ClearFenceAnimalIcons()
    {
        foreach (Transform child in fenceAnimalIconParent)
        {
            Destroy(child.gameObject);
        }
    }

    public void AddMyAnimalIcon(AnipangDataSO animalData, UnityEngine.Events.UnityAction onClicked)
    {
        var icon = Instantiate(myAnimalIconPrefab, myAnimalIconParent);
        icon.SetAnimalData(animalData);
        icon.SetOnClicked(onClicked);
    }

    public void AddFenceAnimalIcon(AnipangDataSO animalData, UnityEngine.Events.UnityAction onClicked)
    {
        var icon = Instantiate(fenceAnimalIconPrefab, fenceAnimalIconParent);
        icon.SetAnimalData(animalData);
        icon.SetOnClicked(onClicked);
    }
}
