/*****************************************************************************
// File Name : EditorUtils.cs
// Author : Arcadia Koederitz
// Creation Date : 10/04/2026
// Last Modified : 10/04/2026
//
// Brief Description : Set of common editor utility functions.
*****************************************************************************/
using System;
using UnityEditor;
using UnityEngine;

namespace AriUtils.Editor
{
    public static class EditorUtils
    {
        /// <summary>
        /// Checks if two types are the same or if they are subclasses of each other.
        /// </summary>
        /// <param name="t1"></param>
        /// <param name="t2"></param>
        /// <returns></returns>
        public static bool IsClassOrSubclass(Type t1, Type t2)
        {
            return t1 == t2 || t1.IsSubclassOf(t2) || t2.IsSubclassOf(t1);
        }

        /// <summary>
        /// Draws the default script field that is shown by default in inspectors.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="monoBehavObj"></param>
        public static void DrawScriptField<T>(T monoBehavObj) where T : MonoBehaviour
        {
            GUI.enabled = false;
            EditorGUILayout.ObjectField("Script", MonoScript.FromMonoBehaviour(monoBehavObj), typeof(T), false);
            GUI.enabled = true;
        }

        /// <summary>
        /// Loops through the child properties in a given SerializedProperty and calls a propertyFunc on 
        /// copies of the property.
        /// </summary>
        /// <param name="propertyFunc">The function to call on copies of the base property's children.</param>
        /// <param name="baseProperty">The base property to run the function on the children of.</param>
        public static void LoopForProperties(Action<SerializedProperty> propertyFunc, SerializedProperty baseProperty)
        {
            // Copy the property so that the original property iterator is not affected.
            SerializedProperty copy = baseProperty.Copy();
            SerializedProperty end = copy.GetEndProperty();

            // Tracks if the loop should enter child properties. Only need to enter children the first loop, as
            // further children will be drawn automatically.
            bool enterChildren = true;
            // Loop over all the properties in the copy until we hit the end property.
            while (copy.NextVisible(enterChildren) && !SerializedProperty.EqualContents(copy, end))
            {
                //Skip the default m_Script property
                if (copy.name.Equals("m_Script", StringComparison.Ordinal))
                {
                    enterChildren = false;
                    continue;
                }

                propertyFunc(copy);

                enterChildren = false;
            }
        }

        /// <summary>
        /// Draws a property field within a given rect and increments an offset so the next property 
        /// is placed beneath this one.
        /// </summary>
        /// <param name="property">The property to draw.</param>
        /// <param name="fullRect">The full rect to draw all the properties at.</param>
        /// <param name="yOffset">The current yOffset of this property.</param>
        public static void DrawPropertySequential(in SerializedProperty property, in Rect fullRect, ref float yOffset)
        {
            float childHeight = EditorGUI.GetPropertyHeight(property, true);
            Rect childRect = new Rect(fullRect.x, yOffset, fullRect.width, childHeight);

            // Draw the child property field.
            EditorGUI.PropertyField(childRect, property, true);

            // Move to the next property.
            yOffset += childHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Draws a property field within a given rect and increments an offset so the next property 
        /// is placed beneath this one.
        /// </summary>
        /// <param name="property">The property to draw.</param>
        /// <param name="fullRect">The full rect to draw all the properties at.</param>
        /// <param name="yOffset">The current yOffset of this property.</param>
        /// <param name="label">The label to display on the property.</param>
        public static void DrawPropertySequential(in SerializedProperty property, in Rect fullRect, ref float yOffset, in GUIContent label)
        {
            float childHeight = EditorGUI.GetPropertyHeight(property, true);
            Rect childRect = new Rect(fullRect.x, yOffset, fullRect.width, childHeight);

            // Draw the child property field.
            EditorGUI.PropertyField(childRect, property, label, true);

            // Move to the next property.
            yOffset += childHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        /// <summary>
        /// Gets the total height of all the properties stored within a given property.
        /// </summary>
        /// <param name="property">The property to get the total height of.</param>
        /// <returns></returns>
        public static float GetNestedTotalHeight(SerializedProperty property)
        {
            float height = 0;

            void IncreaseHeight(SerializedProperty ppt)
            {
                height += EditorGUI.GetPropertyHeight(ppt, true) + EditorGUIUtility.standardVerticalSpacing;
            }

            EditorUtils.LoopForProperties(IncreaseHeight, property);
            return height;
        }
    }
}
