using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float turnSpeed;

    InputAction moveAction;

    Rigidbody2D rb2d;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveVector = moveAction.ReadValue<Vector2>();

        rb2d.AddTorque(-moveVector.x * turnSpeed * Time.deltaTime);

    }
}
