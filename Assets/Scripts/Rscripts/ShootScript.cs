using UnityEngine;
using UnityEngine.InputSystem;

public class VRShoot : MonoBehaviour
{
    [Header("VR Input")]
    public InputActionProperty leftShootAction;
    public InputActionProperty rightShootAction;

    [Header("Hold State")]
    public Snaptest snaptest;

    [Header("Projectile")]
    public GameObject bulletPrefab;
    public Transform firePoint;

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
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}