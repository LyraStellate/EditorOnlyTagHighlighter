#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class EditorOnlyTagHighlighter : MonoBehaviour
{
    static EditorOnlyTagHighlighter(){
        EditorApplication.hierarchyWindowItemOnGUI += HighlightEditorOnlyObjects;
    }

    private static void HighlightEditorOnlyObjects(int instanceID, Rect selectionRect){
        GameObject obj = EditorUtility.InstanceIDToObject(instanceID) as GameObject;

        if (obj != null && obj.tag == "EditorOnly"){
            //背景色を設定
            Color highlightColor = new Color(1.0f, 0.5f, 0.5f, 0.1f);
            EditorGUI.DrawRect(selectionRect, highlightColor);

            //ここから下意味ないかも？

            //テキストカラーを変更して白色にする（黒背景に対応）
            GUIStyle style = new GUIStyle(EditorStyles.label);
            style.normal.textColor = new Color(1.0f, 1.0f, 1.0f, 0.5f);

            //オブジェクトの名前を描画 → 何かずれる
            //EditorGUI.LabelField(selectionRect, "    " + obj.name, style);
        }
    }
}
#endif