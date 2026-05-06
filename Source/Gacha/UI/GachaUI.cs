using UnityEngine;
using UnityEngine.UI;

public class GachaUI : MonoBehaviour
{
    [SerializeField] private Button gachaBtn;

    public void SetGachaButtonListener(UnityEngine.Events.UnityAction action)
    {
        gachaBtn.onClick.AddListener(action);
    }
}