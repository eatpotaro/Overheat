using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraEffects : MonoBehaviour
{
    public PlayerMovement pm;
    public PlayerHeat heat;
    public Volume volume;
    public Camera playerCam;
    public float baseFOV;
    public float wallrunAngle = 10f;
    public float baseHeight = 0f;
    private float targetFOV;
    private float targetAngle;
    private float targetHeight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {  
        if(heat.isDead)
        {
            targetAngle = 90;
            targetHeight = -2f;
            Vector3 currentrotation = playerCam.transform.rotation.eulerAngles;
            playerCam.transform.rotation = Quaternion.Euler(currentrotation.x, currentrotation.y, Mathf.Lerp(currentrotation.z, currentrotation.z > 180 ? (360 + targetAngle) : targetAngle, Time.deltaTime * 3f));
            playerCam.transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Lerp(transform.localPosition.y, targetHeight, Time.deltaTime * 3f), transform.localPosition.z);
        }

        //if 3 quarters, start vignette red colour
        //if halfway hot, start vignette
        Vignette vg;
        if(!heat.IsThreeQuarts())
        {
            volume.profile.TryGet<Vignette>(out vg);
            vg.intensity.value = Mathf.Lerp(0.2f, 0.35f, (heat.heat - (3 * heat.maxHeat / 4)) / (heat.maxHeat / 4) );
        }
        else if(!heat.IsHalf())
        {
            volume.profile.TryGet<Vignette>(out vg);
            vg.intensity.value = Mathf.Lerp(0.0f, 0.2f, (heat.heat - heat.maxHeat / 2) / (heat.maxHeat / 4) );
        }
        else
        {
            volume.profile.TryGet<Vignette>(out vg);
            vg.intensity.value = 0;
        }


        if(pm.state == PlayerMovement.MoveState.Wallrunning)
        {
            if(pm.leftWall)
            {
                targetAngle = -wallrunAngle;
            }
            else
            {
                targetAngle = wallrunAngle;
            }            
        }
        else
        {
            targetFOV = baseFOV;
            Invoke(nameof(ResetAngle), 0.05f);
        }

        if(pm.state == PlayerMovement.MoveState.Dashing)
        {
            targetFOV = baseFOV + 20f;
        }
        else
        {
            targetFOV = baseFOV;
        }

        if(pm.state == PlayerMovement.MoveState.Sliding)
        {
            targetHeight = baseHeight - 1f;
        }
        else
        {
            targetHeight = baseHeight;
        }

        Vector3 rotation = playerCam.transform.rotation.eulerAngles;

        playerCam.transform.rotation = Quaternion.Euler(rotation.x, rotation.y, Mathf.Lerp(rotation.z, rotation.z > 180 ? (360 + targetAngle) : targetAngle, Time.deltaTime * 3f));
        playerCam.fieldOfView = Mathf.Lerp(playerCam.fieldOfView, targetFOV, Time.deltaTime * 3f);
        playerCam.transform.localPosition = new Vector3(transform.localPosition.x, Mathf.Lerp(transform.localPosition.y, targetHeight, Time.deltaTime * 3f), transform.localPosition.z);
    }

    void ResetAngle()
    {
        targetAngle = 0f;
    }
}
