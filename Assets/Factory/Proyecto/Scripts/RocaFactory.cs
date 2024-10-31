using UnityEngine;

public class RocaFactory : Factory
{
    public GameObject rocaPrefab;

    public override GameObject CreateObject()
    {
        return Instantiate(rocaPrefab);
    }
}
