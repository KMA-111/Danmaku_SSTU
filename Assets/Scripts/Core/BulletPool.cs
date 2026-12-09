using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private int initialSize = 20;

    private Queue<Bullet> availableBullets = new Queue<Bullet>();

    
    public void Release(Bullet bullet)
    {
        if (bullet == null || !bullet.gameObject.activeSelf)
            return;

        bullet.gameObject.SetActive(false);
        availableBullets.Enqueue(bullet);
    }

    
    
    private void Awake()
    {
        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < initialSize; i++)
        {
            Bullet bullet = CreateBullet();
            availableBullets.Enqueue(bullet);
        }
    }
    
    
    
    public Bullet Get()
    {
        Bullet bullet;

        if (availableBullets.Count == 0)
        {
            bullet = CreateBullet();
        }
        else
        {
            bullet = availableBullets.Dequeue();
        }

        bullet.gameObject.SetActive(true);

        return bullet;
    }

    
    
    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(bulletPrefab, transform);

        bullet.Initialize(this);
        bullet.gameObject.SetActive(false);

        return bullet;
    }



}