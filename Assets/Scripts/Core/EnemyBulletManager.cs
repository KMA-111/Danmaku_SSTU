
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletManager : MonoBehaviour
{
    private readonly HashSet<EnemyBullet> activeBullets = new HashSet<EnemyBullet>();

    public void Register(EnemyBullet bullet)
    {
        if (bullet != null)
        {
            activeBullets.Add(bullet);
        }
    }

    public void Unregister(EnemyBullet bullet)
    {
        if (bullet != null)
        {
            activeBullets.Remove(bullet);
        }
    }

    public void ClearAll()
    {
        // Создаём копию, чтобы безопасно изменять исходный список.
        EnemyBullet[] bullets = new EnemyBullet[activeBullets.Count];
        activeBullets.CopyTo(bullets);

        foreach (EnemyBullet bullet in bullets)
        {
            if (bullet != null)
            {
                bullet.Release();
            }
        }

        activeBullets.Clear();
    }
}

