using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCarController : MonoBehaviour
{
[Header("Movement Settings")]  
[SerializeField]
private float moveSpeed = 5f;
[SerializeField]
private float reverseSpeed = 3f;
[SerializeField]
private float turnSpeed = 180f;

[Header("City Boundaries")]
[SerializeField]
private float minX = -10f;
[SerializeField]
private float maxX = 20f;
[SerializeField]
private float minY = -10f;
[SerializeField]
private float maxY = 20f;

void Update()
{
    // Get keyboard input
    float moveInput = 0f;
    float turnInput = 0f;

    if (Input.GetKey(KeyCode.W) ||
        Input.GetKey(KeyCode.UpArrow))
        moveInput = 1f;

    if (Input.GetKey(KeyCode.S) ||
        Input.GetKey(KeyCode.DownArrow))
        moveInput = -1f;

    if (Input.GetKey(KeyCode.A) ||
        Input.GetKey(KeyCode.LeftArrow))
        turnInput = 1f;

    if (Input.GetKey(KeyCode.D) ||
        Input.GetKey(KeyCode.RightArrow))
        turnInput = -1f;

    // Forward and backward movement
    float speed = moveInput >= 0
        ? moveSpeed
        : reverseSpeed;

    transform.Translate(
        Vector3.up * moveInput * speed * Time.deltaTime
    );

    // Left and right rotation
    if (moveInput != 0)
    {
        float direction = moveInput > 0 ? 1f : -1f;

        transform.Rotate(
            0f,
            0f,
            turnInput * turnSpeed * direction * Time.deltaTime
        );
    }

    // Keep car inside city
    Vector3 position = transform.position;

    position.x = Mathf.Clamp(position.x, minX, maxX);
    position.y = Mathf.Clamp(position.y, minY, maxY);

    transform.position = position;
}
}