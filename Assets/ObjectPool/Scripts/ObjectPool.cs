using System.Collections.Generic;
using UnityEngine;

// Enum para identificar los diferentes tipos de objetos en el pool
public enum ObjectPoolType
{
    BulletSingle,
    BulletDouble,
    BulletCatapult
}

// Clase para gestionar la información de cada pool
[System.Serializable]
public class ObjectPool
{
    public ObjectPoolType poolType;   // Tipo de objeto
    public GameObject prefab;         // Prefab que se va a instanciar
    public int poolSize = 10;         // Cantidad inicial de objetos en el pool
    public Transform poolContainer;   // Contenedor en la jerarquía para organizar

    // Lista privada para almacenar los objetos en el pool
    private List<GameObject> objectsInPool = new List<GameObject>();

    // Método para inicializar el pool
    public void InitializePool(Vector3 initialPosition)
    {
        for (int i = 0; i < poolSize; i++)
        {
            // Instancia los objetos desactivados y los añade al pool
            GameObject instance = GameObject.Instantiate(prefab, initialPosition, Quaternion.identity, poolContainer);
            instance.SetActive(false);
            objectsInPool.Add(instance);
        }
    }

    // Método para obtener un objeto disponible en el pool
    public GameObject GetAvailableObject()
    {
        foreach (GameObject obj in objectsInPool)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }

        // Si no hay objetos disponibles, instanciamos uno nuevo
        GameObject newObject = GameObject.Instantiate(prefab, poolContainer);
        newObject.SetActive(false);
        objectsInPool.Add(newObject);
        return newObject;
    }

    // Método para devolver un objeto al pool
    public void ReturnObjectToPool(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.position = Vector3.zero; // Reposiciona el objeto en su posición inicial
    }
}

public class ObjectPoolManager : MonoBehaviour
{
    [SerializeField] private List<ObjectPool> objectPools; // Lista de pools definidos en el inspector
    [SerializeField] private Vector3 defaultPosition = Vector3.zero; // Posición inicial por defecto

    public static ObjectPoolManager Instance { get; private set; }

    private void Awake()
    {
        // Implementación del Singleton para asegurar que solo haya una instancia
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // Inicializa cada pool
        foreach (ObjectPool pool in objectPools)
        {
            pool.InitializePool(defaultPosition);
        }
    }

    // Método para obtener un objeto de un pool específico
    public GameObject GetObjectFromPool(ObjectPoolType type)
    {
        ObjectPool selectedPool = FindPool(type);

        if (selectedPool != null)
        {
            GameObject pooledObject = selectedPool.GetAvailableObject();
            pooledObject.SetActive(true);
            return pooledObject;
        }

        return null; // Si no se encuentra el pool, devuelve null
    }

    // Método para devolver un objeto al pool correspondiente
    public void ReturnObject(GameObject obj, ObjectPoolType type)
    {
        ObjectPool selectedPool = FindPool(type);

        if (selectedPool != null)
        {
            selectedPool.ReturnObjectToPool(obj);
        }
        else
        {
            Destroy(obj); // Si no hay pool, destruimos el objeto
        }
    }

    // Método privado para buscar el pool según el tipo de objeto
    private ObjectPool FindPool(ObjectPoolType type)
    {
        return objectPools.Find(pool => pool.poolType == type);
    }
}