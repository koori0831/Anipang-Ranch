using Code.Animals;
using Code.Core.Interacts;
using Code.CoreSystem;
using Code.Player;
using JES.Code.SoundSystem;
using UnityEngine;
using Work.JES.Code.Event;
using Work.JES.Code.TutorialSystem;
using Work.koori.Scripts.BuildingSystem;

public class Fence : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerInputSO playerInputSO;

    [Header("Fence Volume")]
    [SerializeField] private BoxCollider _boxCollider;

    [SerializeField] private FenceUI _fenceUI;

    [Header("Fence Animals")]
    [SerializeField] private AnimalList fenceAnimals;
    [SerializeField] private Transform _fenceAnchor;
    [SerializeField] private int maxAnimalCount = 3;

    [Header("Debug")]
    [SerializeField] private bool showBoundsDebug = true;
    [SerializeField] private Color boundsDebugColor = Color.yellow;

    private AnimalList _playerList;
    private bool _isAddAnimal;

    private void Awake()
    {
        GetPlayerAnimalList();
        Bus<TutorialActionEvent>.Raise(new TutorialActionEvent(TutorialType.PlaceFence));
        CloseFenceUI();
        playerInputSO.OnESCPressedEvent += HandleESCEvent;
        _fenceUI.SetAnimalCount(0, maxAnimalCount);
    }

    private void OnDestroy()
    {
        playerInputSO.OnESCPressedEvent -= HandleESCEvent;
        RemoveAllAnimals();
    }

    private void HandleESCEvent()
    {
        if (_fenceUI != null && _fenceUI.gameObject.activeSelf)
        {
            CloseFenceUI();
        }
    }

    private void GetPlayerAnimalList()
    {
        if (_playerList == null)
        {
            Player _player = FindAnyObjectByType<Player>();
            if (_player == null)
                Debug.LogWarning("[Fence] Player를 찾을 수 없습니다.");
            else
                _playerList = _player.GetComponentInChildren<AnimalList>();
        }
    }

    private void OpenFenceUI()
    {
        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),true));
        _fenceUI.gameObject.SetActive(true);
        _fenceUI.SetAnimalCount(fenceAnimals.Animals.Count, maxAnimalCount);
        RefreshUI();
        _isAddAnimal = false;
    }

    public void CloseFenceUI()
    {
        Bus<OnOffUIEvent>.Raise(new OnOffUIEvent(GetHashCode(),false));
        _fenceUI.gameObject.SetActive(false);
        if (_isAddAnimal)
            Bus<TutorialActionEvent>.Raise(new TutorialActionEvent(TutorialType.PlaceAnipang));
    }

    private void RefreshUI()
    {
        if (_fenceUI == null) return;

        _fenceUI.ClearMyAnimalIcons();
        _fenceUI.ClearFenceAnimalIcons();

        if (_playerList != null && _playerList.Animals != null)
        {
            foreach (var animal in _playerList.Animals)
            {
                _fenceUI.AddMyAnimalIcon(animal.Data, () =>
                {
                    MoveAnimalToFenceFromPlayer(animal, _playerList);
                });
            }
        }

        if (fenceAnimals != null && fenceAnimals.Animals != null)
        {
            foreach (var animal in fenceAnimals.Animals)
            {
                _fenceUI.AddFenceAnimalIcon(animal.Data, () =>
                {
                    MoveAnimalFromFenceToPlayer(animal);
                });
            }
        }
    }

    // 플레이어 -> 펜스
    private void MoveAnimalToFenceFromPlayer(Animal animal, AnimalList playerList)
    {
        if (animal == null || playerList == null || fenceAnimals == null || _boxCollider == null) return;
        if (playerList.Animals == null || fenceAnimals.Animals == null) return;

        int index = playerList.Animals.IndexOf(animal);
        if (index < 0) return;

        if (fenceAnimals.Animals.Count >= maxAnimalCount)
        {
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Fail));
            Debug.Log("[Fence] 더 이상 동물을 수용할 수 없습니다.");
            RefreshUI();
            return;
        }
        else
            Bus<PlayUISoundEvent>.Raise(new PlayUISoundEvent(UISoundType.Success));

        Animal removed = playerList.RemoveAnimal(index);

        // BoxCollider의 정보를 사용하여 OrientedBounds 생성
        OrientedBounds orientedBounds = new OrientedBounds
        {
            Center = _boxCollider.transform.TransformPoint(_boxCollider.center),
            Extents = Vector3.Scale(_boxCollider.size * 0.5f, _boxCollider.transform.lossyScale),
            Rotation = _boxCollider.transform.rotation
        };

        // 디버그 로그 출력
        Debug.Log($"[Fence] Animal '{animal.Data?.name}' 에게 전달되는 OrientedBounds:");
        Debug.Log($"  - Center: {orientedBounds.Center}");
        Debug.Log($"  - Extents: {orientedBounds.Extents}");
        Debug.Log($"  - Rotation: {orientedBounds.Rotation.eulerAngles}");

        removed.PushFence(orientedBounds);

        fenceAnimals.Animals.Add(removed);
        _fenceUI.SetAnimalCount(fenceAnimals.Animals.Count, maxAnimalCount);

        RefreshUI();
        _isAddAnimal = true;
    }

    // 펜스 -> 플레이어
    private void MoveAnimalFromFenceToPlayer(Animal animal)
    {
        if (animal == null || fenceAnimals == null) return;
        if (fenceAnimals.Animals == null) return;

        int idx = fenceAnimals.Animals.IndexOf(animal);
        if (idx < 0) return;

        fenceAnimals.Animals.RemoveAt(idx);

        animal.PopFence(_playerList.transform);

        _playerList.AddAnimal(animal);
        _fenceUI.SetAnimalCount(fenceAnimals.Animals.Count, maxAnimalCount);

        RefreshUI();
    }

    public void RemoveAllAnimals()
    {
        if (fenceAnimals != null && fenceAnimals.Animals != null)
        {
            foreach (var animal in fenceAnimals.Animals)
            {
                animal.PopFence(_playerList.transform);
                _playerList.AddAnimal(animal);
            }
            fenceAnimals.Animals.Clear();
        }

        if (_fenceUI != null && _fenceUI.gameObject.activeSelf)
        {
            _fenceUI.SetAnimalCount(0, maxAnimalCount);
            RefreshUI();
        }
    }

    private void OnDrawGizmos()
    {
        if (_boxCollider != null && showBoundsDebug)
        {
            Gizmos.color = boundsDebugColor;
            
            Matrix4x4 rotationMatrix = Matrix4x4.TRS(
                _boxCollider.transform.TransformPoint(_boxCollider.center),
                _boxCollider.transform.rotation,
                _boxCollider.transform.lossyScale
            );
            
            Gizmos.matrix = rotationMatrix;
            Gizmos.DrawWireCube(Vector3.zero, _boxCollider.size);
            
            Gizmos.matrix = Matrix4x4.identity;

            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(_boxCollider.transform.TransformPoint(_boxCollider.center), 0.3f);
        }
    }

    public void Interact()
    {
        if (_fenceUI == null)
        {
            Debug.LogWarning("[Fence] FenceUI가 할당되지 않았습니다.");
            return;
        }

        if (_fenceUI.gameObject.activeSelf)
            CloseFenceUI();
        else
            OpenFenceUI();
    }
}

