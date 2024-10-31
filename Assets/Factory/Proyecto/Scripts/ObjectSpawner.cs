using UnityEngine;
using System.Collections;

public class ObjectSpawner : MonoBehaviour
{
    public ArbustoFactory arbustoFactory;
    public RocaFactory rocaFactory;
    public ArbolFactory arbolFactory;

    public void SpawnArbusto()
    {
        GameObject arbusto = arbustoFactory.CreateObject();
        StartCoroutine(MoveAndDestroy(arbusto));
    }

    public void SpawnRoca()
    {
        GameObject roca = rocaFactory.CreateObject();
        StartCoroutine(MoveAndDestroy(roca));
    }

    public void SpawnArbol()
    {
        GameObject arbol = arbolFactory.CreateObject();
        StartCoroutine(MoveAndDestroy(arbol));
    }

    private IEnumerator MoveAndDestroy(GameObject obj)
    {
        float moveSpeed = 1f; 
        float duration = 3f;  
        Vector3 initialPosition = obj.transform.position;

        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            obj.transform.position = initialPosition + Vector3.down * (moveSpeed * timeElapsed);
            timeElapsed += Time.deltaTime;
            yield return null; 
        }

        Destroy(obj);
    }
}
