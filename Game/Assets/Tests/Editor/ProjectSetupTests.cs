using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Liumian.Tests
{
    public class ProjectSetupTests
    {
        [Test]
        public void BootstrapIsFirstAndLoadsWithAMainCamera()
        {
            var first = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled);
            Assert.That(first, Is.Not.Null, "No scene is enabled for builds.");
            Assert.That(first.path, Is.EqualTo("Assets/Scenes/Bootstrap.unity"));

            // A preview scene leaves the developer's open scenes and unsaved edits alone.
            var preview = EditorSceneManager.OpenPreviewScene(first.path);
            try
            {
                var roots = preview.GetRootGameObjects();
                var cameras = roots.SelectMany(root => root.GetComponentsInChildren<Camera>());
                Assert.That(cameras.Any(camera => camera.enabled && camera.CompareTag("MainCamera")), Is.True);

                foreach (var root in roots)
                foreach (var child in root.GetComponentsInChildren<Transform>(true))
                {
                    Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject),
                        Is.Zero, $"Missing script on {child.name}");
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        [Test]
        public void DefaultAndActiveQualityUseUrp()
        {
            Assert.That(GraphicsSettings.defaultRenderPipeline, Is.InstanceOf<UniversalRenderPipelineAsset>());
            var active = QualitySettings.renderPipeline ?? GraphicsSettings.defaultRenderPipeline;
            Assert.That(active, Is.InstanceOf<UniversalRenderPipelineAsset>());
        }
    }
}
