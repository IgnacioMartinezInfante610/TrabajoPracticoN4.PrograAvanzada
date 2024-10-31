using UnityEngine;

public class ArbustoFactory : Factory
{
    public GameObject arbustoPrefab;

    public override GameObject CreateObject()
    {
        return Instantiate(arbustoPrefab);
    }
}
