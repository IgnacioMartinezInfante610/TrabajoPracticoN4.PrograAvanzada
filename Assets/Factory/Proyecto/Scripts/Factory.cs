using UnityEngine;

public abstract class Factory : MonoBehaviour
{
    public abstract GameObject CreateObject(Vector3 position);
}
