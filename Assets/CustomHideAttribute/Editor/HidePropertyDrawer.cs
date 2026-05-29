using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace CustomAttributes
{
    [CustomPropertyDrawer(typeof(HideIfFalse))]
    public class HidePropertyDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            HideIfFalse hideIfAttribute = (HideIfFalse)attribute;
            if (GetConditionalAttributeResult(hideIfAttribute, property))
            {
                return EditorGUI.GetPropertyHeight(property, label);
            }
            else
            {
                return -EditorGUIUtility.standardVerticalSpacing;
            }
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            HideIfFalse hideIfAttribute = (HideIfFalse)attribute;

            if (GetConditionalAttributeResult(hideIfAttribute, property))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        bool GetConditionalAttributeResult(HideIfFalse attribute, SerializedProperty property)
        {
            bool enabled = true;

            if (property.serializedObject == null || property.serializedObject.targetObject == null)
            {
                return true;
            }

            string[] boolPropertyPathArray = property.propertyPath.Split('.');
            boolPropertyPathArray[boolPropertyPathArray.Length - 1] = attribute.boolProperty;
            string boolPropertyPath = string.Join(".", boolPropertyPathArray);

            SerializedProperty propertyValue = property.serializedObject.FindProperty(boolPropertyPath);

            if (propertyValue != null)
            {
                enabled = propertyValue.boolValue;
            }
            else
            {
                Debug.LogWarning("Conditional Attribute not found");
            }

            return enabled;
        }
    }
}
