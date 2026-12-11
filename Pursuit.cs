using UnityEngine;
using static UnityEditor.PlayerSettings;

public class Pursuit : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform target;
    public float maxSpeed = 5, maxForce = 4;
    public Vector3 acceleration;
    public Vector3 velocity, position;
    public Vector3 targetVelocity;
    public Vector3 pastTargetVelocity;
    public Vector3 currentPosition;
    public Vector3 futurePosition;
    float timer;
    public float futuerSight = 100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is create

    void Start()
    {
        position = transform.position;

    }
    Vector3 desiredVelocity;
    Vector3 steering;
    // Update is called once per frame
     void Update()
    {
        timer += Time.deltaTime;
        currentPosition = target.position;
        if(timer >= 1f)
        {
            pastTargetVelocity = target.transform.position;
            timer = 0;
        }
        targetVelocity = ((currentPosition - pastTargetVelocity) / 1f);
        futurePosition = target.position + (targetVelocity * futuerSight);
    }
    void FixedUpdate()
    {
        // Compute steering force and set acceleration
        
        desiredVelocity = (futurePosition - transform.position).normalized * maxSpeed;
        steering = Vector3.ClampMagnitude(desiredVelocity - velocity, maxForce);
        acceleration = steering;

        // Derive position from acceleration
        velocity += acceleration * Time.fixedDeltaTime;
        position += velocity * Time.fixedDeltaTime;
        transform.position = position;


    }
}
