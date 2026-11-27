using UnityEngine;
using System.Collections.Generic;

public class Ballista : Weapon
{
    [Header("Firing")]
    public HitscanTracer tracer;
    public float primaryHitForce;
    public ProjectileParent orbAttract;

    [Header("EarlyDetonate")]
    private OrbAttract currentOrb;

    public override void Primary()
    {        
        //if cannot shoot, return
        if(!isReadyPrimary)
        {
            return;
        }

        //cast a line from center of player camera forward
        RaycastHit hit;
        bool didHit = Physics.Raycast(playerCam.position, playerCam.forward, out hit, 1000f, whatIsNotPlayer);
        if(!didHit)
        {
            hit.point = playerCam.position + playerCam.forward * 1000f;
        }

        //dammage enemyt if hit them
        Enemy hitEnemy;
        if(enemyManager.GetEnemyFromObject(hit.transform, out hitEnemy))
        {
            hitEnemy.rb.AddForce((transform.position - hitEnemy.transform.position).normalized * primaryHitForce, ForceMode.Impulse);
            hitEnemy.Damage(primaryDamage);
        }

        CreateTracer(tracer, hit, didHit);
    
        Recoil(recoilForce, primaryCooldown);

        //call the original primary (used cooldowns and such)
        base.Primary();
    }

    public override void Secondary()
    {
        if(currentOrb != null)
        {
            currentOrb.EarlyDetonate();
            return;
        }

        //do not run if cannot shoot
        if(!isReadySecondary)
        {
            return;
        }

        //cast a line from center of player camera forward
        RaycastHit hit;
        bool didHit = Physics.Raycast(playerCam.position, playerCam.forward, out hit);
        if(!didHit)
        {
            hit.point = playerCam.position + playerCam.forward * 1000f;
        }

        Projectile p = CreateProjectile(orbAttract, shotPoint.position, (hit.point - shotPoint.position).normalized);
        p.Create(secondaryDamage, new List<string>());
        currentOrb = (OrbAttract)p;

        Recoil(recoilForce * 1.5f, secondaryCooldown);

        //call orignal secondary for cooldown and such
        base.Secondary();

        //call original secondary
        base.Secondary();
    }
}
