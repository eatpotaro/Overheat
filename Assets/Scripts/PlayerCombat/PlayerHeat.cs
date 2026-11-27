using UnityEngine;

public class PlayerHeat : MonoBehaviour
{
    public PlayerMovement pm;
    private float heat = 0;
    private float maxHeat = 100;

    void Start()
    {
        heat = 0;
    }

    public void Damage(float heatIncrease)
    {
        heat += heatIncrease;
    }
}