// 회전이 반영된 Bounds를 표현하는 구조체
public struct OrientedBounds
{
    public Vector3 Center;
    public Vector3 Extents; // half size
    public Quaternion Rotation;

    public bool Contains(Vector3 point)
    {
        // 월드 좌표를 로컬 좌표로 변환
        Vector3 localPoint = Quaternion.Inverse(Rotation) * (point - Center);
        
        // 로컬 좌표에서 AABB 체크
        return Mathf.Abs(localPoint.x) <= Extents.x &&
               Mathf.Abs(localPoint.y) <= Extents.y &&
               Mathf.Abs(localPoint.z) <= Extents.z;
    }

    public Vector3 ClosestPoint(Vector3 point)
    {
        // 월드 좌표를 로컬 좌표로 변환
        Vector3 localPoint = Quaternion.Inverse(Rotation) * (point - Center);
        
        // 로컬 좌표에서 가장 가까운 점 계산
        localPoint.x = Mathf.Clamp(localPoint.x, -Extents.x, Extents.x);
        localPoint.y = Mathf.Clamp(localPoint.y, -Extents.y, Extents.y);
        localPoint.z = Mathf.Clamp(localPoint.z, -Extents.z, Extents.z);
        
        // 로컬 좌표를 다시 월드 좌표로 변환
        return Rotation * localPoint + Center;
    }

    public Vector3 GetRandomPoint()
    {
        // 로컬 좌표에서 랜덤 포인트 생성
        Vector3 localPoint = new Vector3(
            Random.Range(-Extents.x, Extents.x),
            Random.Range(-Extents.y, Extents.y),
            Random.Range(-Extents.z, Extents.z)
        );
        
        // 로컬 좌표를 월드 좌표로 변환
        return Rotation * localPoint + Center;
    }
}
