using UnityEngine;

public class RocaFactory : Factory
{
    public GameObject rocaPrefab;

    public override GameObject CreateObject(Vector3 position)
    {
        return Instantiate(rocaPrefab, position, Quaternion.identity);
    }
}