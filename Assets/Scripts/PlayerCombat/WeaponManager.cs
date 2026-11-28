using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder;

public class WeaponManager : MonoBehaviour
{
    [Header("Input")]
    private InputAction Primary;
    private InputAction Secondary;
    private InputAction Eqiup1;
    private InputAction Eqiup2;
    private InputAction Eqiup3;

    [Header("Selecting Weapon")]
    public int numUnlockWeapons;
    public Weapon[] UnlockedWeapons;
    public int selectedWeaponID = 0;
    public Weapon selectedWeapon; 

    [Header("References")]
    public Transform Camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //at the beginning, select nothing
        selectedWeaponID = -1;

        //assign inputs and respective methods
        Primary = InputSystem.actions.FindAction("Primary");
        Secondary = InputSystem.actions.FindAction("Secondary");
        Eqiup1 = InputSystem.actions.FindAction("Equip1");
        Eqiup2 = InputSystem.actions.FindAction("Equip2");
        Eqiup3 = InputSystem.actions.FindAction("Equip3");

        Primary.started += DoPrimary;
        Secondary.started += DoSecondary;

        Eqiup1.started += EquipWeapon1;
        Eqiup2.started += EquipWeapon2;
        Eqiup3.started += EquipWeapon3;
    }

    void OnDisable()
    {
        Primary.started -= DoPrimary;
        Secondary.started -= DoSecondary;

        Eqiup1.started -= EquipWeapon1;
        Eqiup2.started -= EquipWeapon2;
        Eqiup3.started -= EquipWeapon3;
    }

    void FixedUpdate()
    {
        //return if no selected weapon
        if(selectedWeaponID == -1)
        {
            return;
        }

        RaycastHit hit;
        if(Physics.Raycast(Camera.position, Camera.forward, out hit, 100f))
        {
            Vector3 pointAtPos = hit.point;
            selectedWeapon.lookAt = pointAtPos;    
        }
        else
        {
            selectedWeapon.lookAt = Camera.position + Camera.forward * 100f;
        }
    }

    void DoPrimary(InputAction.CallbackContext ctx)
    {
        //return if no selected weapon
        if(selectedWeaponID == -1)
        {
            return;
        }

        selectedWeapon.Primary();
    }

    void DoSecondary(InputAction.CallbackContext ctx)
    {
        //return if no selected weapon
        if(selectedWeaponID == -1)
        {
            return;
        }

        selectedWeapon.Secondary();
    }

    void EquipNewWeapon(int weaponID)
    {   
        if(selectedWeaponID != -1)
        {
            selectedWeapon.UnEquip();
        }

        selectedWeaponID = weaponID;
        selectedWeapon = UnlockedWeapons[selectedWeaponID];
        selectedWeapon.Equip();
    }

    void EquipWeapon1(InputAction.CallbackContext ctx)
    {
        if(numUnlockWeapons < 1)
        {
            return;
        }
        
        EquipNewWeapon(0);
    }

    void EquipWeapon2(InputAction.CallbackContext ctx)
    {
        if(numUnlockWeapons < 2)
        {
            return;
        }
        
        EquipNewWeapon(1);
    }

    void EquipWeapon3(InputAction.CallbackContext ctx)
    {
        if(numUnlockWeapons < 3)
        {
            return;
        }
        
        EquipNewWeapon(2);
    }
}
