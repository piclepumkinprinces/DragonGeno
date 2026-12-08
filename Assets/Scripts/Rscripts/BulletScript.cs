using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float speed = 40f;
    public float lifetime = 10f;
    [Tooltip("Local rotation offset (in degrees) applied when the bullet spawns.")]
    public Vector3 rotationOffset = Vector3.zero;

    void Start()
    {
        transform.Rotate(rotationOffset, Space.Self);
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        Vector3 leftDirection = -transform.right;
        RaycastHit hit;

        if (Physics.Raycast(transform.position, leftDirection, out hit, moveDistance))
        {
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForceAtPosition(leftDirection * 10f, hit.point, ForceMode.Impulse);
            }

            Destroy(gameObject);
        }
        else
        {
            transform.Translate(Vector3.left * moveDistance, Space.Self);
        }
    }
}