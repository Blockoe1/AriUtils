/*****************************************************************************
// File Name : DisplayInlineAttributeDrawer.cs
// Author : Arcadia Koederitz
// Creation Date : 12/27/2026
// Last Modified : 12/27/2026
//
// Brief Description : 
*****************************************************************************/
using AriUtils.Editor;
using UnityEditor;
using UnityEngine;

namespace AriUtils.CustomAttributes.Editor
{
    [CustomPropertyDrawer(typeof(DisplayInlineAttribute))]
    public class DisplayInlineAttributeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            // Calculate the starting y position for the child fields.
            float yOffset = position.y;

            void DrawProperty(SerializedProperty property)
            {
                EditorUtils.DrawPropertySequential(property, position, ref yOffset);
            }

            EditorUtils.LoopForProperties(DrawProperty, property);
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            // Remove the extra height automatically allocated for a class foldout.
            return EditorUtils.GetNestedTotalHeight(property) - EditorGUIUtility.standardVerticalSpacing;
        }
    }
}
