/*****************************************************************************
// File Name : InheritanceFieldSortInspector.cs
// Author : Arcadia Koederitz
// Creation Date : 12/6/2026
// Last Modified : 12/6/2026
//
// Brief Description : MonoBehaviour custom inspector that automatically sorts fields by the class they come from.
*****************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.Properties;
using UnityEditor;
using UnityEngine;

namespace AriUtils.Editor
{
    //[CustomEditor(typeof(MonoBehaviour), true)]
    public class InheritanceFieldSortInspector : UnityEditor.Editor
    {
        /// <summary>
        /// Groups SerialziedProperties by the specific class they come from.
        /// </summary>
        private struct PropertyGroup
        {
            public string displayName;
            public bool isExpanded;
            public SerializedProperty[] properties;

            public PropertyGroup(string displayName, SerializedProperty[] properties)
            {
                this.displayName = displayName;
                this.properties = properties;
                isExpanded = true;
            }
            
        }

        private PropertyGroup[] classProps;

        public override void OnInspectorGUI()
        {
            //base.OnInspectorGUI();

            MonoBehaviour mb = target as MonoBehaviour;
            
            serializedObject.Update();
            EditorUtils.DrawScriptField(mb);

            if (classProps == null)
            {
                classProps = GetClassProperties(mb.GetType(), serializedObject);
            }

            SerializedProperty iterator = serializedObject.GetIterator();

            // Use the acquired string variable names to display all properties in relevant dropdown groups.
            for(int i = 0; i < classProps.Length; i++)
            {
                if (i != 0)
                {
                    EditorGUILayout.Space();
                }
                classProps[i].isExpanded = EditorGUILayout.Foldout(classProps[i].isExpanded, classProps[i].displayName);
                if (classProps[i].isExpanded)
                {
                    EditorGUI.indentLevel++;
                    foreach (var prop in classProps[i].properties)
                    {
                        EditorGUILayout.PropertyField(prop);
                    }
                    EditorGUI.indentLevel--;
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// Gets all the field names of variables from a certain type, sorted by the type the variable came from.
        /// </summary>
        /// <param name="startingType"></param>
        /// <returns></returns>
        private static PropertyGroup[] GetClassProperties(Type startingType, SerializedObject serializedObj)
        {
            List<PropertyGroup> groups = new();
            Type currentType = startingType;
            while(currentType != typeof(MonoBehaviour))
            {
                List<SerializedProperty> properties = new();
                // Gets all of the variables from the current class type.
                FieldInfo[] scriptMembers = currentType.GetFields(BindingFlags.Public | BindingFlags.NonPublic |
                    BindingFlags.Instance | BindingFlags.IgnoreCase);
                foreach (FieldInfo field in scriptMembers)
                {
                    if (field.CustomAttributes.Any(x => x.AttributeType == typeof(SerializeField)
                    || x.AttributeType == typeof(SerializeReference)))
                    {
                        properties.Add(serializedObj.FindProperty(field.Name));
                    }
                }
                groups.Add(new PropertyGroup(ObjectNames.NicifyVariableName(TypeUtility.GetTypeDisplayName(currentType)), 
                    properties.ToArray()));
                currentType = currentType.BaseType;
            }
            // Reverse the order of the variable container structs as they should be drawn in class hierarchy order.
            groups.Reverse(); 

            return groups.ToArray();
        }
    }
}
