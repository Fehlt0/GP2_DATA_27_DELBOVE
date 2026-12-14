using System.Collections.Generic;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;

public class MonsterListWindow : EditorWindow
{

    const string MONSTER_FOLDER_PATH = "Assets/Cours/SOs";

    private List<Monster> _Monsters = new List<Monster>();
    private Monster _Selected;
    private Editor _SelectedEditor;
    
    [MenuItem("Tools/Monster List")]
    static void Open()
    {
        GetWindow<MonsterListWindow>("Monsters");
    }

    private void OnEnable()
    {
        Reload();
    }

    private void OnDisable()
    {
        if (_SelectedEditor != null)
        {
            DestroyImmediate(_SelectedEditor);
        }
    }

    private void OnProjectChange()
    {
        Reload();
    }

    private void Reload()
    {
        _Monsters.Clear();
        foreach (string lGUID in AssetDatabase.FindAssets("t:Monster"))
        {
            Monster lMonster = AssetDatabase.LoadAssetAtPath<Monster>(AssetDatabase.GUIDToAssetPath(lGUID));

            if (lMonster != null) _Monsters.Add(lMonster);
            
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("Mes monstres");

        foreach (Monster lMonster in _Monsters)
        {
            string label = string.IsNullOrWhiteSpace(lMonster.name) ? "(Sans nom)" + lMonster.name : lMonster.name;
            bool isSelected = lMonster == _Selected;
            bool clicker = GUILayout.Toggle(isSelected, label, "Button");
            if (clicker && isSelected)
            {
                SelectMonster(lMonster);
            }
            
            EditorGUILayout.LabelField(lMonster.name);
        }
    }

    private void SelectMonster(Monster lMonster)
    {
        Editor.CreateCachedEditor(lMonster,null, ref _SelectedEditor);
    }
}