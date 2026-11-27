using UnityEditor.Callbacks;
using UnityEngine;

public class EnemyProjectileBasic : Projectile
{
    public bool friendly;
    public Rigidbody rb;
    public float speed;
    private Vector3 direc;

    void OnCollisionEnter(Collision collision)
    {
        if(!friendly && collision.gameObject == enemyManager.player.gameObject)
        {
            enemyManager.playerHeat.Damage(damage);
        }
        else if(friendly && enemyManager.EnemyObjects.Contains(collision.gameObject))
        {
            int index = enemyManager.EnemyObjects.IndexOf(collision.gameObject);
            enemyManager.EnemyValues[index].Damage(damage);
        }

        Expire();
    }

    void Start()
    {
        direc = transform.forward;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direc * speed;
    }

    public override void Deflect()
    {
        friendly = true;
        gameObject.layer = 7;
        rb.linearVelocity = -rb.linearVelocity;
        direc = -direc;
    }

    protected override void Expire()
    {
        Destroy(transform.parent.gameObject);
    }
}
