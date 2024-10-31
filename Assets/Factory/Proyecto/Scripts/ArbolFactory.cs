using UnityEngine;

public class ArbolFactory : Factory
{
    public GameObject arbolPrefab;

    public override GameObject CreateObject()
    {
        return Instantiate(arbolPrefab);
    }
}
