using System.Collections.Generic;
using UnityEngine;

public class OrbShoot : Projectile
{
    [Header("Movement")]
    public float speed = 3f;
    public float timeLeft = 1f;
    public float decel = 0.05f;

    [Header("Shooting")]
    public HitscanTracer hitscanTracer;

    void Start()
    {
        //expire after fuze runs out
        Invoke(nameof(Expire), timeLeft);
    }

    public override void Create(int damage, List<string> args)
    {
        //add in players speed;
        speed += float.Parse(args[0]) / 25f; 

        base.Create(damage, args);
    }

    void Update()
    {
        if(Time.timeScale == 0)
        {
            return;
        }

        //move forward
        transform.position += transform.forward * speed * Time.deltaTime * 60f;
        speed = Mathf.Lerp(speed, 0f, decel * Time.deltaTime * 60f);

        //increase size
        transform.localScale += Vector3.one * decel * Time.deltaTime * 120f;

        //hit something on path
        RaycastHit hit;
        bool didHit = Physics.Raycast(transform.position, transform.forward, out hit, speed, whatIsNotPlayer);
        
        //exit if didnt hit something
        if(!didHit)
        {
            return;
        }

        //bounce
        transform.forward = Vector3.Reflect(transform.forward, hit.normal);
    }

    protected override void Expire()
    {
        //find nearest enemy in line of sight
        Enemy nearest = null;
        float nearestDist = float.MaxValue;

        for(int i = 0; i < enemyManager.EnemyObjects.Count; i++)
        {
            //store current enemy
            Enemy currentEnemy = enemyManager.EnemyValues[i];

            RaycastHit enemyHit;
            if(Physics.Raycast(transform.position, (currentEnemy.transform.position - transform.position), out enemyHit))
            {
                if(enemyHit.transform.gameObject != enemyManager.EnemyObjects[i])
                {
                    //if hit something else then continue
                    continue;
                }
            }
            else
            {
                //check next enemy if not in line of sight
                continue;
            }

            float dist = Vector3.Distance(enemyManager.EnemyValues[i].transform.position, transform.position);
            if(dist < nearestDist)
            {
                nearest = currentEnemy;
                nearestDist = dist;
            }
        }

        Vector3 direction = transform.forward;
        if(nearest != null)
        {
            direction = (nearest.transform.position - transform.position);
            nearest.Damage(damage);
        }

        //cast a line from center of orb to nearest enemy
        RaycastHit hit;
        bool didHit = Physics.Raycast(transform.position, direction, out hit, 1000f, whatIsNotPlayer);
        if(!didHit)
        {
            hit.point = transform.position + direction * 1000f;
        }

        CreateTracer(hitscanTracer, transform.position, hit, didHit);

        Destroy(transform.parent.gameObject);
    }
}
