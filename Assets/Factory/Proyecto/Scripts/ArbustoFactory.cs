using UnityEngine;

public class ArbustoFactory : Factory
{
    public GameObject arbustoPrefab;

    public override GameObject CreateObject(Vector3 position)
    {
        return Instantiate(arbustoPrefab, position, Quaternion.identity);
    }
}

