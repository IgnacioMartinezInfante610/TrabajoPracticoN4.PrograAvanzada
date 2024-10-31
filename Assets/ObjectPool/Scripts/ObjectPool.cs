using System;
using System.Collections.Generic;
using UnityEngine;

public enum PoolObjectType
{
    SingleBullet,
    DualBullet,
    CatapultBullet
}

[Serializable]
public class PoolInfo
{
    public PoolObjectType type;
    public int amount = 0;
    public GameObject prefab;
    public GameObject container;

    [HideInInspector] public List<GameObject> pool = new();
}

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private List<PoolInfo> listOfPools;
    [SerializeField] private Vector3 defaultObjectPosition;

    public static ObjectPool Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        foreach (var poolInfo in listOfPools)
        {
            FillPool(poolInfo);
        }
    }

    private void FillPool(PoolInfo info)
    {
        for (int i = 0; i < info.amount; i++)
        {
            GameObject objInstance = Instantiate(info.prefab, info.container.transform);
            objInstance.SetActive(false);
            objInstance.transform.position = defaultObjectPosition;
            info.pool.Add(objInstance);
        }
    }

    public GameObject GetPooledObject(PoolObjectType type)
    {
        PoolInfo selected = GetPoolByType(type);
        List<GameObject> pool = selected.pool;

        if (pool.Count > 0)
        {
            GameObject objInstance = pool[^1];
            pool.Remove(objInstance);
            return objInstance;
        }

        GameObject newObj = Instantiate(selected.prefab, selected.container.transform);
        return newObj;
    }

    public void CoolObject(GameObject obj, PoolObjectType type)
    {
        obj.SetActive(false);
        obj.transform.position = defaultObjectPosition;

        PoolInfo selected = GetPoolByType(type);
        if (!selected.pool.Contains(obj))
            selected.pool.Add(obj);
    }

    private PoolInfo GetPoolByType(PoolObjectType type)
    {
        return listOfPools.Find(poolInfo => poolInfo.type == type);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}