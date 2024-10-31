using UnityEngine;

public class ArbolFactory : Factory
{
    public GameObject arbolPrefab;

    public override GameObject CreateObject(Vector3 position)
    {
        return Instantiate(arbolPrefab, position, Quaternion.identity);
    }
}
