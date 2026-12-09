using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform leftFirePoint;
    [SerializeField] private Transform rightFirePoint;

    [Header("Shooting Settings")]
    [SerializeField] private float fireInterval = 0.2f;
    [SerializeField] private float bulletSpeed = 8f;

    private float nextFireTime;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Z) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireInterval;
        }
    }

    private void Shoot()
    {
        FireFrom(leftFirePoint);
        FireFrom(rightFirePoint);
    }

    private void FireFrom(Transform firePoint)
    {
        Bullet bullet = bulletPool.Get();

        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        bullet.Launch(Vector2.up, bulletSpeed);
    }
}