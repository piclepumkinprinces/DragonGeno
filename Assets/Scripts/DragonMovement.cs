using UnityEngine;

public class DragonMovement : MonoBehaviour
{
    public Transform spawnArea;

    [Space]

    public float speed;
    public float playerDetectionRange;
    public float rotationSpeed;

    public Vector3 targetPosition;
    public Vector3 sprintTargetPosition;
    public Vector3 sprintDirection;

    [Space]

    public bool isGrounded;
    public bool isFlying;
    public bool isSprinting;

    public Camera player;

    void Start()
    {
        SetRandomTarget();

        player = Camera.main;

        if (transform.position.y != 0.5f && isFlying == false)
        {
            transform.position = new Vector3(transform.position.x, 0.5f, transform.position.z);
        }
    }

    void Update()
    {
        if (!isSprinting)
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
        }
        else
        {
            if (isSprinting)
            {
                speed = 1;

                transform.position = Vector3.MoveTowards(
                    transform.position,
                    sprintTargetPosition,
                    speed * Time.deltaTime
                );

                sprintDirection = transform.position - player.transform.position;
                sprintDirection.y = 0;
                sprintDirection.Normalize();

                Quaternion targetRotation = Quaternion.LookRotation(sprintDirection);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );

                if (Vector3.Distance(transform.position, sprintTargetPosition) < 0.1)
                {
                    isSprinting = false;

                    speed = 0.5f;
                }
            }
        }

        if (Vector3.Distance(transform.position, player.transform.position) < playerDetectionRange)
        {
            isSprinting = true;

            SetRandomTarget();
        }
    }

    void SetRandomTarget()
    {
        if (!isSprinting)
        {
            isFlying = Random.Range(0, 2) == 1;

            BoxCollider area = spawnArea.GetComponent<BoxCollider>();

            Vector3 halfSize = area.size / 2f;

            // Random X en Z binnen de spawn area
            Vector3 localPosition = new Vector3(
                Random.Range(-halfSize.x, halfSize.x),
                0,
                Random.Range(-halfSize.z, halfSize.z)
            );

            // Omzetten naar world position
            Vector3 worldPosition = spawnArea.TransformPoint(
                area.center + localPosition
            );

            targetPosition = new Vector3(
                worldPosition.x,
                spawnArea.position.y + (isFlying ? 3.05f : 1.05f),
                worldPosition.z
            );
        }
        else
        {
            Vector3 desiredPosition = transform.position + sprintDirection * 10f;

            BoxCollider area = spawnArea.GetComponent<BoxCollider>();

            Vector3 localPosition = spawnArea.InverseTransformPoint(desiredPosition);

            Vector3 halfSize = area.size / 2f;

            localPosition.x = Mathf.Clamp(
                localPosition.x,
                area.center.x - halfSize.x,
                area.center.x + halfSize.x
            );

            localPosition.z = Mathf.Clamp(
                localPosition.z,
                area.center.z - halfSize.z,
                area.center.z + halfSize.z
            );

            sprintTargetPosition = spawnArea.TransformPoint(localPosition);
        }
    }

    public void Die()
    {
        if (isFlying)
        {

        }

        if (isSprinting)
        {

        }

        if (isGrounded)
        {

        }
    }
}