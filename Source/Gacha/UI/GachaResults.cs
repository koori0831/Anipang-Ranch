using Code.CoreSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Work.JES.Code.Event;
using Work.JES.Code.Notes;
using Work.JES.Code.TutorialSystem;

public class GachaResults : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameTMP;
    [SerializeField] private Button comfrim;

    public void SetGachaResult(AnipangDataSO animalData)
    {
        iconImage.sprite = animalData.Icon;
        nameTMP.text = animalData.Name;
        comfrim.onClick.AddListener(() => { Destroy(transform.root.gameObject);
            //Bus<TutorialActionEvent>.Raise(new TutorialActionEvent(TutorialType.BuyGatcha)); });
            Bus<BuyGacahEvent>.Raise(new BuyGacahEvent()); });
    }
}

public struct BuyGacahEvent : IEvent {}
