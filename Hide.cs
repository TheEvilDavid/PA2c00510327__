using Unity.VisualScripting;
using UnityEngine;

public class Hide : MonoBehaviour
{
    public Transform target;
    public Transform cover;
    public float maxSpeed = 5, maxForce = 4;
    public Vector3 acceleration;
    public Vector3 velocity, Startposition;
    public bool hasReachedTarget = false;
    public bool closeToCover = false;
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
        Vector3 vec = target.position - transform.position;
        Vector3 hidePos = new Vector3(5f, 0, 5f);
        distanceFromTarget = Mathf.Sqrt(Mathf.Pow(vec.x, 2) + Mathf.Pow(vec.y, 2) + Mathf.Pow(vec.z, 2));

        if (distanceFromTarget < 10f && !closeToCover)
        {
            // Compute steering force and set acceleration
            desiredVelocity = (transform.position - target.position).normalized * maxSpeed;

            steering = Vector3.ClampMagnitude(desiredVelocity - velocity, maxForce);
            acceleration = steering;

            // Derive position from acceleration
            velocity += acceleration * Time.fixedDeltaTime;
            Startposition += velocity * Time.fixedDeltaTime;
            transform.position = Startposition;
        }
        if(distanceFromTarget < 10f && closeToCover){
            desiredVelocity = (transform.position - target.position ).normalized * maxSpeed;

            steering = Vector3.ClampMagnitude(desiredVelocity - velocity, maxForce);
            acceleration = steering;

            // Derive position from acceleration
            velocity += acceleration * Time.fixedDeltaTime;
            Startposition += velocity * Time.fixedDeltaTime;
            transform.position = Startposition;
        }
        
        if (distanceFromTarget <= 1.0)
        {
            hasReachedTarget = true;
        }
        if (distanceFromTarget < 10f)
        {
            hasReachedTarget = false;
        }
    }
    void OnTriggerStay(Collider other)
    {
        
        if (other.CompareTag("Cover"))
        {
            closeToCover = true;
            cover = other.transform;
            Debug.DrawRay(other.transform.position, target.position - other.transform.position, Color.yellow);

            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        closeToCover = false;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.aliceBlue;
        Gizmos.DrawRay(transform.position, velocity);
        Gizmos.color = Color.mediumVioletRed;
        Gizmos.DrawRay(transform.position, desiredVelocity);
        Gizmos.color = Color.mintCream;
        Gizmos.DrawRay(transform.position + velocity, steering);
    }
}