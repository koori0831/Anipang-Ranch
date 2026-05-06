using TMPro;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.UI;
using System.Text;

public class EnvPointUI : MonoBehaviour
{
    // level text : Lv.XX, env point text : XXX/XXX
    [SerializeField] private TextMeshProUGUI levelText, envPointText;
    [SerializeField] private Slider envPointSlider;

    private StringBuilder stringBuilder = new StringBuilder();

    public void Initialize(int level, int currentPoint, int requiredPoint)
    {
        levelText.text = $"Lv.{level}";
        envPointText.text = $"{currentPoint}/{requiredPoint}";
        envPointSlider.maxValue = requiredPoint;
        envPointSlider.value = currentPoint;
    }

    public void SetEnvPoint(int currentPoint, int requiredPoint)
    {
        int startPoint = (int)envPointSlider.value;

        LMotion.Create(startPoint, currentPoint, 0.5f)
            .WithEase(Ease.OutQuad)
            .WithOnComplete(() =>
            {
                stringBuilder.Clear();
                stringBuilder.Append(currentPoint);
                stringBuilder.Append('/');
                stringBuilder.Append(requiredPoint);
                envPointText.text = stringBuilder.ToString();
            })
            .Bind(value =>
            {
                envPointSlider.value = value;

                stringBuilder.Clear();
                stringBuilder.Append((int)value);
                stringBuilder.Append('/');
                stringBuilder.Append(requiredPoint);
                envPointText.text = stringBuilder.ToString();
            });
    }

    public void SetLevel(int level)
    {
        levelText.text = $"Lv.{level}";
    }

    public void SetNextLevel(int requiredPoint)
    {
        LMotion.Create(envPointSlider.maxValue, 0, 0.5f)
            .WithEase(Ease.OutQuad)
            .WithOnComplete(() =>
            {
                envPointSlider.maxValue = requiredPoint;
                envPointSlider.value = 0;
            })
            .Bind(value => envPointSlider.value = value);
    }
}