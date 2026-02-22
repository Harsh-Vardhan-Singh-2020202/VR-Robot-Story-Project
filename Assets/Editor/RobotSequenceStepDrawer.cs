using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(RobotSequenceStep))]
public class RobotSequenceStepDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        // Draw foldout
        position.height = EditorGUIUtility.singleLineHeight;
        property.isExpanded = EditorGUI.Foldout(position, property.isExpanded, label, true);

        if (!property.isExpanded)
        {
            EditorGUI.EndProperty();
            return;
        }

        EditorGUI.indentLevel++;

        // Grab properties
        var descriptionProp = property.FindPropertyRelative("description");
        var stepTypeProp = property.FindPropertyRelative("stepType");
        var targetProp = property.FindPropertyRelative("target");
        var movementDurationProp = property.FindPropertyRelative("movementDuration");
        var animationProp = property.FindPropertyRelative("animation");
        var durationProp = property.FindPropertyRelative("animationDuration");
        var audioClipProp = property.FindPropertyRelative("audioClip");
        var repeatAudioProp = property.FindPropertyRelative("repeatAudio");

        position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

        // Description (TextArea)
        if (descriptionProp != null)
        {
            float descriptionHeight = EditorGUI.GetPropertyHeight(descriptionProp);
            position.height = descriptionHeight;
            EditorGUI.PropertyField(position, descriptionProp);
            position.y += descriptionHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        // StepType
        position.height = EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(position, stepTypeProp);
        position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

        // Audio Clip (always shown)
        if (audioClipProp != null)
        {
            EditorGUI.PropertyField(position, audioClipProp);
            position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            // Repeat Audio checkbox (only show if audio clip is assigned)
            if (repeatAudioProp != null && audioClipProp.objectReferenceValue != null)
            {
                EditorGUI.PropertyField(position, repeatAudioProp, new GUIContent("Repeat Audio"));
                position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            }
        }

        // Conditional fields
        RobotSequenceStep.StepType stepType =
            (RobotSequenceStep.StepType)stepTypeProp.enumValueIndex;

        if (stepType == RobotSequenceStep.StepType.Movement)
        {
            EditorGUI.PropertyField(position, targetProp);
            position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(position, movementDurationProp);
        }
        else if (stepType == RobotSequenceStep.StepType.Animation)
        {
            EditorGUI.PropertyField(position, animationProp);
            position.y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            EditorGUI.PropertyField(position, durationProp);
        }
        else if (stepType == RobotSequenceStep.StepType.Pause)
        {
            var pauseMessageProp = property.FindPropertyRelative("pauseMessage");
            if (pauseMessageProp != null)
            {
                float messageHeight = EditorGUI.GetPropertyHeight(pauseMessageProp);
                position.height = messageHeight;
                EditorGUI.PropertyField(position, pauseMessageProp);
                position.y += messageHeight + EditorGUIUtility.standardVerticalSpacing;
            }

            var timelinesToPauseProp = property.FindPropertyRelative("timelinesToPause");
            if (timelinesToPauseProp != null)
            {
                float listHeight = EditorGUI.GetPropertyHeight(timelinesToPauseProp);
                position.height = listHeight;
                EditorGUI.PropertyField(position, timelinesToPauseProp, true);
            }
        }

        EditorGUI.indentLevel--;
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (!property.isExpanded)
            return EditorGUIUtility.singleLineHeight;

        var descriptionProp = property.FindPropertyRelative("description");
        var stepTypeProp = property.FindPropertyRelative("stepType");
        var audioClipProp = property.FindPropertyRelative("audioClip");

        RobotSequenceStep.StepType stepType =
            (RobotSequenceStep.StepType)stepTypeProp.enumValueIndex;

        float height = EditorGUIUtility.singleLineHeight; // Foldout

        // Description
        if (descriptionProp != null)
            height += EditorGUI.GetPropertyHeight(descriptionProp) + EditorGUIUtility.standardVerticalSpacing;

        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing; // StepType

        // AudioClip
        if (audioClipProp != null)
        {
            height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            // Add height for repeat checkbox if audio clip is assigned
            if (audioClipProp.objectReferenceValue != null)
                height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        }

        if (stepType == RobotSequenceStep.StepType.Movement)
        {
            height += 2 * (EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing);
        }
        else if (stepType == RobotSequenceStep.StepType.Animation)
        {
            height += 2 * (EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing);
        }
        else if (stepType == RobotSequenceStep.StepType.Pause)
        {
            var pauseMessageProp = property.FindPropertyRelative("pauseMessage");
            if (pauseMessageProp != null)
                height += EditorGUI.GetPropertyHeight(pauseMessageProp) + EditorGUIUtility.standardVerticalSpacing;

            var timelinesToPauseProp = property.FindPropertyRelative("timelinesToPause");
            if (timelinesToPauseProp != null)
                height += EditorGUI.GetPropertyHeight(timelinesToPauseProp, true) + EditorGUIUtility.standardVerticalSpacing;
        }

        return height;
    }
}