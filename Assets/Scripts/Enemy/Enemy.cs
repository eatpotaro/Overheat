using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyManager enemyManager;

    public Rigidbody rb;
    public int health;
    public float damage;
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
}
