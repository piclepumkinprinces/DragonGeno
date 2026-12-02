using UnityEngine;

public class DragonMovement : MonoBehaviour
{
    public Transform spawnArea;

    [Space]

    public float speed = 2;
    public float playerDetectionRange;
    public float rotationSpeed;

    public Vector3 targetPosition;

    [Space]

    public bool isGrounded;
    public bool isFlying;
    public bool isSprinting;

    public Camera player;

    void Start()
    {
        SetRandomTarget();

        player = Camera.main;

        if (transform.position.y != 0.05 && isFlying == false)
        {
            transform.position = new Vector3(transform.position.x, 0.05f, transform.position.y);
        }
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            SetRandomTarget();
        }

        if (Vector3.Distance(targetPosition, player.transform.position) < playerDetectionRange)
        {
            isSprinting = true;
            speed = 1;
        }
        else
        {
            isSprinting = false;
            speed = 0.5f;
        }
    }

    void SetRandomTarget()
    {
        if (Random.Range(0, 2) == 1)
        {
            isFlying = true;
        }
        else
        {
            isFlying = false;
        }

        Vector3 halfSize = spawnArea.lossyScale / 2f;

        Vector3 randomPosition = new Vector3(
            Random.Range(-halfSize.x, halfSize.x),
            isFlying ? spawnArea.transform.position.y + 3.05f : spawnArea.transform.position.y + 1.05f,
            Random.Range(-halfSize.z, halfSize.z)
        );

        targetPosition = spawnArea.position + randomPosition;

        targetPosition = new Vector3(
            (float)System.Math.Round(targetPosition.x, 2),
            (float)System.Math.Round(targetPosition.y, 2),
            (float)System.Math.Round(targetPosition.z, 2)
        );
    }
}