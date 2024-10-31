using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovableObject : MonoBehaviour
{
    public float moveSpeed = 1f; // Velocidad de movimiento hacia abajo
    public float duration = 3f;   // Duración del movimiento antes de destruir el objeto

    private void Start()
    {
        StartCoroutine(MoveAndDestroy());
    }

    private IEnumerator MoveAndDestroy()
    {
        float timeElapsed = 0f;
        Vector3 initialPosition = transform.position;

        // Mover hacia abajo durante la duración especificada
        while (timeElapsed < duration)
        {
            transform.position = initialPosition + Vector3.down * (moveSpeed * timeElapsed);
            timeElapsed += Time.deltaTime;
            yield return null; // Esperar el siguiente frame
        }

        // Destruir el objeto
        Destroy(gameObject);
    }
}