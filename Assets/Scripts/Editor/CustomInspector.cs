using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SODemo))] //inidque a l'inspecteur de quoi il va être un inspecteur custom (de quelle SO)
public class CustomInspector : Editor
{
    public override void OnInspectorGUI()
    {
        Debug.Log(Event.current);
        
        //base.OnInspectorGUI();
        //DrawDefaultInspector();
        
        //mets a jour l'affichage des propriétés
        serializedObject.Update();
        
        SODemo sodemo = (SODemo)target;

        SerializedProperty lDemoName = serializedObject.FindProperty("demoName");

        if (string.IsNullOrWhiteSpace(lDemoName.stringValue))
            if (string.IsNullOrEmpty(lDemoName.stringValue)) 
                EditorGUILayout.PropertyField(lDemoName); //affiche élément de type serializedProperty

        serializedObject.ApplyModifiedProperties(); //Application des modifications des propriétés

    }
}
