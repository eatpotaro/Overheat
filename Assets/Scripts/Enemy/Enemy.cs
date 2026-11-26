using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyManager enemyManager;
    public Rigidbody rb;
    public int Health;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Damage(int damage)
    {
        Health -= damage;

        if(Health <= 0)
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
