using UnityEngine;

public class Bullet : MonoBehaviour
{
    private BulletPool pool;

    public void Initialize(BulletPool owner)
    {
        pool = owner;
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