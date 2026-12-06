using UnityEngine;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine.UI;

namespace MUD.Modules.ClampedContentSizeFitter.Editor
{
    [CustomEditor(typeof(ClampedContentSizeFitter))]
    [CanEditMultipleObjects]
    public class ClampedContentSizeFitterEditor : ContentSizeFitterEditor
    {
        // Base ContentSizeFitter serialized fields are named m_HorizontalFit / m_VerticalFit.
        private const string HorizontalFitProperty = "m_HorizontalFit";
        private const string VerticalFitProperty = "m_VerticalFit";

        private const string MinWidthProperty = nameof(_minWidth);
        private const string MaxWidthProperty = nameof(_maxWidth);
        private const string MinHeightProperty = nameof(_minHeight);
        private const string MaxHeightProperty = nameof(_maxHeight);

        private const float MinEnabledDefault = 0f;
        private const float MaxEnabledDefault = 100f;
        private const float ToggleWidth = 16f;
        private const float HiddenLabelWidth = 4f;

        private SerializedProperty _horizontalFit;
        private SerializedProperty _verticalFit;
        private SerializedProperty _minWidth;
        private SerializedProperty _maxWidth;
        private SerializedProperty _minHeight;
        private SerializedProperty _maxHeight;

        protected override void OnEnable()
        {
            base.OnEnable();
            _horizontalFit = serializedObject.FindProperty(HorizontalFitProperty);
            _verticalFit = serializedObject.FindProperty(VerticalFitProperty);
            _minWidth = serializedObject.FindProperty(MinWidthProperty);
            _maxWidth = serializedObject.FindProperty(MaxWidthProperty);
            _minHeight = serializedObject.FindProperty(MinHeightProperty);
            _maxHeight = serializedObject.FindProperty(MaxHeightProperty);
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            serializedObject.Update();

            if (_horizontalFit.enumValueIndex != (int)ContentSizeFitter.FitMode.Unconstrained)
            {
                ToggleFloatField(_minWidth, MinEnabledDefault, new GUIContent("Min Width"));
                ToggleFloatField(_maxWidth, MaxEnabledDefault, new GUIContent("Max Width"));
            }

            if (_verticalFit.enumValueIndex != (int)ContentSizeFitter.FitMode.Unconstrained)
            {
                ToggleFloatField(_minHeight, MinEnabledDefault, new GUIContent("Min Height"));
                ToggleFloatField(_maxHeight, MaxEnabledDefault, new GUIContent("Max Height"));
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void ToggleFloatField(SerializedProperty serializedProperty, float valueWhenEnabled, GUIContent inputLabel)
        {
            Rect position = EditorGUILayout.GetControlRect();
            GUIContent label = EditorGUI.BeginProperty(position, inputLabel, serializedProperty);

            try
            {
                Rect fieldPosition = EditorGUI.PrefixLabel(position, label);

                Rect toggleRect = fieldPosition;
                toggleRect.width = ToggleWidth;

                Rect floatFieldRect = fieldPosition;
                floatFieldRect.xMin += ToggleWidth;

                bool hasMixedValues = serializedProperty.hasMultipleDifferentValues;

                EditorGUI.showMixedValue = hasMixedValues;
                EditorGUI.BeginChangeCheck();
                bool isEnabled = !hasMixedValues && serializedProperty.floatValue >= 0f;
                isEnabled = EditorGUI.ToggleLeft(toggleRect, GUIContent.none, isEnabled);
                if (EditorGUI.EndChangeCheck())
                    serializedProperty.floatValue = isEnabled
                        ? valueWhenEnabled
                        : ClampedContentSizeFitter.DisabledSentinel;

                if (!hasMixedValues && serializedProperty.floatValue >= 0f)
                {
                    float previousLabelWidth = EditorGUIUtility.labelWidth;
                    try
                    {
                        EditorGUIUtility.labelWidth = HiddenLabelWidth;
                        EditorGUI.BeginChangeCheck();
                        float editedValue = EditorGUI.FloatField(floatFieldRect, new GUIContent(" "), serializedProperty.floatValue);
                        if (EditorGUI.EndChangeCheck() && !float.IsNaN(editedValue) && !float.IsInfinity(editedValue))
                            serializedProperty.floatValue = Mathf.Max(0f, editedValue);
                    }
                    finally
                    {
                        EditorGUIUtility.labelWidth = previousLabelWidth;
                    }
                }
            }
            finally
            {
                EditorGUI.showMixedValue = false;
                EditorGUI.EndProperty();
            }
        }
    }
}
