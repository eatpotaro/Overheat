using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyManager enemyManager;

    public Rigidbody rb;
    public int health;
    public int damage;
    public LayerMask notEnemy;

    protected void Start()
    {
        enemyManager.EnemyValues.Add(this);
        enemyManager.EnemyObjects.Add(gameObject);
    }

    public void Damage(int damage)
    {
        health -= damage;

        if(health <= 0)
        {
            Kill();
        }
    }

    public void Kill()
    {
        enemyManager.Remove(this.gameObject);

        Destroy(gameObject);
    }    

    public Projectile CreateProjectile(ProjectileParent p, Vector3 pos, Vector3 forward)
    {
        Projectile projectile = Instantiate(p, pos, Quaternion.identity).projectile;

        projectile.enemyManager = enemyManager;
        projectile.transform.forward = forward;

        return projectile;
    }
}
