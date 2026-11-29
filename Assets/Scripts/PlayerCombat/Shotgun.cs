using UnityEngine;
using System.Collections.Generic;

public class Shotgun : Weapon
{
    public HitscanTracer tracer;
    public ProjectileParent orbShoot;
    public int numShots = 15;
    public int numShotsSecondary = 10;

    void Start()
    {
        base.Start();
    }
    public override void Primary()
    {
        //if cannot shoot, return
        if(!isReadyPrimary)
        {
            return;
        }

        //repeat for every shot
        for(int i = 0; i < numShots; i++)
        {
            //create a direction with a 15 degree spread
            Vector3 direction = Quaternion.Euler(Random.Range(-7f, 7f), Random.Range(-7f, 7f), Random.Range(-7f, 7f)) * playerCam.forward;

            //cast a line from center of player camera forward
            RaycastHit hit;
            bool didHit = Physics.Raycast(playerCam.position, direction, out hit, 1000f, whatIsNotPlayer);
            if(!didHit)
            {
                hit.point = playerCam.position + direction * 1000f;
            }

            //dammage enemyt if hit them
            Enemy hitEnemy;
            if(enemyManager.GetEnemyFromObject(hit.transform, out hitEnemy))
            {
                hitEnemy.Damage(primaryDamage);
            }

            CreateTracer(tracer, hit, didHit);
        }

        Recoil(recoilForce, primaryCooldown);

        //get the central direction from camera
        //for timing and such
        base.Primary();
    }

    public override void Secondary()
    {
        //if cannot shoot, return
        if(!isReadySecondary)
        {
            return;
        }            
        
        //make many projectiles
        for(int i = 0; i < numShotsSecondary; i++)
        {
            //create a direction with a big degree spread
            Vector3 direction = Quaternion.Euler(Random.Range(-45f, 45f), Random.Range(-45, 45f), 0f) * playerCam.forward;

            //cast a line from center of player camera forward
            RaycastHit hit;
            bool didHit = Physics.Raycast(playerCam.position, direction, out hit);
            if(!didHit)
            {
                hit.point = playerCam.position + direction * 10f;
            }

            Projectile p = CreateProjectile(orbShoot, shotPoint.position, (hit.point - shotPoint.position).normalized);

            //pass in players speed as an argument
            p.Create(secondaryDamage, new List<string>{enemyManager.player.linearVelocity.magnitude.ToString()});
        }

        Recoil(recoilForce, primaryCooldown);

        //for timing and such
        base.Secondary();
    }
}
