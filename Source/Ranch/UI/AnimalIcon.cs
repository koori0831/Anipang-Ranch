using System;
using UnityEngine;
using UnityEngine.UI;
using Work.JES.Code.Notes;

public class AnimalIcon : MonoBehaviour
{
    [SerializeField] private Button Button;
    [SerializeField] private Image AnimalImage;

    public void SetOnClicked(UnityEngine.Events.UnityAction action)
    {
        Button.onClick.RemoveAllListeners();
        Button.onClick.AddListener(action);
        Button.onClick.AddListener(() => Destroy(gameObject));
    }

    public void SetAnimalData(AnipangDataSO animalData)
    {
        AnimalImage.sprite = animalData.Icon;
    }
}
