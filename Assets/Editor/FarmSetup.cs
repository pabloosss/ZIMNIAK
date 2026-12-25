using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Potato.Editor
{
    // Use Unity's own editor factories so package references match the installed URP.
    public static class FarmSetup
    {
        const string ScenePath = "Assets/Scenes/Farma.unity";

        [InitializeOnLoadMethod]
        static void OnLoad() => EditorApplication.delayCall += Prepare;

        // Applied on every load, because older checkouts already have the asset without these values.
        static void Tune(UniversalRenderPipelineAsset pipeline)
        {
            if (pipeline.shadowDistance == 34 && pipeline.msaaSampleCount == 4 && pipeline.shadowCascadeCount == 4) return;
            pipeline.shadowDistance = 34;
            pipeline.shadowCascadeCount = 4;
            pipeline.msaaSampleCount = 4;
            // These options have no public setter. Skip any that a URP update renames.
            var data = new SerializedObject(pipeline);
            Set(data, "m_SoftShadowsSupported", 1);
            Set(data, "m_MainLightShadowmapResolution", 4096);
            Set(data, "m_AdditionalLightsPerObjectLimit", 8);
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
        }
        static void Set(SerializedObject data, string field, int value)
        {
            var property = data.FindProperty(field);
            if (property == null) return;
            if (property.propertyType == SerializedPropertyType.Boolean) property.boolValue = value != 0;
            else property.intValue = value;
        }

        [MenuItem("Potato Empire/Przygotuj projekt")]
        public static void Prepare()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Pipeline.asset");
            if (!pipeline)
            {
                var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/PipelineRenderer.asset");
                if (!renderer)
                {
                    renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(renderer, "Assets/PipelineRenderer.asset");
                }
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, "Assets/Pipeline.asset");
            }
            Tune(pipeline);
            if (GraphicsSettings.defaultRenderPipeline != pipeline)
                GraphicsSettings.defaultRenderPipeline = pipeline;
            if (QualitySettings.renderPipeline != pipeline)
                QualitySettings.renderPipeline = pipeline;
            AssetDatabase.SaveAssets();
            var active = SceneManager.GetActiveScene();
            if (active.isLoaded && !active.isDirty && string.IsNullOrEmpty(active.path) && SceneManager.sceneCount == 1)
                EditorSceneManager.OpenScene(ScenePath);
        }
    }
}
