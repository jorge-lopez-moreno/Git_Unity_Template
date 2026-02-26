using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 6f;

    void Update()
    {
        // Simple WASD / Arrow movement (XZ plane)
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0f, v);
        transform.position += dir * speed * Time.deltaTime;
    }
}
