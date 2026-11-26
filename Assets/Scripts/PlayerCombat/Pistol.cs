using System.Collections.Generic;
using UnityEngine;

public class Pistol : Weapon
{
    public HitscanTracer tracer;
    public ProjectileParent stickyBomb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }

    public override void Primary()
    {
        //if cannot shoot, return
        if(!isReadyPrimary)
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

        //dammage enemyt if hit them
        Enemy hitEnemy;
        if(enemyManager.GetEnemyFromObject(hit.transform, out hitEnemy))
        {
            hitEnemy.Damage(primaryDamage);
        }

        CreateTracer(tracer, hit, didHit);
    
        Recoil(recoilForce, primaryCooldown);

        //call the original primary (used cooldowns and such)
        base.Primary();
    }

    public override void Secondary()
    {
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

        Projectile p = CreateProjectile(stickyBomb, shotPoint.position, (hit.point - shotPoint.position).normalized);
        p.Create(secondaryDamage, new List<string>());

        Recoil(recoilForce * 1.5f, secondaryCooldown);

        //call orignal secondary for cooldown and such
        base.Secondary();
    }
}
