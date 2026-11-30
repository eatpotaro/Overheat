using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHeat : MonoBehaviour
{
    public PlayerMovement pm;
    public float heat = 0;
    public float maxHeat = 100;
    public Slider thermometer;
    public Image fill;
    public Color lowTempColour;
    public Color highTempColour;
    public float heatLossRate;
    public float dashHeatGainRate;
    public float dashFlatGain;
    public PlayerMovement.MoveState prevState;
    public bool isDead = false;
    public MonoBehaviour[] behavioursToDisableOnDeath;
    public Transform deathVFX;
    public TMP_Text heatText;
    public TMP_Text deathText;

    void Start()
    {
        heat = 0;
        deathText.alpha = 0F;
    }

    public void Damage(float heatIncrease)
    {
        heat += heatIncrease;
    }

    void Update()
    {
        heat = Mathf.Clamp(heat, 0f, 100f);
        thermometer.value = Mathf.Lerp(thermometer.value, heat / maxHeat, Time.deltaTime * 12f);
        fill.color = Color.Lerp(lowTempColour, highTempColour, thermometer.value);
    }

    void FixedUpdate()
    {
        if(heat >= maxHeat)
        {
            KillPlayer();
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        if(pm.state == PlayerMovement.MoveState.Dashing)
        {
            if(prevState != pm.state)
            {
                heat += dashFlatGain * 0.8f;
            }
            heat += dashHeatGainRate * 0.5f;
        }

        heat -= heatLossRate * pm.PlayerRB.linearVelocity.magnitude;

        prevState = pm.state;

        //update UI
        if(IsTemp(1, 3))
        {
            heatText.text = $"HEAT: LOW";
        }
        else if(IsHalf())
        {
            heatText.text = $"HEAT: NORMAL";
        }
        else if(IsThreeQuarts())
        {
            heatText.text = $"HEAT: HIGH";
        }
        else
        {
            heatText.text = $"HEAT: ABNORMAL";
        }
    }

    public void KillPlayer()
    {
        Instantiate(deathVFX, transform.position, Quaternion.identity);

        foreach(MonoBehaviour mb in behavioursToDisableOnDeath)
        {
            mb.enabled = false;
        }
        isDead = true;

        heat = 9999999f;
        pm.PlayerRB.linearVelocity = Vector3.Scale(pm.PlayerRB.linearVelocity, new Vector3(0.9f, 1f, 0.9f));

        if(GameMan.instance.endPanelTarget == GameMan.instance.endPanelShown)
        {
            deathText.alpha = 0f;
        }
        else
        {
            deathText.alpha = 255f;
        }
    }

    public bool IsTemp(int num, int div)
    {
        return heat < (maxHeat * num) / div;
    }
    public bool IsHalf()
    {
        return heat < (maxHeat / 2);
    }

    public bool IsThreeQuarts()
    {
        return heat < ((maxHeat * 3) / 4);
    }

    public bool IsNinety()
    {
        return heat < ((maxHeat * 9) / 10);
    }
}
