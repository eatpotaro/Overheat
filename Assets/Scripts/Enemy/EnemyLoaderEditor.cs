/*using UnityEngine;
using TMPro;
using UnityEditor;
using UnityEngine.UI;

[CustomEditor(typeof(EnemyManager))]
public class CharacterSheetLoader : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EnemyManager reference = (EnemyManager)target;

        if(GUILayout.Button("Create"))
        {
            Enemy[] objects = FindObjectsByType<Enemy>(FindObjectsInactive.Include);

            foreach(Enemy e in objects)
            {
                Debug.Log("ds");
                e.enemyManager = reference;
            }
        }
    }
}
*/