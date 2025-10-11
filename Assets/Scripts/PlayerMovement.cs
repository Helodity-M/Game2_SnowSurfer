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
    [HideInInspector] public bool canControlPlayer = true;

    //Flips
    float previousRotation;
    float totalRotation;
    int totalFlips;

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
        if(canControlPlayer)
            rb2d.AddTorque(-moveVector.x * turnSpeed * Time.deltaTime);

        CalculateFlips();
        surfaceEffector.speed = getSurfaceSpeed(moveVector.y);
    }
    void CalculateFlips()
    {
        float curRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, curRotation);

        if(Mathf.Abs(totalRotation) > 360)
        {
            totalRotation -= 360 * Mathf.Sign(totalRotation);
            totalFlips++;
            ScoreManager.instance.AddScore(100);
            Debug.Log(totalFlips);
        }
        previousRotation = curRotation;
    }
    float getSurfaceSpeed(float moveY)
    {
        if(!canControlPlayer)
            return 0;
        return moveY > 0 ? boostSpeed : moveSpeed;
    }
}
