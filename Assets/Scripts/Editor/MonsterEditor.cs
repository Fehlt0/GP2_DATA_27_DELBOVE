using UnityEditor;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

[CustomEditor(typeof(Monster))]
public class MonsterEditor : Editor
{
    private Element testElement;
    private int testPower;
    private int testDamage;
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        Monster soMonster = (Monster)target;

        SerializedProperty monsterName = serializedObject.FindProperty("monsterName");
        SerializedProperty monsterIcon = serializedObject.FindProperty("icon");
        SerializedProperty monsterLife = serializedObject.FindProperty("life");
        
        if (string.IsNullOrWhiteSpace(monsterName.stringValue))
            EditorGUILayout.HelpBox("Le monstre n'a pas de nom.", MessageType.Warning);

        EditorGUILayout.PropertyField(monsterName);

        //EditorGUILayout.PrefixLabel("Name");
        //lName.stringValue = EditorGUILayout.TextArea("Name", GUILayout.Height(80f));


        EditorGUILayout.PropertyField(monsterIcon);
        SpritePreview.Draw(monsterIcon.objectReferenceValue as Sprite);
        
        SerializedProperty monsterAttack = serializedObject.FindProperty("attack");
        SerializedProperty monsterResistances = serializedObject.FindProperty("resistances");
        
        EditorGUILayout.PropertyField(monsterName);
        EditorGUILayout.PropertyField(monsterIcon);
        EditorGUILayout.PropertyField(monsterLife); 
        EditorGUILayout.PropertyField(monsterAttack);
        
        //true pour afficher tout les éléments de la liste
        EditorGUILayout.PropertyField(monsterResistances, true);
        
        serializedObject.ApplyModifiedProperties();
        
        EditorGUILayout.Space();
        
        EditorGUILayout.LabelField("Simulateur de dégâts", EditorStyles.boldLabel);


        testElement = (Element) EditorGUILayout.EnumPopup("Élément de l'attaque : " , testElement);
        testPower = (int)EditorGUILayout.IntSlider("Puissance",testPower, 0,100);

        Rect barRect = EditorGUILayout.GetControlRect();
        testDamage = soMonster.GetDamageTaken(testElement, testPower);
        EditorGUI.ProgressBar(barRect, testDamage/(float) testPower,  testDamage + "/" + testPower);
        
        if (testDamage > 0)
            EditorGUILayout.LabelField("Coups pour le vaincre", Mathf.CeilToInt(soMonster.life / (float)testDamage).ToString());
        else
            EditorGUILayout.LabelField("Coups pour le vaincre", "Invulnérable");

        EditorGUILayout.Space();

        if (GUILayout.Button("Valeurs par défaut")) ResetToDefault((Monster)target);
        
        
    }

    private void ResetToDefault(Monster pMonster)
    {
        Undo.RecordObject(pMonster, "Valeurs par défaut du monstre");

        pMonster.life = Monster.DefaultLife;
        pMonster.attack = Monster.DefaultAttack;
        pMonster.resistances = new Resistance[0];

        EditorUtility.SetDirty(pMonster);
    }
}
