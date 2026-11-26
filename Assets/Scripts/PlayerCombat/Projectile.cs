using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public EnemyManager enemyManager;
    public int damage;
    public LayerMask whatIsNotPlayer;

    protected virtual void Expire()
    {
        Destroy(gameObject);
    } 

    public virtual void Create(int damage, List<string> args)
    {
        
    }
}
