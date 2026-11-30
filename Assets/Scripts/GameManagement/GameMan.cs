using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameMan : MonoBehaviour
{
    public static GameMan instance;

    public PlayerHeat heat;
    public InputAction resetAction;
    public EnemyManager enemyManager;
    public static List<int> unSavedKilledEnemyID = new List<int>();
    public static List<int> savedKilledEnemyID = new List<int>();
    private static bool killSavedEnemy = false;
    public Image EndPanel;
    public Vector3 endPanelHidden;
    public Vector3 endPanelShown;
    public Vector3 endPanelTarget;
    public TMP_Text[] text = new TMP_Text[3];
    public float startTime;

    void Awake()
    {
        instance = this;
    }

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

        endPanelTarget = endPanelHidden;

        startTime = Time.time;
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
        SceneManager.LoadScene(0);
    }

    public void FinishMap()
    {
        text[0].text = $"Map finished: {SceneManager.GetActiveScene().name}";
        text[1].text = $"Killed: {enemyManager.startingEnemy - enemyManager.EnemyObjects.Count} out of {enemyManager.startingEnemy}";
        text[2].text = $"Time: {Time.time - startTime}";
        endPanelTarget = endPanelShown;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadScene(int sceneNum)
    {
        SceneManager.LoadScene(sceneNum);
    }

    void Update()
    {
        EndPanel.rectTransform.localPosition = Vector3.Lerp(EndPanel.rectTransform.localPosition, endPanelTarget, 0.1f);
    }
}
