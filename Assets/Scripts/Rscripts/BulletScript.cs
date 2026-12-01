using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed = 40f;
    public float lifetime = 10f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, moveDistance))
        {
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForceAtPosition(transform.forward * 10f, hit.point, ForceMode.Impulse);
            }

            Destroy(gameObject);
        }
        else
        {
            transform.Translate(Vector3.forward * moveDistance);
        }
    }
}