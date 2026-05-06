using Code.Animals;
using Code.CoreSystem;
using Code.Player;
using GondrLib.ObjectPool.RunTime;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using Work.JES.Code.Event;

public class GachaSystem : MonoBehaviour
{
    [SerializeField] private PoolManagerSO poolManager;
    [SerializeField] private PlayerInputSO playerInputSO;
    [SerializeField] private GachaDataSO gachaData;
    [SerializeField] private GachaUI gachaUI;
    [SerializeField] private GachaResults result;

    private Player _player;

    private void Awake()
    {
        _player = FindAnyObjectByType<Player>();
        gachaUI.SetGachaButtonListener(OnGachaButtonClicked);
        playerInputSO.OnESCPressedEvent += OnDestroy;
        Bus<BlockEscEvent>.Raise(new BlockEscEvent(GetHashCode(),true));
        result.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        Bus<BlockEscEvent>.Raise(new BlockEscEvent(GetHashCode(),false));
        Destroy(gameObject);
        playerInputSO.OnESCPressedEvent -= OnDestroy;
    }

    public void OnGachaButtonClicked()
    {
        gachaUI.gameObject.SetActive(false);

        int randomRarity = Random.Range(0, 100);
        GachaRarity rarity;

        if (randomRarity < (int)GachaRarity.Legendary)
            rarity = GachaRarity.Legendary;
        else if (randomRarity < (int)GachaRarity.Legendary + (int)GachaRarity.Epic)
            rarity = GachaRarity.Epic;
        else if (randomRarity < (int)GachaRarity.Legendary + (int)GachaRarity.Epic + (int)GachaRarity.Rare)
            rarity = GachaRarity.Rare;
        else
            rarity = GachaRarity.Common;

        List<GachaItem> list = gachaData.AnimalPrefabs.Where(item => item.Rarity == rarity).ToList();
        
        if (list.Count == 0)
        {
            Debug.LogWarning($"레어도 {rarity}에 해당하는 동물이 없습니다. 전체 리스트에서 랜덤 선택합니다.");
            list = gachaData.AnimalPrefabs;
            
            if (list.Count == 0)
            {
                Debug.LogError("가챠 데이터에 동물이 하나도 없습니다!");
                gachaUI.gameObject.SetActive(true);
                return;
            }
        }

        int randomIndex = Random.Range(0, list.Count);
        GachaItem item = list[randomIndex];

        //Animal animal = Instantiate(item.AnimalPrefab, _player.transform.position, Quaternion.identity);
        Animal animal = (Animal)poolManager.Pop(item.AnimalPrefab.PoolItem);
        if (NavMesh.SamplePosition(_player.transform.position, out NavMeshHit hit, 1f, NavMesh.AllAreas))
            animal.GetCompo<AnimalNavMovement>().WarpToPosition(hit.position);
        
        animal.StartState = "CHASE";
        _player.GetCompo<AnimalList>().AddAnimal(animal);
        animal.IsEnable = true;
        Debug.Log($"획득한 동물: {item.AnimalPrefab.name} (레어도: {item.Rarity})");
        animal.Data.IsFind = true;
        animal.Data.IsCatch = true;
        result.gameObject.SetActive(true);
        result.SetGachaResult(item.AnimalPrefab.Data);
    }
}
