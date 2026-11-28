using UnityEngine;
using UnityEditor;

namespace AreaCapture.Editor
{
    [CustomEditor(typeof(CaptureZone))]
    public class CaptureZoneEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawZoneFields();

            var zone = (CaptureZone)target;

            EditorGUILayout.Space();

            string rotationNote = AreaCaptureExporter.GetRotationNote(zone, out MessageType rotationType);
            if (rotationNote != null)
                EditorGUILayout.HelpBox(rotationNote, rotationType);

            var settings = AreaCaptureExporter.LoadSettingsFromPrefs();
            int imageCount = AreaCaptureExporter.CountImages(zone, settings);
            EditorGUILayout.HelpBox(
                $"Export with the saved settings produces {imageCount} image(s) (tile {AreaCaptureExporter.EffectiveTilePixels(settings)} px).",
                MessageType.None);

            EditorGUILayout.Space(4);

            GUI.backgroundColor = Color.green;
            if (GUILayout.Button(new GUIContent("Quick Export (Last Settings)",
                "Exports this zone using the settings last saved in the Area Capture window."),
                GUILayout.Height(30)))
            {
                AreaCaptureExporter.ExportZones(new[] { zone }, settings, success =>
                {
                    if (success)
                        EditorUtility.DisplayDialog("Success",
                            $"Export completed!\nFiles saved to: {settings.OutputDirectory}", "OK");
                    else
                        EditorUtility.DisplayDialog("Aborted",
                            "Export was canceled or failed. Check the Console for details.", "OK");
                });
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.LabelField(
                "Uses settings from the last Area Capture window session.",
                EditorStyles.centeredGreyMiniLabel);
        }

        /// <summary>The default inspector, minus Capture Axis while Export Cubemap makes it meaningless.</summary>
        private void DrawZoneFields()
        {
            serializedObject.Update();
            bool cubemap = serializedObject.FindProperty("exportCubemap").boolValue;

            SerializedProperty property = serializedObject.GetIterator();
            for (bool enter = true; property.NextVisible(enter); enter = false)
            {
                if (cubemap && property.name == "captureAxis") continue;
                using (new EditorGUI.DisabledScope(property.name == "m_Script"))
                    EditorGUILayout.PropertyField(property, true);
                if (cubemap && property.name == "exportCubemap")
                    EditorGUILayout.HelpBox("All 6 faces are captured, so there is no Capture Axis to pick.", MessageType.Info);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
