using UnityEngine;

public class DragonMovement : MonoBehaviour
{
    public Transform spawnArea;

    [Space]

    public float speed = 1;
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

        if (transform.position.y != 0.05 && isFlying == false)
        {
            transform.position = new Vector3(transform.position.x, 0.05f, transform.position.y);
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
                speed = 2;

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

                    speed = 2;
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
        else
        {
            if (isSprinting)
            {
                sprintTargetPosition = transform.position + sprintDirection * 10f;
            }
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