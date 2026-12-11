using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    InputAction moveAction;
    
    Vector2 movement;
    bool jump;
    public Rigidbody rb;
    public Vector3 velocity;
    public Vector3 accelartion;
    public Vector3 position;
    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");
        
    }

    // Update is called once per frame
    void Update()
    {
        velocity = rb.linearVelocity;
        movement = moveAction.ReadValue<Vector2>();
        
    }
    void FixedUpdate()
    {
        Vector3 verComp = new Vector3(movement.x, 0, 0);
        Vector3 horComp = new Vector3(0, 0, movement.y);
        Vector3 moveComp = ((verComp + horComp).normalized) * speed * Time.deltaTime;
        rb.MovePosition(moveComp + transform.position);
        
        Debug.DrawRay(transform.position, rb.linearVelocity * speed, Color.gold);
    }
}
