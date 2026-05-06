using UnityEngine;
using LitMotion;
using LitMotion.Extensions;
using System;
using Code.Player;
using Unity.AI.Navigation;
using Code.CoreSystem;
using Work.JES.Code.Event;
using System.Collections.Generic;
using Work.JES.Code.Systems;
using JES.Code.SoundSystem;

public class Building : MonoBehaviour
{
    [SerializeField] private GameObject buildingPreveiw;
    [SerializeField] private BoxCollider previewCollider;
    [SerializeField] private GameObject animationBuilding;
    [SerializeField] private GameObject building;
    [SerializeField] private float buildTime;
    [SerializeField] private LayerMask buildableLayer;
    [SerializeField] private Color buildableColor;
    [SerializeField] private Color unbuildableColor;
    [SerializeField] private CurrencySO currencySO;

    [Header("Preview Control")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotateSpeed = 120f;
    [SerializeField] private float rotateStepDegrees = 15f;
    [SerializeField] private float maxDistanceFromCamera = 20f;
    [SerializeField] private float groundRaycastHeight = 100f;
    [SerializeField] private float spawnDistanceFromCamera = 20f;

    [Header("Building Data")]
    [SerializeField] private BuildingSO buildingSO;
    [SerializeField] private int MaxUpgradeLevel = 0;

    public BuildingSO GetData() { return buildingSO; }

    public bool isUpgradable
    {
        get 
        {
            return currentUpgradeLevel < MaxUpgradeLevel;
        }
    }

    private PlayerInputSO _input;
    private Camera _cam;
    private NavMeshSurface _navMeshSurface;

    public int currentUpgradeLevel = 0;

    private bool isBuildable = false;
    private bool isBuilding = false;

    // 0 ~ 1 flaot progress
    private readonly string buildingFillProperty = "_Fill";
    // preview color
    private readonly string buildingColorProperty = "_Tint";

    private readonly Collider[] _overlapResults = new Collider[32];

    private void Update()
    {
        if (buildingPreveiw.activeSelf == false) return;

        HandlePreviewMovement();

        CheckBuildable();
    }

    public void UpgradeBuilding(int price)
    {
        if (buildingSO == null) return;
        if (currentUpgradeLevel >= MaxUpgradeLevel) return;
        if (currencySO.Money.Value >= price)
            currencySO.Money.Value -= price;
        else {
            Debug.Log("Not enough money to upgrade building.");
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Fail));
            return;
        }
        Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Success));
        currentUpgradeLevel++;
        buildingSO = buildingSO.upgradeBuilding;
        Destroy(building);
        building = Instantiate(buildingSO.buildingPrefab, transform);
    }

    private void HandlePreviewMovement()
    {
        if (isBuilding) return;

        Vector2 move = _input.MovementKey;

        if (move.sqrMagnitude <= float.Epsilon) return;

        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;

        if (_cam != null)
        {
            forward = Vector3.ProjectOnPlane(_cam.transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 1e-4f) forward = Vector3.forward;
            right = Vector3.ProjectOnPlane(_cam.transform.right, Vector3.up).normalized;
            if (right.sqrMagnitude < 1e-4f) right = Vector3.right;
        }

        Vector3 delta = (forward * move.y + right * move.x) * moveSpeed * Time.deltaTime;
        Vector3 targetPos = transform.position + delta;

        if (_cam != null && maxDistanceFromCamera > 0f)
        {
            Vector3 camPos = _cam.transform.position;
            Vector3 flatFromCam = new Vector3(targetPos.x - camPos.x, 0f, targetPos.z - camPos.z);
            float dist = flatFromCam.magnitude;
            if (dist > maxDistanceFromCamera)
            {
                flatFromCam = flatFromCam.normalized * maxDistanceFromCamera;
                targetPos.x = camPos.x + flatFromCam.x;
                targetPos.z = camPos.z + flatFromCam.z;
            }
        }

        targetPos = SnapToGround(targetPos);
        transform.position = targetPos;
    }

    private void SubscribeInput()
    {
        if (_input == null) return;
        _input.OnRotateBuildingEvent += OnRotateBuilding;
    }

    private void UnsubscribeInput()
    {
        if (_input == null) return;
        _input.OnRotateBuildingEvent -= OnRotateBuilding;
    }

    private void OnRotateBuilding(int dir)
    {
        if (buildingPreveiw == null || buildingPreveiw.activeSelf == false) return;
        float step = Mathf.Abs(rotateStepDegrees);
        float add = Mathf.Sign(dir) * step;
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y + add, 0f);
    }

    private Vector3 SnapToGround(Vector3 pos)
    {
        LayerMask mask = groundLayer.value == 0 ? buildableLayer : groundLayer;

        Vector3 origin = pos + Vector3.up * groundRaycastHeight;
        float rayLen = groundRaycastHeight * 2f;
        if (Physics.Raycast(origin, Vector3.down, out var hit, rayLen, mask, QueryTriggerInteraction.Ignore))
        {
            pos.y = hit.point.y;
        }
        return pos;
    }

    private void CheckBuildable()
    {
        bool shouldBeBuildable = IsAreaBuildable();

        if (isBuildable != shouldBeBuildable)
        {
            isBuildable = shouldBeBuildable;
            SetPreviewColor(isBuildable ? buildableColor : unbuildableColor);
        }
    }

    private bool IsAreaBuildable()
    {
        if (previewCollider == null) return false;

        Vector3 worldCenter = previewCollider.transform.TransformPoint(previewCollider.center);
        Vector3 lossy = previewCollider.transform.lossyScale;
        Vector3 halfExtents = new Vector3(
            Mathf.Abs(lossy.x) * previewCollider.size.x * 0.5f,
            Mathf.Abs(lossy.y) * previewCollider.size.y * 0.5f,
            Mathf.Abs(lossy.z) * previewCollider.size.z * 0.5f
        );
        Quaternion orientation = previewCollider.transform.rotation;

        int count = Physics.OverlapBoxNonAlloc(
            worldCenter,
            halfExtents,
            _overlapResults,
            orientation,
            ~buildableLayer,
            QueryTriggerInteraction.Collide
        );

        for (int i = 0; i < count; i++)
        {
            var col = _overlapResults[i];
            if (col == null) continue;
            // 자기 자신의 자식 콜라이더는 무시
            if (col.transform.IsChildOf(transform)) continue;

            return false;
        }

        return true;
    }

    private void SetPreviewColor(Color color)
    {
        if (buildingPreveiw == null) return;

        var renderers = buildingPreveiw.GetComponentsInChildren<Renderer>(true);
        foreach (var renderer in renderers)
        {
            if (renderer == null) continue;

            var mat = renderer.material;
            if (mat != null && mat.HasProperty(buildingColorProperty))
            {
                mat.SetColor(buildingColorProperty, color);
            }
        }
    }

    private void Awake()
    {
        buildingPreveiw.SetActive(false);
        animationBuilding.SetActive(false);
        building.SetActive(false);

        if (groundLayer.value == 0) groundLayer = buildableLayer;
    }

    public void StartPreviewMode(Camera cam, PlayerInputSO input, NavMeshSurface navMesh)
    {
        UnsubscribeInput();
        _cam = cam;
        _input = input;
        _navMeshSurface = navMesh;
        SubscribeInput();

        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        buildingPreveiw.SetActive(true);
        animationBuilding.SetActive(false);
        building.SetActive(false);

        if (_cam != null)
        {
            Vector3 pos = _cam.transform.position + _cam.transform.forward * Mathf.Max(0f, spawnDistanceFromCamera);
            transform.position = SnapToGround(pos);
            Vector3 euler = transform.eulerAngles;
            euler.y = _cam.transform.eulerAngles.y;
            transform.eulerAngles = new Vector3(0f, euler.y, 0f);
        }

        isBuildable = false;
        SetPreviewColor(unbuildableColor);
    }

    public void SetBuildingSO(BuildingSO so)
    {
        buildingSO = so;
    }

    public bool TryStartBuild()
    {
        if (isBuildable == false) return false;

        isBuilding = true;

        buildingPreveiw.SetActive(true);
        animationBuilding.SetActive(true);
        building.SetActive(false);

        var renderers = animationBuilding.GetComponentsInChildren<Renderer>(true);

        bool completed = false;
        Action onCompleteOnce = () =>
        {
            if (completed) return;
            completed = true;
            CompleateBuild();
        };

        foreach (var renderer in renderers)
        {
            if (renderer == null) continue;

            var mat = renderer.material;
            float minY = renderer.bounds.min.y;
            float maxY = renderer.bounds.max.y;
            mat.SetFloat("_MinY", minY);
            mat.SetFloat("_MaxY", maxY);
            if (mat != null && mat.HasProperty(buildingFillProperty))
            {
                LMotion.Create(0f, 1f, buildTime)
                    .WithEase(Ease.Linear)
                    .WithOnComplete(onCompleteOnce)
                    .BindToMaterialFloat(mat, buildingFillProperty);
            }
        }

        return true;
    }

    public void CancelBuild()
    {
        buildingPreveiw.SetActive(false);
        animationBuilding.SetActive(false);
        building.SetActive(false);

        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),false));

        UnsubscribeInput();
        _input = null;
        
        Destroy(gameObject);
    }

    private void CompleateBuild()
    {
        buildingPreveiw.SetActive(false);
        animationBuilding.SetActive(false);
        building.SetActive(true);


        if (_navMeshSurface != null)
        {
            _navMeshSurface.BuildNavMesh();
        }

        // 건물 완성 이벤트 발생
        if (buildingSO != null)
        {
            Bus<BuildingBuildedEvent>.Raise(new BuildingBuildedEvent(buildingSO, this));
            Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),false));
        }

        UnsubscribeInput();
        isBuilding = false;
        _input = null;
    }

    private void OnDestroy()
    {
        UnsubscribeInput();
        _input = null;
    }
}
