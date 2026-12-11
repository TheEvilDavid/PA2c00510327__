using UnityEngine;

public class Flee : MonoBehaviour

{
    public Transform target;
    public float maxSpeed = 5, maxForce = 4;
    public Vector3 acceleration;
    public Vector3 velocity, Startposition;
    public float distanceFromTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Startposition = transform.position;
    }
    Vector3 desiredVelocity;
    Vector3 steering;

    // Update is called once per frame
    void FixedUpdate()
    {

        // Compute steering force and set acceleration
        desiredVelocity = (target.position - transform.position).normalized * maxSpeed;
        distanceFromTarget = Mathf.Sqrt(Mathf.Pow((target.position - transform.position).x, 2) + Mathf.Pow((target.position - transform.position).y, 2) + Mathf.Pow((target.position - transform.position).z, 2));
        if (distanceFromTarget < 10f)
        {
            runAway();
        }
        else
        {
            steering = Vector3.ClampMagnitude(desiredVelocity - velocity, maxForce);
            acceleration = steering;

            // Derive position from acceleration
            velocity += acceleration * Time.fixedDeltaTime;
            Startposition += velocity * Time.fixedDeltaTime;
            transform.position = Startposition;
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, velocity);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, desiredVelocity);
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position + velocity, steering);
    }
    void runAway()
    {
        desiredVelocity = (transform.position - target.position).normalized * maxSpeed;
        steering = Vector3.ClampMagnitude(desiredVelocity - velocity, maxForce);
        acceleration = steering;

        // Derive position from acceleration
        velocity += acceleration * Time.fixedDeltaTime;
        Startposition += velocity * Time.fixedDeltaTime;
        transform.position = Startposition;
    }
}

