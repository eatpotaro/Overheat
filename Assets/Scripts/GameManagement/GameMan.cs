using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMan : MonoBehaviour
{
    public PlayerHeat heat;
    public InputAction resetAction;
    public EnemyManager enemyManager;
    public static List<int> unSavedKilledEnemyID = new List<int>();
    public static List<int> savedKilledEnemyID = new List<int>();
    private static bool killSavedEnemy = false;

    void Start()
    {
        //assign bindings to input
        resetAction = InputSystem.actions.FindAction("Reset");
        resetAction.performed += Reset;
        
        unSavedKilledEnemyID = new List<int>();

        //if killing enemies, do that
        if(killSavedEnemy)
        {
            //sort the list so we dont accidently delete the wrong enemy as we go down the list
            savedKilledEnemyID.Sort();

            //traverse in reverse order so deleteing enemies doesnt affect index others
            for(int i = savedKilledEnemyID.Count - 1; i >= 0; i--)
            {
                int index = savedKilledEnemyID[i];
                savedKilledEnemyID.RemoveAt(i);
                Destroy(enemyManager.EnemyObjects[index]);
                enemyManager.Remove(index);
            }
        }
    }

    void OnDisable()
    {
        resetAction.performed -= Reset;
    }

    void Reset(InputAction.CallbackContext ctx)
    {
        //called when retrying level
        //reset unsavedKilledenemyid as have not reached checkpoint
        unSavedKilledEnemyID = new List<int>();

        //set killsavedenemy to true so will kill the enemies when level starts
        killSavedEnemy = true;

        if(heat.isDead)
        {
            //load current scene again
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);            
        }
    }

    public void Reset()
    {
        //called when retrying level
        //reset unsavedKilledenemyid as have not reached checkpoint
        unSavedKilledEnemyID = new List<int>();

        //set killsavedenemy to true so will kill the enemies when level starts
        killSavedEnemy = true;
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        //todo rewrite to make it just exit to main menu
        savedKilledEnemyID = new List<int>();
        unSavedKilledEnemyID = new List<int>();
        Application.Quit();
    }
}
