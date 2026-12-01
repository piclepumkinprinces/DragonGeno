using UnityEngine;
using UnityEngine.InputSystem;

public class VRShoot : MonoBehaviour
{
    public InputActionProperty shootAction;
    public GameObject bulletPrefab;
    public Transform firePoint;

    void OnEnable()
    {
        if (shootAction.action != null)
        {
            shootAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (shootAction.action != null)
        {
            shootAction.action.Disable();
        }
    }

    void Update()
    {
        if (shootAction.action != null && shootAction.action.WasPressedThisFrame())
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