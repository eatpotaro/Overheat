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
    public Weapon[] UnlockedWeapons;
    public int selectedWeaponID = 0;
    public Weapon selectedWeapon; 

    [Header("References")]
    public Transform Camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //assign inputs and respective methods
        Primary = InputSystem.actions.FindAction("Primary");
        Secondary = InputSystem.actions.FindAction("Secondary");
        Eqiup1 = InputSystem.actions.FindAction("Eqiup1");
        Eqiup2 = InputSystem.actions.FindAction("Eqiup2");
        Eqiup3 = InputSystem.actions.FindAction("Eqiup3");

        Primary.started += DoPrimary;
    }

    void FixedUpdate()
    {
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
        selectedWeapon.Primary();
    }
}
