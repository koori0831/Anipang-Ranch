using Code.CoreSystem;
using UnityEngine;

public struct BuildingBuildedEvent : IEvent
{
    public BuildingSO BuildingSO { get; }
    public Building BuiltBuilding { get; }
    public BuildingBuildedEvent(BuildingSO buildingSO, Building building)
    {
        BuildingSO = buildingSO;
        BuiltBuilding = building;
    }
}

public class EnvPointUpEvent : IEvent
{
    public int CurrentPoint;
    public EnvPointUpEvent(int currentPoint)
    {
        CurrentPoint = currentPoint;
    } 
}

public class EnvPointManager : MonoBehaviour
{
    [SerializeField] private EnvPointUI envPointUI;
    private const string EnvPointKey = "EnvPoint";
    private const string EnvLevelKey = "EnvLevel";

    private int currentEnvLevel;

    // 필요 점수는 100에서 시작해서 공식에 따라 증가
    private int currentEnvPoint;
    private int requirePoint;

    private void Awake()
    {
        LoadEnvData();
        SetNextRequirePoint();
        
        if (envPointUI != null)
        {
            envPointUI.Initialize(currentEnvLevel, currentEnvPoint, requirePoint);
        }
    }

    private void OnEnable()
    {
        Bus<BuildingBuildedEvent>.OnEvent += (evt) => AddEnvPointFromBuilding(evt.BuildingSO);
    }

    private void OnDisable()
    {
        SaveEnvData();
    }

    private void LoadEnvData()
    {
        currentEnvLevel = 1;//PlayerPrefs.GetInt(EnvLevelKey, 1);
        currentEnvPoint = 0; //PlayerPrefs.GetInt(EnvPointKey, 0);
    }

    private void SaveEnvData()
    {
        // PlayerPrefs.SetInt(EnvLevelKey, currentEnvLevel);
        // PlayerPrefs.SetInt(EnvPointKey, currentEnvPoint);
        // PlayerPrefs.Save();
    }

    private void SetNextRequirePoint()
    {
        requirePoint = 100 + (currentEnvLevel - 1) * 50;
        
        if (envPointUI != null)
        {
            envPointUI.SetNextLevel(requirePoint);
        }
    }

    public void AddEnvPoint(int point)
    {
        if (point <= 0) return;

        currentEnvPoint += point;

        // 레벨업 체크
        while (currentEnvPoint >= requirePoint)
        {
            LevelUp();
        }

        if (envPointUI != null)
        {
            envPointUI.SetEnvPoint(currentEnvPoint, requirePoint);
        }

        SaveEnvData();
    }

    public void AddEnvPointFromBuilding(BuildingSO buildingSO)
    {
        Debug.Log($"건물 건설로 인한 환경 점수 추가: {buildingSO.buildingName}");
        if (buildingSO == null) return;
        AddEnvPoint(buildingSO.point);
    }

    private void LevelUp()
    {
        currentEnvPoint -= requirePoint;
        currentEnvLevel++;
        Bus<EnvPointUpEvent>.Raise(new EnvPointUpEvent(currentEnvPoint));

        SetNextRequirePoint();

        if (envPointUI != null)
        {
            envPointUI.SetLevel(currentEnvLevel);
        }

        Debug.Log($"환경 레벨 상승! 현재 레벨: {currentEnvLevel}");
    }

    public int GetCurrentLevel() => currentEnvLevel;
    public int GetCurrentPoint() => currentEnvPoint;
    public int GetRequirePoint() => requirePoint;
}
