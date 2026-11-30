using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction move;   // 1D Axis: A/D y flechas

    [Header("Movement Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()  { move.Enable(); }

    void OnDisable()
    {
        move.Disable();
        if (rb != null) rb.linearVelocity = Vector3.zero;
    }

    void FixedUpdate()
    {
        float input = move.ReadValue<float>();
        rb.linearVelocity = new Vector3(input * speed, 0f, 0f);

        Vector3 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        rb.position = pos;
    }
}