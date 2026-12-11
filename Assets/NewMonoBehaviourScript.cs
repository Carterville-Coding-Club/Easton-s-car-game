using UnityEngine;

public class TopDownCarController : MonoBehaviour 
{ 
    public float moveSpeed = 5f; 
    public float turnSpeed = 200f; 
    
    [Range(0, 1)]
    public float driftFactor = 0.95f; // Higher value = more sliding/drifting (0 = no drift, 1 = ice)

    private Rigidbody2D rb; 
    private float moveInput;
    private float turnInput;

    void Start() 
    { 
        rb = GetComponent<Rigidbody2D>(); 
    } 

    void Update()
    { 
        // Get inputs in Update for responsiveness
        moveInput = Input.GetAxis("Vertical"); 
        turnInput = Input.GetAxis("Horizontal"); 

        // Rotate the car
        transform.Rotate(0, 0, -turnInput * turnSpeed * Time.deltaTime); 
    }

    void FixedUpdate()
    {
        // Apply forward force based on where the car is facing
        rb.AddForce(transform.up * moveInput * moveSpeed);

        // Kill sideways velocity to control the drift
        KillSidewaysVelocity();
    }

    void KillSidewaysVelocity()
    {
        // Find forward and right velocities
        Vector2 forwardVelocity = transform.up * Vector2.Dot(rb.linearVelocity, transform.up);
        Vector2 rightVelocity = transform.right * Vector2.Dot(rb.linearVelocity, transform.right);

        // Reduce the sideways velocity by the drift factor to create a slide effect
        rb.linearVelocity = forwardVelocity + (rightVelocity * driftFactor);
    }
}
