using UnityEngine;

public class WASDMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;

    private void Update()
    {
        Movement(GetInputs());
    }

    private void Movement(Vector3 moveDir)
    {
        transform.position += moveSpeed * Time.deltaTime * moveDir;
    }

    private Vector3 GetInputs()
    {
        float xInput = Input.GetAxisRaw("Horizontal");
        float zInput = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = new Vector3(xInput, 0f, zInput).normalized;
        return moveDirection;
    }
}
