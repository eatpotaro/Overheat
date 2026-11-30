using UnityEngine;

public class UnlockWeapon : Interactable
{

    public WeaponManager man;
    public int UnlockNum;
    protected override void Action()
    {
        man.numUnlockWeapons = UnlockNum;
        Destroy(gameObject);
    }
}
