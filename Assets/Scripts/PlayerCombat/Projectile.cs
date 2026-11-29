using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Projectile : MonoBehaviour
{
    public EnemyManager enemyManager;
    public int damage;
    public LayerMask whatIsNotPlayer;
    public LayerMask whatIsEnemy;

    protected virtual void Expire()
    {
        Destroy(gameObject);
    } 

    public virtual void Create(int damage, List<string> args)
    {
        this.damage = damage;
    }

    public List<Enemy> GetEnemyInRange(Vector3 position, float range)
    {        
        if(!Physics.CheckSphere(position, range, whatIsEnemy))
        {
            return new List<Enemy>();
        }

        List<Enemy> enemiesInBlastList = new List<Enemy>(); 
        
        for(int i = 0; i < enemyManager.EnemyObjects.Count; i++)
        {
            float dist = Vector3.Distance(enemyManager.EnemyValues[i].transform.position, position);
            if(dist < range)
            {
                enemiesInBlastList.Add(enemyManager.EnemyValues[i]);
            }
        }

        return enemiesInBlastList;
    }

    public virtual void Deflect()
    {
    }

    public void ExplosionToEnemy(Vector3 position, float range, int damage, float force)
    {
        if(!Physics.CheckSphere(position, range, whatIsEnemy))
        {
            return;
        }

        List<Enemy> enemiesInBlastList = new List<Enemy>(); 
        List<float> distancesList = new List<float>();
        
        for(int i = 0; i < enemyManager.EnemyObjects.Count; i++)
        {
            float dist = Vector3.Distance(enemyManager.EnemyValues[i].transform.position, position);
            if(dist < range)
            {
                enemiesInBlastList.Add(enemyManager.EnemyValues[i]);
                distancesList.Add(dist);
            }
        }

        Enemy[] enemiesInBlast = enemiesInBlastList.ToArray();
        float[] distances = distancesList.ToArray();

        for(int i = 0; i < enemiesInBlast.Length; i++)
        {
            enemiesInBlast[i].rb.AddExplosionForce(force, position, range, 0.5f);
            enemiesInBlast[i].Damage( (int) (Mathf.Max( (float)damage / Mathf.Max(distances[i], 1f), 0f ) ) );
        }
    }

    public void ExplosionToPlayer(Vector3 position, float range, int damage, float force, bool friendly)
    {
        Rigidbody rb = enemyManager.player;
        rb.AddExplosionForce(force, position, range, 0);
        rb.AddExplosionForce(force, new Vector3(position.x, rb.transform.position.y, position.z), range, 0);
    }

    public void CreateTracer(HitscanTracer tracer, Vector3 start, RaycastHit hit, bool didHit)
    {
        //draw line between gun shoot point and hit
        HitscanTracer hitscanTracer = Instantiate(tracer, start, Quaternion.LookRotation(hit.point - start));
        hitscanTracer.target = hit.point;
        hitscanTracer.hitSomething = didHit;
    }
}
