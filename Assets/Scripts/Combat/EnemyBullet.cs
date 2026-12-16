using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private EnemyBulletManager manager;

    private Vector2 direction;
    private float speed;

    public void Initialize(EnemyBulletManager owner)
    {
        manager = owner;
    }

    public void Launch(Vector2 moveDirection, float bulletSpeed)
    {
        direction = moveDirection.normalized;
        speed = bulletSpeed;

        if (manager != null)
        {
            manager.Register(this);
        }
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    public void Release()
    {
        if (manager != null)
        {
            manager.Unregister(this);
        }

        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(1);
    }
}