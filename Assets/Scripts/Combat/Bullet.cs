using UnityEngine;

public class Bullet : MonoBehaviour
{
    private BulletPool pool;

    private Vector2 direction;
    private float speed;

    public void Initialize(BulletPool owner)
    {
        pool = owner;
    }

    public void Launch(Vector2 moveDirection, float bulletSpeed)
    {
        direction = moveDirection.normalized;
        speed = bulletSpeed;
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        Vector3 viewportPosition = Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPosition.y > 1.1f || viewportPosition.y < -0.1f)
        {
            Release();
        }
    }

    public void Release()
    {
        if (pool != null)
        {
            pool.Release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}