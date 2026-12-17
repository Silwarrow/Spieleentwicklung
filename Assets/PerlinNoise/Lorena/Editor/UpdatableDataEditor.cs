using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(LS_UpdatableData), true)] //mann muss true angeben damit auch für kinder klassen funktioniert
public class UpdatableDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        LS_UpdatableData data = (LS_UpdatableData)target;  //link zu klasse

        if (GUILayout.Button("Update"))
        {
            data.NotifyOfUpdatedValues(); //aufruf der methode
            EditorUtility.SetDirty(target); //notify that smth has changed
        }
    }
}
