using MidwifeClinic.Clinical;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MidwifeClinic.EditorTools
{
    public static class MidwifeClinicSceneBuilder
    {
        private const string ScenePath = "Assets/MidwifeClinicDemo.unity";

        [MenuItem("Tools/Midwife Clinic/Create Demo Scene")]
        public static void CreateDemoScene()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Midwife Clinic", "Once Play modunu kapat, sonra demo sahneyi olustur.", "Tamam");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "MidwifeClinicDemo";

            GameObject bootstrap = new GameObject("Runtime Bootstrapper");
            bootstrap.AddComponent<RuntimeClinicBootstrapper>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Midwife Clinic", "Demo sahne hazir. Play'e basinca klinik otomatik kurulacak.", "Tamam");
        }

        [MenuItem("Tools/Midwife Clinic/Prepare iOS Build Settings")]
        public static void PrepareIosBuildSettings()
        {
            EnsureDemoSceneInBuildSettings();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
            PlayerSettings.companyName = "Furkan Nacakci";
            PlayerSettings.productName = "Begum Midwife Clinic";
            PlayerSettings.bundleVersion = "0.1";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.furkannacakci.begummidwifeclinic");
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.iOS.targetOSVersionString = "13.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Midwife Clinic", "iOS build ayarlari hazir. Bundle ID: com.furkannacakci.begummidwifeclinic", "Tamam");
        }

        [MenuItem("Tools/Midwife Clinic/Build iOS Xcode Project")]
        public static void BuildIosXcodeProject()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Midwife Clinic", "Once Play modunu kapat, sonra iOS build al.", "Tamam");
                return;
            }

            PrepareIosBuildSettings();
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Builds/iOS");
            Directory.CreateDirectory(outputPath);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
            {
                EditorUtility.DisplayDialog("Midwife Clinic", $"iOS Xcode projesi hazir:\n{outputPath}", "Tamam");
            }
            else
            {
                EditorUtility.DisplayDialog("Midwife Clinic", $"iOS build basarisiz: {summary.result}", "Tamam");
            }
        }

        private static void EnsureDemoSceneInBuildSettings()
        {
            if (!File.Exists(ScenePath))
            {
                CreateDemoScene();
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }
    }
}
