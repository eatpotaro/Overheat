using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyManager enemyManager;

    public Rigidbody rb;
    public int health;
    public int damage;
    public LayerMask notEnemy;
    public Transform damageVFX;
    public Transform deathVFX;
    private bool isDead = false;
    public bool isAwake;

    protected void Awake()
    {
        enemyManager.EnemyValues.Add(this);
        enemyManager.EnemyObjects.Add(gameObject);
    }

    public void Damage(int damage)
    {
        if(isDead)
        {
            return;
        }

        if(!isAwake)
        {
            Wakup(true);
        }

        health -= damage;

        if(health > 0)
        {
            Instantiate(damageVFX, transform.position, Quaternion.identity);
        }
        if(health <= 0)
        {
            Kill();
        }
    }

    protected virtual void Wakup(bool angry = false)
    {
        isAwake = true;
    }

    void Update()
    {
        if(isDead)
        {
            enemyManager.Remove(this.gameObject);
            Destroy(gameObject);
        }
    }

    public void Kill()
    {
        isDead = true;
        try
        {
            Instantiate(deathVFX, transform.position, Quaternion.identity);
        }
        catch
        {
            Debug.Log(transform.gameObject.name);
        }
    }

    public Projectile CreateProjectile(ProjectileParent p, Vector3 pos, Vector3 forward)
    {
        Projectile projectile = Instantiate(p, pos, Quaternion.identity).projectile;

        projectile.enemyManager = enemyManager;
        projectile.transform.forward = forward;

        return projectile;
    }
}
