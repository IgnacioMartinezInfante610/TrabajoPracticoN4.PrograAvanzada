using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject factoryObject; // Referencia al objeto vacío "Factory"
    private Factory arbustoFactory;
    private Factory rocaFactory;
    private Factory arbolFactory;

    void Start()
    {
        arbustoFactory = factoryObject.GetComponent<ArbustoFactory>();
        rocaFactory = factoryObject.GetComponent<RocaFactory>();
        arbolFactory = factoryObject.GetComponent<ArbolFactory>();
    }

    public void SpawnArbusto()
    {
        arbustoFactory.CreateObject(factoryObject.transform.position);
    }

    public void SpawnRoca()
    {
        rocaFactory.CreateObject(factoryObject.transform.position);
    }

    public void SpawnArbol()
    {
        arbolFactory.CreateObject(factoryObject.transform.position);
    }
}