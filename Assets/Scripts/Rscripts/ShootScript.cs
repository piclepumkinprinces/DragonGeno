using UnityEngine;
using UnityEngine.InputSystem;

public class VRShoot : MonoBehaviour
{
    [Header("VR Input")]
    public InputActionProperty leftShootAction;
    public InputActionProperty rightShootAction;

    [Header("Hold State")]
    public DoublehandSnaptest snaptest;

    [Header("Projectile")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;
    public bool invertRedAxis = false;

    void OnEnable()
    {
        if (leftShootAction.action != null)
        {
            leftShootAction.action.Enable();
        }

        if (rightShootAction.action != null)
        {
            rightShootAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (leftShootAction.action != null)
        {
            leftShootAction.action.Disable();
        }

        if (rightShootAction.action != null)
        {
            rightShootAction.action.Disable();
        }
    }

    void Update()
    {
        if (snaptest == null) return;

        bool leftPressed = leftShootAction.action != null && leftShootAction.action.WasPressedThisFrame();
        bool rightPressed = rightShootAction.action != null && rightShootAction.action.WasPressedThisFrame();

        if (leftPressed && snaptest.inLefthand)
        {
            Shoot();
        }
        else if (rightPressed && snaptest.inRighthand)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        // Red axis in Unity is firePoint.right (+X)
        Vector3 shootDirection = invertRedAxis ? -firePoint.right : firePoint.right;

        // Align the bullet's forward (blue) axis with the firePoint's red axis
        Quaternion spawnRotation = Quaternion.LookRotation(shootDirection, firePoint.up);
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, spawnRotation);

        // If the bullet uses a Rigidbody, launch it immediately along the red axis
        if (bullet.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = shootDirection * bulletSpeed;
        }
    }
}