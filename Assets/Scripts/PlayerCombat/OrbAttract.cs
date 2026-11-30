using UnityEngine;
using System.Collections.Generic;

public class OrbAttract : Projectile
{
    [Header("Movement")]
    public float speed = 0.3f;
    public float timeLeft = 10f;
    public float attractForce = 25f;
    public float range;

    [Header("Shooting")]
    public HitscanTracer hitscanTracer;

    public Transform deathVFX;

    void Start()
    {
        //expire after fuze runs out
        Invoke(nameof(Expire), timeLeft);
    }

    public override void Create(int damage, List<string> args)
    {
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

        List<Enemy> enemiesInRange = GetEnemyInRange(transform.position, range);
        foreach(Enemy e in enemiesInRange)
        {
            e.rb.AddForce((transform.position - e.transform.position).normalized * attractForce / 4f, ForceMode.Force);
            if((int)Random.Range(0, 100f) == 3)
            {
                e.Damage(7);
            }
        }

        //increase size
        if(transform.localScale.x < 2f)
        {
            transform.localScale += Vector3.one * Time.deltaTime;
        }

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

    public void EarlyDetonate()
    {
        attractForce *= 1.5f;
        Expire();
    }

    protected override void Expire()
    {
        //explode
        ExplosionToEnemy(transform.position, range, damage * 20, attractForce * 25f);

        //spawn death vfx
        Instantiate(deathVFX, transform.position, Quaternion.identity);

        //destroy parent
        Destroy(transform.parent.gameObject);
    }
}