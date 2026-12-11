using JetBrains.Rider.Unity.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class Following : MonoBehaviour
{
    public GameObject tracker;
    public Transform target;
    public Rigidbody rb;
    public float distanceFromTarget;
    
    public float time;
    public bool los;
    public Vector3 velocity;
    public Vector3 accelartion;
    public Vector3 position;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        

    }

    // Update is called once per frame
    void Update()
    {

        time  += Time.deltaTime;
        velocity = rb.linearVelocity;
        Vector3 trackForce = (target.transform.position - transform.position);
        Vector2 currentLocation = new Vector2(target.position.x, target.position.z).normalized;
        Vector2 desiredLocation = currentLocation * 10f;
        // magnitude is length of the vector.
        distanceFromTarget = Mathf.Sqrt(Mathf.Pow(trackForce.x, 2) + Mathf.Pow(trackForce.y, 2) + Mathf.Pow(trackForce.z, 2));
        
       
            //tracker.transform.position += (trackForce).normalized * Time.deltaTime * 5f;
            //rb.AddForce((trackForce).normalized * Time.deltaTime * 10f);
            rb.linearVelocity = new Vector3(trackForce.x, trackForce.y, trackForce.z) * 50f * Time.deltaTime;
        
        
        

        Debug.DrawRay(transform.position, target.transform.position, Color.green);
        Debug.DrawRay(transform.position, target.transform.position - transform.position, Color.red);

        
    }
    
    
}
