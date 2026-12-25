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

        const float ShadowRange = 55;
        const string PostProcessing = "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset";

        [InitializeOnLoadMethod]
        static void OnLoad() => EditorApplication.delayCall += Prepare;

        // Applied on every load, because older checkouts already have the asset without these values.
        static void Tune(UniversalRenderPipelineAsset pipeline)
        {
            if (pipeline.shadowDistance == ShadowRange && pipeline.msaaSampleCount == 4 && pipeline.shadowCascadeCount == 4 && pipeline.supportsHDR) return;
            pipeline.shadowDistance = ShadowRange;
            pipeline.supportsHDR = true;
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
        // Bloom and colour grading need the shared shaders, soft contact shadows need their feature.
        static void Dress(UniversalRendererData renderer)
        {
            if (!renderer) return;
            if (!renderer.postProcessData)
            {
                renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(PostProcessing);
                EditorUtility.SetDirty(renderer);
            }
            foreach (var feature in renderer.rendererFeatures)
                if (feature is ScreenSpaceAmbientOcclusion) return;
            var occlusion = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
            occlusion.name = "ScreenSpaceAmbientOcclusion";
            AssetDatabase.AddObjectToAsset(occlusion, renderer);
            var settings = new SerializedObject(occlusion);
            SetNumber(settings, "m_Settings.Intensity", 1.1f);
            SetNumber(settings, "m_Settings.Radius", .3f);
            SetNumber(settings, "m_Settings.DirectLightingStrength", .3f);
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(occlusion, out string _, out long id);
            var data = new SerializedObject(renderer);
            var list = data.FindProperty("m_RendererFeatures");
            var map = data.FindProperty("m_RendererFeatureMap");
            if (list == null || map == null) return;
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = occlusion;
            map.arraySize++;
            map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id;
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
        }
        static void SetNumber(SerializedObject data, string field, float value)
        {
            var property = data.FindProperty(field);
            if (property != null) property.floatValue = value;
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
            Dress(AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/PipelineRenderer.asset"));
            // Colours, bloom and lamps are balanced for linear light. Unity reimports textures once.
            // Saves live in a folder named after the company and the product, so only the version changes here.
            if (PlayerSettings.bundleVersion != Farm.GameVersion) PlayerSettings.bundleVersion = Farm.GameVersion;
            if (PlayerSettings.colorSpace != ColorSpace.Linear) PlayerSettings.colorSpace = ColorSpace.Linear;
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
