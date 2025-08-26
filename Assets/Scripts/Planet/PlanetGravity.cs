using UnityEngine;

public class PlanetGravity : MonoBehaviour
{
    [SerializeField] GameObject planet;
    [SerializeField] float gravityForce;
    [SerializeField] float gravityDistance;
    private Rigidbody2D rb;
    private float lookAngle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, planet.transform.position);
        Vector3 vec = planet.transform.position - transform.position;
        rb.AddForce(vec.normalized * (1.0f - dist / gravityDistance) * gravityForce);

        lookAngle = 90 + Mathf.Atan2(vec.y, vec.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, lookAngle);
    }
}
