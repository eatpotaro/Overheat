using UnityEngine;

public class Pistol : Weapon
{
    public HitscanTracer tracerPrefab;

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
        if(!isReadyShoot)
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

        CreateTracer(tracerPrefab, hit, didHit);

        //call the original primary (used for recoil)
        base.Primary();
    }
}
