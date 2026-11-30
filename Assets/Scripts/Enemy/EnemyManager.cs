using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<GameObject> EnemyObjects;
    public List<Enemy> EnemyValues;
    public Rigidbody player;
    public PlayerHeat playerHeat;
    public int startingEnemy;
    
    void Start()
    {
        startingEnemy = EnemyObjects.Count;
    }

    public bool GetEnemyFromObject(Transform trans, out Enemy e)
    {
        if(trans == null)
        {
            e = null;
            return false;
        }

        GameObject go = trans.gameObject;

        if(EnemyObjects.Contains(go))
        {
            e = EnemyValues[EnemyObjects.IndexOf(go)];
            return true;
        }

        e = null;
        return false;
    }

    public void Remove(GameObject go)
    {
        int index = EnemyObjects.IndexOf(go);
        EnemyObjects.RemoveAt(index);
        EnemyValues.RemoveAt(index);

        GameMan.unSavedKilledEnemyID.Add(index);
    }    
    public void Remove(int index)
    {
        EnemyObjects.RemoveAt(index);
        EnemyValues.RemoveAt(index);

        GameMan.unSavedKilledEnemyID.Add(index);
    }
}
