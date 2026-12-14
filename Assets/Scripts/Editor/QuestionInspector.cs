using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(QuestionData))]
public class QuestionInspector : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        QuestionData soQuestion = (QuestionData)target;

        SerializedProperty question = serializedObject.FindProperty("question");
        SerializedProperty answers = serializedObject.FindProperty("answers");
        SerializedProperty correctAnswerId = serializedObject.FindProperty("correctAnswerID");
        
        EditorGUILayout.PropertyField(question);
        EditorGUILayout.PropertyField(answers,true);
        EditorGUILayout.PropertyField(correctAnswerId);
    }
}