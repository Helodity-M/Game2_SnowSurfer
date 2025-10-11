using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float turnSpeed;

    [SerializeField] float moveSpeed;
    [SerializeField] float boostSpeed;

    InputAction moveAction;

    Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb2d = GetComponent<Rigidbody2D>();
        surfaceEffector = FindFirstObjectByType<SurfaceEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveVector = moveAction.ReadValue<Vector2>();

        rb2d.AddTorque(-moveVector.x * turnSpeed * Time.deltaTime);

        surfaceEffector.speed = moveVector.y > 0 ? boostSpeed : moveSpeed;
    }
}
