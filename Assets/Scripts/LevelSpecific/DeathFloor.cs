using UnityEngine;

public class DeathFloor : MonoBehaviour
{
    void OnCollisionEnter(Collision c)
    {
        PlayerHeat h;

        if(c.transform.TryGetComponent<PlayerHeat>(out h))
        {
            h.Damage(h.maxHeat + 1);
        }

        Enemy e;

        if(c.transform.TryGetComponent<Enemy>(out e))
        {
            e.Damage(229292992);
        }
    }
}
