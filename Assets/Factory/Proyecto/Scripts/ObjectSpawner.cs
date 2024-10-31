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
        float moveSpeed = 1f; // Velocidad de movimiento hacia abajo
        float duration = 3f;  // Duración del movimiento
        Vector3 initialPosition = obj.transform.position;

        float timeElapsed = 0f;

        // Mover hacia abajo durante la duración especificada
        while (timeElapsed < duration)
        {
            obj.transform.position = initialPosition + Vector3.down * (moveSpeed * timeElapsed);
            timeElapsed += Time.deltaTime;
            yield return null; // Esperar el siguiente frame
        }

        // Destruir el objeto
        Destroy(obj);
    }
}
