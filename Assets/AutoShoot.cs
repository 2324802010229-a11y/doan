using UnityEngine;
using System.Linq;

public class AutoShoot : MonoBehaviour
{
    public GameObject bulletPrefab;  // Prefab của viên đạn
    public float fireRate = 0.5f;    // Tốc độ bắn (0.5 giây/bắn 1 lần)
    private float fireCooldown = 0f;

    void Update()
    {
        fireCooldown -= Time.deltaTime;

        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null && fireCooldown <= 0f)
        {
            Shoot(nearestEnemy.transform);
            fireCooldown = fireRate;
        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) return null;

        GameObject nearest = enemies
            .OrderBy(e => Vector3.Distance(transform.position, e.transform.position))
            .FirstOrDefault();

        return nearest;
    }

    void Shoot(Transform target)
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Vector3 dir = (target.position - transform.position).normalized;

        bullet.GetComponent<Bullet>().SetDirection(dir);
    }
}
