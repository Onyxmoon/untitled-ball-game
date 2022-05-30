using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class BehaviourTreeInspectorView : VisualElement
{
    public new class UxmlFactory : UxmlFactory<BehaviourTreeInspectorView, VisualElement.UxmlTraits> { }

    private Editor editor;
    public void UpdateSelection(BehaviourTreeEditorNodeView nodeView)
    {
        Clear();
        Object.DestroyImmediate(editor);
        editor = Editor.CreateEditor(nodeView.node);
        var container = new IMGUIContainer(delegate
        {
            if (editor.target)
            {
                editor.OnInspectorGUI();
            }
        });
        Add(container);
    }
}
