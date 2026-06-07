using System.Collections.Generic;
using MidwifeClinic.Input;
using MidwifeClinic.Interaction;
using MidwifeClinic.Player;
using MidwifeClinic.UI;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MidwifeClinic.Clinical
{
    public sealed class RuntimeClinicBootstrapper : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;

        private enum DoorSide
        {
            South,
            North,
            East,
            West
        }

        private readonly struct ModelLocalPreset
        {
            public readonly Vector3 Position;
            public readonly Vector3 Rotation;
            public readonly Vector3 Scale;

            public ModelLocalPreset(Vector3 position, Vector3 rotation, Vector3 scale)
            {
                Position = position;
                Rotation = rotation;
                Scale = scale;
            }
        }

        private const string BegumModelPath = "Assets/Art/Characters/Begum/Meshy_AI_standing_in_A_pose_a_biped_Animation_Walking_withSkin.fbx";
        private const string BegumAnimatorPath = "Assets/Art/Characters/Begum/BegumRuntime.controller";
        private const string BegumMaterialPath = "Assets/Art/Characters/Begum/BegumRuntime.mat";
        private const string BegumBaseTexturePath = "Assets/Art/Characters/Begum/Meshy_AI_standing_in_A_pose_a_biped_texture_0.png";
        private const string BegumNormalTexturePath = "Assets/Art/Characters/Begum/Meshy_AI_standing_in_A_pose_a_biped_texture_0_normal.png";
        private const string BegumMetallicTexturePath = "Assets/Art/Characters/Begum/Meshy_AI_standing_in_A_pose_a_biped_texture_0_metallic.png";
        private const string PunchAnimationPath = "Assets/Art/Animations/Combat/X Bot@Punching.fbx";
        private const string KickAnimationPath = "Assets/Art/Animations/Combat/X Bot@Kicking.fbx";
        private const string RightTurnAnimationPath = "Assets/Art/Animations/Locomotion/X Bot@Right Turn.fbx";
        private const string LeftTurnAnimationPath = "Assets/Art/Animations/Locomotion/X Bot@Left Turn.fbx";
        private const string FurkanModelPath = "Assets/Art/Characters/Furkan/Meshy_AI_Create_chibi_style_wi_biped_Animation_Walking_withSkin.fbx";
        private const string FurkanAnimatorPath = "Assets/Art/Characters/Furkan/FurkanRuntime.controller";
        private const string FurkanMaterialPath = "Assets/Art/Characters/Furkan/FurkanRuntime.mat";
        private const string FurkanBaseTexturePath = "Assets/Art/Characters/Furkan/Meshy_AI_Create_chibi_style_wi_biped_texture_0.png";
        private const string FurkanNormalTexturePath = "Assets/Art/Characters/Furkan/Meshy_AI_Create_chibi_style_wi_biped_texture_0_normal.png";
        private const string FurkanMetallicTexturePath = "Assets/Art/Characters/Furkan/Meshy_AI_Create_chibi_style_wi_biped_texture_0_metallic.png";
        private const string DeliveryPatientModelPath = "Assets/Art/Characters/Patients/Delivery/Meshy_AI_pregnant_girl_standin_biped_Animation_Walking_withSkin.fbx";
        private const string DeliveryPatientAnimatorPath = "Assets/Art/Characters/Patients/Delivery/DeliveryPatientRuntime.controller";
        private const string DeliveryPatientMaterialPath = "Assets/Art/Characters/Patients/Delivery/DeliveryPatientRuntime.mat";
        private const string DeliveryPatientBaseTexturePath = "Assets/Art/Characters/Patients/Delivery/Meshy_AI_pregnant_girl_standin_biped_texture_0.png";
        private const string DeliveryPatientNormalTexturePath = "Assets/Art/Characters/Patients/Delivery/Meshy_AI_pregnant_girl_standin_biped_texture_0_normal.png";
        private const string DeliveryPatientMetallicTexturePath = "Assets/Art/Characters/Patients/Delivery/Meshy_AI_pregnant_girl_standin_biped_texture_0_metallic.png";
        private const string ReceptionDeskModelPath = "Assets/Art/Props/ReceptionDesk/Meshy_AI_Chibi_hospital_recept_0503162706_texture.fbx";
        private const string ReceptionDeskMaterialPath = "Assets/Art/Props/ReceptionDesk/ReceptionDeskRuntime.mat";
        private const string ReceptionDeskBaseTexturePath = "Assets/Art/Props/ReceptionDesk/Meshy_AI_Chibi_hospital_recept_0503162706_texture.png";
        private const string ReceptionDeskNormalTexturePath = "Assets/Art/Props/ReceptionDesk/Meshy_AI_Chibi_hospital_recept_0503162706_texture_normal.png";
        private const string ReceptionDeskMetallicTexturePath = "Assets/Art/Props/ReceptionDesk/Meshy_AI_Chibi_hospital_recept_0503162706_texture_metallic.png";
        private const string ClinicPropRoot = "Assets/Art/Props/ClinicFurniture/";
        private const string MedicalChairModelPath = ClinicPropRoot + "Meshy_AI_Single_stylized_medic_0503184031_texture.fbx";
        private const string MedicalChairMaterialPath = ClinicPropRoot + "MedicalChairRuntime.mat";
        private const string MedicalChairTexturePath = ClinicPropRoot + "Meshy_AI_Single_stylized_medic_0503184031_texture.png";
        private const string MedicalChairNormalPath = ClinicPropRoot + "Meshy_AI_Single_stylized_medic_0503184031_texture_normal.png";
        private const string MedicalChairMetallicPath = ClinicPropRoot + "Meshy_AI_Single_stylized_medic_0503184031_texture_metallic.png";
        private const string StretcherModelPath = ClinicPropRoot + "Meshy_AI_Stylized_hospital_str_0503181152_texture.fbx";
        private const string StretcherMaterialPath = ClinicPropRoot + "StretcherRuntime.mat";
        private const string StretcherTexturePath = ClinicPropRoot + "Meshy_AI_Stylized_hospital_str_0503181152_texture.png";
        private const string StretcherNormalPath = ClinicPropRoot + "Meshy_AI_Stylized_hospital_str_0503181152_texture_normal.png";
        private const string StretcherMetallicPath = ClinicPropRoot + "Meshy_AI_Stylized_hospital_str_0503181152_texture_metallic.png";
        private const string WaitingSeatModelPath = ClinicPropRoot + "Meshy_AI_Stylized_3_seater_hos_0503181735_texture.fbx";
        private const string WaitingSeatMaterialPath = ClinicPropRoot + "WaitingSeatRuntime.mat";
        private const string WaitingSeatTexturePath = ClinicPropRoot + "Meshy_AI_Stylized_3_seater_hos_0503181735_texture.png";
        private const string WaitingSeatNormalPath = ClinicPropRoot + "Meshy_AI_Stylized_3_seater_hos_0503181735_texture_normal.png";
        private const string WaitingSeatMetallicPath = ClinicPropRoot + "Meshy_AI_Stylized_3_seater_hos_0503181735_texture_metallic.png";
        private const string UltrasoundModelPath = ClinicPropRoot + "Meshy_AI_Stylized_ultrasound_m_0503180544_texture.fbx";
        private const string UltrasoundMaterialPath = ClinicPropRoot + "UltrasoundRuntime.mat";
        private const string UltrasoundTexturePath = ClinicPropRoot + "Meshy_AI_Stylized_ultrasound_m_0503180544_texture.png";
        private const string UltrasoundNormalPath = ClinicPropRoot + "Meshy_AI_Stylized_ultrasound_m_0503180544_texture_normal.png";
        private const string UltrasoundMetallicPath = ClinicPropRoot + "Meshy_AI_Stylized_ultrasound_m_0503180544_texture_metallic.png";
        private const string CoffeeTableModelPath = ClinicPropRoot + "Meshy_AI_Small_stylized_coffee_0503200924_texture.fbx";
        private const string CoffeeTableMaterialPath = ClinicPropRoot + "CoffeeTableRuntime.mat";
        private const string CoffeeTableTexturePath = ClinicPropRoot + "Meshy_AI_Small_stylized_coffee_0503200924_texture.png";
        private const string CoffeeTableNormalPath = ClinicPropRoot + "Meshy_AI_Small_stylized_coffee_0503200924_texture_normal.png";
        private const string CoffeeTableMetallicPath = ClinicPropRoot + "Meshy_AI_Small_stylized_coffee_0503200924_texture_metallic.png";
        private const string RoomDoorModelPath = ClinicPropRoot + "Meshy_AI_Stylized_3D_hospital__0503205449_texture.fbx";
        private const string RoomDoorMaterialPath = ClinicPropRoot + "RoomDoorRuntime.mat";
        private const string RoomDoorTexturePath = ClinicPropRoot + "Meshy_AI_Stylized_3D_hospital__0503205449_texture.png";
        private const string RoomDoorNormalPath = ClinicPropRoot + "Meshy_AI_Stylized_3D_hospital__0503205449_texture_normal.png";
        private const string RoomDoorMetallicPath = ClinicPropRoot + "Meshy_AI_Stylized_3D_hospital__0503205449_texture_metallic.png";
        private const string ExteriorWallTexturePath = ClinicPropRoot + "hastanenin duvarları içinMeshy_AI_9b42f94b6149824bb49618ae357d012133898061620ec60baa8bd4d515b51405.png";
        private const string InteriorWallTexturePath = ClinicPropRoot + "odanın içi için duvar için texture Meshy_AI_4f536a2078d8d6369ce92876427694f1e7013b09040062ffdba9965941c26e36.png";
        private const string EntranceDoorModelPath = ClinicPropRoot + "Meshy_AI_Stylized_automatic_ho_0503203901_texture.fbx";
        private const string EntranceDoorMaterialPath = ClinicPropRoot + "EntranceDoorRuntime.mat";
        private const string EntranceDoorTexturePath = ClinicPropRoot + "Meshy_AI_Stylized_automatic_ho_0503203901_texture.png";
        private const string EntranceDoorNormalPath = ClinicPropRoot + "Meshy_AI_Stylized_automatic_ho_0503203901_texture_normal.png";
        private const string EntranceDoorMetallicPath = ClinicPropRoot + "Meshy_AI_Stylized_automatic_ho_0503203901_texture_metallic.png";
        private static readonly ModelLocalPreset StretcherPreset = new(
            new Vector3(-0.12f, -0.18f, 0f),
            new Vector3(-91.253f, -180f, 0f),
            new Vector3(60.18831f, 72.98062f, 46.07964f));
        private static readonly ModelLocalPreset MedicalChairPreset = new(
            new Vector3(0.445f, -0.037f, -0.005f),
            new Vector3(-80.541f, -225.615f, 136.334f),
            new Vector3(49.67041f, 50.44455f, 77.83934f));
        private static readonly ModelLocalPreset WaitingSeatPreset = new(
            new Vector3(0.19985f, 0.00028777f, 1.41f),
            new Vector3(-91.29f, -16.754f, 22.832f),
            new Vector3(120.7136f, 112.6751f, 109.5142f));
        private static readonly ModelLocalPreset CoffeeTablePreset = new(
            new Vector3(-2.74f, 0.08f, -1.55f),
            new Vector3(-87.026f, 0f, 0f),
            new Vector3(98.08657f, 100.6541f, 59.33094f));
        private static readonly ModelLocalPreset RoomDoorPreset = new(
            new Vector3(0.71595f, 0.00046382f, 0.00031604f),
            new Vector3(-90f, 0f, 0f),
            new Vector3(198.2791f, 40.26046f, 166.8431f));

        private void Start()
        {
            if (buildOnStart)
            {
                BuildDemo();
            }
        }

        public void BuildDemo()
        {
            if (GameObject.Find("Begum_Player") != null)
            {
                return;
            }

            CaseCatalog catalog = ScriptableObject.CreateInstance<CaseCatalog>();
            catalog.ReplaceAll(CreateCases());

            CreateFloorAndShell();
            FpsPlayerController player = CreatePlayer(out Camera fpsCamera, out Camera thirdPersonCamera, out Camera dialogueCamera);
            ClinicHUD hud = CreateHud();
            DialoguePanel dialogue = CreateDialoguePanel();
            CreateEventSystem();

            GameObject systems = new GameObject("Clinic Systems");
            PatientQueueManager queue = systems.AddComponent<PatientQueueManager>();
            ClinicRoomRegistry registry = systems.AddComponent<ClinicRoomRegistry>();
            GameModeController mode = systems.AddComponent<GameModeController>();
            ClinicProgression progression = systems.AddComponent<ClinicProgression>();
            FurkanVisitController furkanVisits = systems.AddComponent<FurkanVisitController>();

            SetPrivate(progression, "hud", hud);
            SetPrivate(mode, "fpsCamera", fpsCamera);
            SetPrivate(mode, "thirdPersonCamera", thirdPersonCamera);
            SetPrivate(mode, "dialogueCamera", dialogueCamera);
            SetPrivate(mode, "playerController", player);
            Transform begumVisual = CreateBegumVisual(player.transform);
            mode.SetPlayerVisual(begumVisual);
            player.SetMovementAnimator(begumVisual.GetComponentInChildren<Animator>(true));

            Patient prefab = CreatePatientPrefab();
            GameObject deliveryPatientPrototype = CreateDeliveryPatientPrototype();
            if (deliveryPatientPrototype != null)
            {
                SetPrivate(prefab, "deliveryModelPrefab", deliveryPatientPrototype);
            }
            Transform spawn = Marker("Hospital Entrance Spawn", new Vector3(0f, 0f, -15.2f));
            List<Transform> queuePoints = CreateReceptionQueuePoints();
            SetPrivate(queue, "caseCatalog", catalog);
            SetPrivate(queue, "patientPrefab", prefab);
            SetPrivate(queue, "spawnPoint", spawn);
            SetPrivate(queue, "receptionPoint", queuePoints[0]);
            SetPrivate(queue, "receptionQueuePoints", queuePoints);

            List<ClinicRoom> rooms = CreateRooms(hud);
            SetPrivate(registry, "rooms", rooms);
            SetPrivate(registry, "waitingAreaPoints", CreateClinicWaitingPoints());
            SetPrivate(registry, "paymentPoint", Marker("Payment Point", new Vector3(-2.4f, 0f, 1.05f)));
            SetPrivate(registry, "exitPoint", Marker("Exit Point", new Vector3(0f, 0f, -18.2f)));
            SetPrivate(furkanVisits, "begum", player.transform);
            SetPrivate(furkanVisits, "entrancePoint", spawn);
            SetPrivate(furkanVisits, "visitPoint", Marker("Furkan Visit Point", new Vector3(2.2f, 0f, 1.05f)));
            SetPrivate(furkanVisits, "exitPoint", Marker("Furkan Exit Point", new Vector3(0f, 0f, -18.2f)));
            SetPrivate(furkanVisits, "hud", hud);
            GameObject furkanPrototype = CreateFurkanPrototype();
            if (furkanPrototype != null)
            {
                SetPrivate(furkanVisits, "furkanModelPrefab", furkanPrototype);
            }
            CreateReception(queue, registry, dialogue, mode, hud);
            CreateUpgradeCounter(hud);
            RuntimeNavMeshBaker.BakeClinic();
        }

        private static IEnumerable<ClinicalCase> CreateCases()
        {
            return new[]
            {
                new ClinicalCase("exam-001", "Aylin", PatientGender.Female, "Kasik agrim ve hafif kanamam var. Muayene olmak istiyorum.", RoomType.Examination, ProcedureType.Examination, 5f, 180, "Muayene tamamlandi.", "Muayene sonucu takip onerildi."),
                new ClinicalCase("ultra-001", "Elif", PatientGender.Female, "Bebegin kalp atisini ve gelisimini ultrasonla kontrol ettirmek istiyorum.", RoomType.Ultrasound, ProcedureType.Ultrasound, 7f, 260, "Ultrason tamamlandi.", "Ultrason sonucu iyi."),
                new ClinicalCase("ultra-002", "Narin", PatientGender.Female, "Bebegin hareketlerini az hissettim, ultrason kontrolu istiyorum.", RoomType.Ultrasound, ProcedureType.Ultrasound, 7.5f, 280, "Ultrason tamamlandi.", "Ultrason sonucu supheli. Tedavi gerekiyor.", true, 5.5f, 210, "Takip tedavisi tamamlandi."),
                new ClinicalCase("xray-001", "Mert", PatientGender.Male, "Dustum, bilegim cok agriyor. Rontgen gerekiyor.", RoomType.XRay, ProcedureType.XRay, 8f, 300, "Rontgen tamamlandi.", "Rontgen filmi kotu. Tedavi gerekiyor.", true, 7f, 260, "Atel ve ilk tedavi tamamlandi."),
                new ClinicalCase("vaccine-001", "Derya", PatientGender.Female, "Gebelik takibimde tetanoz asimi olmam gerekiyor.", RoomType.Vaccination, ProcedureType.Vaccine, 4f, 150, "Asi uygulandi.", "Asi uygulandi ve hasta bilgilendirildi."),
                new ClinicalCase("med-001", "Seda", PatientGender.Female, "Bulantim artti, ilac danismanligi almak istiyorum.", RoomType.Pharmacy, ProcedureType.Medicine, 3.5f, 120, "Ilac danismanligi tamamlandi.", "Guvenli kullanim anlatildi."),
                new ClinicalCase("birth-001", "Zeynep", PatientGender.Female, "Sancilarim siklasti, dogum destegi gerekiyor.", RoomType.Delivery, ProcedureType.DeliverySupport, 9f, 420, "Dogum destegi basarili.", "Anne ve bebek stabil.")
            };
        }

        private static FpsPlayerController CreatePlayer(out Camera fpsCamera, out Camera thirdPersonCamera, out Camera dialogueCamera)
        {
            GameObject player = new GameObject("Begum_Player");
            player.tag = "Player";
            player.transform.position = new Vector3(3.6f, 1f, -8.8f);
            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.7f;
            controller.radius = 0.35f;

            GameObject cameraRoot = new GameObject("FPS Camera Root");
            cameraRoot.transform.SetParent(player.transform, false);
            cameraRoot.transform.localPosition = new Vector3(0f, 0.62f, 0f);
            fpsCamera = cameraRoot.AddComponent<Camera>();
            fpsCamera.tag = "MainCamera";
            cameraRoot.AddComponent<AudioListener>();

            GameObject thirdPersonCameraObject = new GameObject("Third Person Exploration Camera");
            thirdPersonCameraObject.transform.SetParent(player.transform, false);
            thirdPersonCameraObject.transform.localPosition = new Vector3(0f, 2.15f, -4.1f);
            thirdPersonCameraObject.transform.localRotation = Quaternion.Euler(13f, 0f, 0f);
            thirdPersonCamera = thirdPersonCameraObject.AddComponent<Camera>();
            thirdPersonCamera.tag = "MainCamera";
            thirdPersonCamera.fieldOfView = 62f;
            thirdPersonCamera.enabled = false;

            FpsPlayerController fps = player.AddComponent<FpsPlayerController>();
            SetPrivate(fps, "cameraRoot", cameraRoot.transform);

            GameObject dialogueCameraObject = new GameObject("TPS Dialogue Camera");
            dialogueCameraObject.transform.position = new Vector3(-0.8f, 1.7f, -2f);
            dialogueCamera = dialogueCameraObject.AddComponent<Camera>();
            dialogueCamera.enabled = false;
            return fps;
        }

        private static Transform CreateBegumVisual(Transform player)
        {
            GameObject visual = CreateModelInstance(BegumModelPath, "Begum TPS Visual");
            if (visual == null)
            {
                visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                visual.name = "Begum TPS Visual";
                visual.GetComponent<Renderer>().material = Mat(new Color(0.45f, 0.85f, 0.65f));
            }

            visual.transform.SetParent(player, false);
            visual.transform.localPosition = new Vector3(0f, -0.86f, 0.05f);
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one * 0.9f;
            visual.SetActive(false);
            return visual.transform;
        }

        private static GameObject CreateModelInstance(string assetPath, string objectName)
        {
            return CreateCharacterModelInstance(
                assetPath,
                objectName,
                BegumAnimatorPath,
                BegumMaterialPath,
                BegumBaseTexturePath,
                BegumNormalTexturePath,
                BegumMetallicTexturePath,
                PunchAnimationPath,
                KickAnimationPath,
                RightTurnAnimationPath,
                LeftTurnAnimationPath);
        }

        private static GameObject CreateFurkanPrototype()
        {
            GameObject prototype = CreateCharacterModelInstance(
                FurkanModelPath,
                "Furkan Model Prototype",
                FurkanAnimatorPath,
                FurkanMaterialPath,
                FurkanBaseTexturePath,
                FurkanNormalTexturePath,
                FurkanMetallicTexturePath,
                PunchAnimationPath,
                KickAnimationPath,
                RightTurnAnimationPath,
                LeftTurnAnimationPath);

            if (prototype != null)
            {
                prototype.SetActive(false);
            }

            return prototype;
        }

        private static GameObject CreateDeliveryPatientPrototype()
        {
            GameObject prototype = CreateCharacterModelInstance(
                DeliveryPatientModelPath,
                "Delivery Patient Model Prototype",
                DeliveryPatientAnimatorPath,
                DeliveryPatientMaterialPath,
                DeliveryPatientBaseTexturePath,
                DeliveryPatientNormalTexturePath,
                DeliveryPatientMetallicTexturePath);

            if (prototype != null)
            {
                prototype.SetActive(false);
            }

            return prototype;
        }

        private static GameObject CreateCharacterModelInstance(
            string assetPath,
            string objectName,
            string animatorPath,
            string materialPath,
            string baseTexturePath,
            string normalTexturePath,
            string metallicTexturePath,
            params string[] extraAnimationPaths)
        {
#if UNITY_EDITOR
            GameObject asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (asset != null)
            {
                GameObject instance = Object.Instantiate(asset);
                instance.name = objectName;
                ConfigureModelAnimator(instance, assetPath, animatorPath, extraAnimationPaths);
                ApplyCharacterMaterial(instance, materialPath, baseTexturePath, normalTexturePath, metallicTexturePath);
                return instance;
            }
#endif
            return null;
        }

#if UNITY_EDITOR
        private static void ApplyCharacterMaterial(GameObject instance, string materialPath, string baseTexturePath, string normalTexturePath, string metallicTexturePath)
        {
            Material material = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard"));
                material.name = System.IO.Path.GetFileNameWithoutExtension(materialPath);
                UnityEditor.AssetDatabase.CreateAsset(material, materialPath);
            }

            Texture2D baseTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(baseTexturePath);
            Texture2D normalTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(normalTexturePath);
            Texture2D metallicTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(metallicTexturePath);
            SetPointFilter(baseTexture);
            SetPointFilter(normalTexture);
            SetPointFilter(metallicTexture);

            material.SetFloat("_Mode", 0f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            material.SetInt("_ZWrite", 1);
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = -1;

            if (baseTexture != null)
            {
                material.mainTexture = baseTexture;
                material.SetTexture("_MainTex", baseTexture);
            }

            if (normalTexture != null)
            {
                material.EnableKeyword("_NORMALMAP");
                material.SetTexture("_BumpMap", normalTexture);
            }

            if (metallicTexture != null)
            {
                material.DisableKeyword("_METALLICGLOSSMAP");
                material.SetTexture("_MetallicGlossMap", null);
            }

            material.SetFloat("_Metallic", 0.02f);
            material.SetFloat("_Glossiness", 0.12f);

            UnityEditor.EditorUtility.SetDirty(material);
            UnityEditor.AssetDatabase.SaveAssets();

            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = material;
                }
                renderer.sharedMaterials = materials;
            }
        }

        private static void ConfigureModelAnimator(GameObject instance, string assetPath, string animatorPath, params string[] extraAnimationPaths)
        {
#if UNITY_EDITOR
            EnsureHumanoidImport(assetPath);
            if (extraAnimationPaths != null)
            {
                foreach (string extraPath in extraAnimationPaths)
                {
                    EnsureHumanoidImport(extraPath);
                }
            }
#endif
            AnimationClip clip = FindFirstUsableClip(assetPath);
            if (clip == null)
            {
                return;
            }

            Animator animator = instance.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                animator = instance.AddComponent<Animator>();
            }

            UnityEditor.Animations.AnimatorController controller =
                UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(animatorPath);

            if (controller == null)
            {
                controller = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(animatorPath);
            }

            ClearAnimatorStates(controller);

            UnityEditor.Animations.AnimatorState walkState = EnsureAnimatorState(controller, clip, "Walk");
            if (controller.layers.Length > 0 && walkState != null)
            {
                controller.layers[0].stateMachine.defaultState = walkState;
            }

            if (extraAnimationPaths != null)
            {
                foreach (string extraPath in extraAnimationPaths)
                {
                    AnimationClip extraClip = FindFirstUsableClip(extraPath);
                    if (extraClip != null)
                    {
                        EnsureAnimatorState(controller, extraClip, CombatStateName(extraPath));
                    }
                }
            }

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
        }

        private static UnityEditor.Animations.AnimatorState EnsureAnimatorState(UnityEditor.Animations.AnimatorController controller, AnimationClip clip, string stateName)
        {
            if (controller == null || clip == null || controller.layers.Length == 0)
            {
                return null;
            }

            UnityEditor.Animations.AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            foreach (UnityEditor.Animations.ChildAnimatorState child in stateMachine.states)
            {
                if (child.state != null && (child.state.motion == clip || child.state.name == stateName))
                {
                    child.state.name = stateName;
                    child.state.motion = clip;
                    return child.state;
                }
            }

            UnityEditor.Animations.AnimatorState state = stateMachine.AddState(stateName);
            state.motion = clip;
            UnityEditor.EditorUtility.SetDirty(controller);
            UnityEditor.AssetDatabase.SaveAssets();
            return state;
        }

        private static void ClearAnimatorStates(UnityEditor.Animations.AnimatorController controller)
        {
            if (controller == null || controller.layers.Length == 0)
            {
                return;
            }

            UnityEditor.Animations.AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            UnityEditor.Animations.ChildAnimatorState[] states = stateMachine.states;
            foreach (UnityEditor.Animations.ChildAnimatorState child in states)
            {
                if (child.state != null)
                {
                    stateMachine.RemoveState(child.state);
                }
            }

            UnityEditor.EditorUtility.SetDirty(controller);
        }

        private static void EnsureHumanoidImport(string assetPath)
        {
            UnityEditor.ModelImporter importer = UnityEditor.AssetImporter.GetAtPath(assetPath) as UnityEditor.ModelImporter;
            if (importer == null || importer.animationType == UnityEditor.ModelImporterAnimationType.Human)
            {
                return;
            }

            importer.animationType = UnityEditor.ModelImporterAnimationType.Human;
            importer.avatarSetup = UnityEditor.ModelImporterAvatarSetup.CreateFromThisModel;
            importer.SaveAndReimport();
        }

        private static string CombatStateName(string assetPath)
        {
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath).Replace(" ", string.Empty);
            if (file.IndexOf("Punch", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "CombatPunch";
            }

            if (file.IndexOf("Kick", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "CombatKick";
            }

            if (file.IndexOf("RightTurn", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "TurnRight";
            }

            if (file.IndexOf("LeftTurn", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "TurnLeft";
            }

            return "Combat" + file;
        }

        private static AnimationClip FindFirstUsableClip(string assetPath)
        {
            Object[] assets = UnityEditor.AssetDatabase.LoadAllAssetsAtPath(assetPath);
            foreach (Object asset in assets)
            {
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__", System.StringComparison.Ordinal))
                {
                    return clip;
                }
            }

            return null;
        }
#endif

        private static Patient CreatePatientPrefab()
        {
            GameObject root = new GameObject("Runtime Patient Prefab");
            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            visual.transform.localScale = new Vector3(0.8f, 0.95f, 0.8f);

            GameObject labelObject = new GameObject("Name Label");
            labelObject.transform.SetParent(root.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, 2.35f, 0f);
            TextMesh label = labelObject.AddComponent<TextMesh>();
            label.fontSize = 32;
            label.characterSize = 0.045f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;

            GameObject ringObject = new GameObject("Procedure Ring");
            ringObject.transform.SetParent(root.transform, false);
            ringObject.transform.localPosition = new Vector3(0f, 2.9f, 0f);
            SpriteRenderer ring = ringObject.AddComponent<SpriteRenderer>();
            ring.sprite = CreateCircleSprite();
            ring.color = new Color(1f, 0.6f, 0.2f, 0.9f);
            ring.sortingOrder = 20;
            ringObject.SetActive(false);

            GameObject progressObject = new GameObject("Progress Text");
            progressObject.transform.SetParent(root.transform, false);
            progressObject.transform.localPosition = new Vector3(0f, 2.9f, -0.02f);
            TextMesh progress = progressObject.AddComponent<TextMesh>();
            progress.fontSize = 48;
            progress.characterSize = 0.035f;
            progress.anchor = TextAnchor.MiddleCenter;
            progress.alignment = TextAlignment.Center;
            progress.color = Color.black;
            progressObject.SetActive(false);

            Patient patient = root.AddComponent<Patient>();
            SetPrivate(patient, "bodyRenderer", visual.GetComponent<Renderer>());
            SetPrivate(patient, "label", label);
            SetPrivate(patient, "progressRing", ring);
            SetPrivate(patient, "progressText", progress);
            SetPrivate(patient, "patienceText", CreatePatientPatienceText(root.transform));
            root.SetActive(false);
            return patient;
        }

        private static TextMesh CreatePatientPatienceText(Transform parent)
        {
            GameObject patienceObject = new GameObject("Patience Text");
            patienceObject.transform.SetParent(parent, false);
            patienceObject.transform.localPosition = new Vector3(0f, 2.62f, 0f);
            TextMesh patience = patienceObject.AddComponent<TextMesh>();
            patience.fontSize = 34;
            patience.characterSize = 0.035f;
            patience.anchor = TextAnchor.MiddleCenter;
            patience.alignment = TextAlignment.Center;
            patience.color = new Color(0.45f, 1f, 0.45f);
            return patience;
        }

        private static List<Transform> CreateClinicWaitingPoints()
        {
            List<Transform> points = new List<Transform>();
            (Vector3 position, Quaternion rotation)[] seats =
            {
                (new Vector3(-5.45f, 0f, -7.25f), Quaternion.Euler(0f, 0f, 0f)),
                (new Vector3(-5.45f, 0f, -6.4f), Quaternion.Euler(0f, 0f, 0f)),
                (new Vector3(-5.45f, 0f, -5.55f), Quaternion.Euler(0f, 0f, 0f)),
                (new Vector3(5.45f, 0f, -7.25f), Quaternion.Euler(0f, 180f, 0f)),
                (new Vector3(5.45f, 0f, -6.4f), Quaternion.Euler(0f, 180f, 0f)),
                (new Vector3(5.45f, 0f, -5.55f), Quaternion.Euler(0f, 180f, 0f)),
                (new Vector3(-2.85f, 0f, -3.25f), Quaternion.Euler(0f, 0f, 0f)),
                (new Vector3(-2.0f, 0f, -3.25f), Quaternion.Euler(0f, 0f, 0f)),
                (new Vector3(-1.15f, 0f, -3.25f), Quaternion.Euler(0f, 0f, 0f)),
                (new Vector3(-2.85f, 0f, -9.25f), Quaternion.Euler(0f, 180f, 0f)),
                (new Vector3(-2.0f, 0f, -9.25f), Quaternion.Euler(0f, 180f, 0f)),
                (new Vector3(-1.15f, 0f, -9.25f), Quaternion.Euler(0f, 180f, 0f))
            };

            for (int i = 0; i < seats.Length; i++)
            {
                Transform point = Marker("Clinic Seat Waiting Point " + (i + 1), seats[i].position);
                point.rotation = seats[i].rotation;
                points.Add(point);
            }

            return points;
        }

        private static List<ClinicRoom> CreateRooms(ClinicHUD hud)
        {
            return new List<ClinicRoom>
            {
                CreateRoom("Dogum Odasi", RoomType.Delivery, ProcedureType.DeliverySupport, new Vector3(-14.2f, 0f, 8.7f), new Color(0.9f, 0.75f, 0.55f), hud, DoorSide.South),
                CreateRoom("Muayene Odasi", RoomType.Examination, ProcedureType.Examination, new Vector3(-8.5f, 0f, 8.7f), Color.white, hud, DoorSide.South),
                CreateRoom("Ultrason Odasi", RoomType.Ultrasound, ProcedureType.Ultrasound, new Vector3(-2.8f, 0f, 8.7f), new Color(0.7f, 0.9f, 1f), hud, DoorSide.South),
                CreateRoom("Tedavi Odasi", RoomType.Treatment, ProcedureType.Treatment, new Vector3(2.8f, 0f, 8.7f), new Color(0.55f, 0.95f, 0.8f), hud, DoorSide.South),
                CreateRoom("Rontgen Odasi", RoomType.XRay, ProcedureType.XRay, new Vector3(8.5f, 0f, 8.7f), new Color(0.95f, 0.9f, 0.55f), hud, DoorSide.South),
                CreateRoom("Asi Odasi", RoomType.Vaccination, ProcedureType.Vaccine, new Vector3(14.2f, 0f, 8.7f), new Color(0.95f, 0.7f, 0.8f), hud, DoorSide.South),
                CreateRoom("Ilac Danisma", RoomType.Pharmacy, ProcedureType.Medicine, new Vector3(14.2f, 0f, 1.8f), new Color(0.65f, 0.9f, 0.65f), hud, DoorSide.West)
            };
        }

        private static ClinicRoom CreateRoom(string name, RoomType roomType, ProcedureType procedure, Vector3 position, Color color, ClinicHUD hud, DoorSide doorSide)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = name;
            floor.transform.position = position + new Vector3(0f, 0.05f, 0f);
            floor.transform.localScale = new Vector3(6.1f, 0.1f, 6.1f);
            floor.GetComponent<Renderer>().material = Mat(color);
            floor.AddComponent<ClinicUpgradeableObject>().Configure(UpgradeVisualType.Room, 0.08f);

            CreateRoomWalls(name, position, color, doorSide);
            CreateRoomSign(name, position, doorSide);
            CreateFurniture(name, position, procedure, doorSide);

            GameObject waiting = new GameObject(name + " Waiting Point");
            waiting.transform.position = position + Local(doorSide, -0.35f, 0.85f);

            GameObject stationObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stationObject.name = name + " Station";
            stationObject.transform.position = position + Local(doorSide, 0f, 1.65f) + Vector3.up * 0.55f;
            stationObject.transform.localScale = new Vector3(0.72f, 0.25f, 0.72f);
            stationObject.GetComponent<Renderer>().material = Mat(new Color(0.18f, 0.22f, 0.26f));
            ProcedureStation station = stationObject.AddComponent<ProcedureStation>();
            SetPrivate(station, "procedureType", procedure);
            SetPrivate(station, "roomType", roomType);
            SetPrivate(station, "hud", hud);

            ClinicRoom room = floor.AddComponent<ClinicRoom>();
            SetPrivate(room, "roomType", roomType);
            SetPrivate(room, "waitingPoint", waiting.transform);
            return room;
        }

        private static void CreateReception(PatientQueueManager queue, ClinicRoomRegistry rooms, DialoguePanel dialogue, GameModeController mode, ClinicHUD hud)
        {
            GameObject desk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            desk.name = "Reception Desk";
            desk.transform.position = new Vector3(0f, 0.55f, 2.4f);
            desk.transform.localScale = new Vector3(5.8f, 1.1f, 1f);
            desk.GetComponent<Renderer>().material = Mat(new Color(0.24f, 0.58f, 0.45f));
            CreateReceptionDeskModel(desk.transform);

            ReceptionInteraction interaction = desk.AddComponent<ReceptionInteraction>();
            SetPrivate(interaction, "queueManager", queue);
            SetPrivate(interaction, "roomRegistry", rooms);
            SetPrivate(interaction, "dialoguePanel", dialogue);
            SetPrivate(interaction, "gameModeController", mode);
            SetPrivate(interaction, "hud", hud);
        }

        private static void CreateReceptionDeskModel(Transform interactionRoot)
        {
#if UNITY_EDITOR
            GameObject asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(ReceptionDeskModelPath);
            if (asset == null)
            {
                return;
            }

            Renderer rootRenderer = interactionRoot.GetComponent<Renderer>();
            if (rootRenderer != null)
            {
                rootRenderer.enabled = false;
            }

            GameObject model = Object.Instantiate(asset);
            model.name = "Reception Desk Model";
            model.transform.position = interactionRoot.position;
            model.transform.rotation = Quaternion.Euler(180f, 90f, 0f);
            model.transform.localScale = Vector3.one;
            RemoveChildColliders(model);
            ApplyCharacterMaterial(
                model,
                ReceptionDeskMaterialPath,
                ReceptionDeskBaseTexturePath,
                ReceptionDeskNormalTexturePath,
                ReceptionDeskMetallicTexturePath);
            model.transform.position = new Vector3(-0.0008557f, 0.41294f, 2.3212f);
            model.transform.rotation = Quaternion.Euler(-89.64f, -90.002f, 87.924f);
            model.transform.localScale = new Vector3(169.3678f, 101.1343f, 76.48314f);
            AddNavigationObstacle(interactionRoot.gameObject, Vector3.zero, new Vector3(6.2f, 1.4f, 1.4f));
#endif
        }

        private static GameObject CreateStretcherModel(string name, Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            GameObject prop = CreatePropModel(name, StretcherModelPath, StretcherMaterialPath, StretcherTexturePath, StretcherNormalPath, StretcherMetallicPath, position, rotation, Quaternion.Euler(0f, 180f, 0f), fitSize, StretcherPreset);
            AddNavigationObstacle(prop, Vector3.zero, new Vector3(2.55f, 1.0f, 1.25f));
            return prop;
        }

        private static GameObject CreateMedicalChairModel(string name, Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            GameObject prop = CreatePropModel(name, MedicalChairModelPath, MedicalChairMaterialPath, MedicalChairTexturePath, MedicalChairNormalPath, MedicalChairMetallicPath, position, rotation, Quaternion.Euler(0f, 180f, 0f), fitSize, MedicalChairPreset);
            AddNavigationObstacle(prop, Vector3.zero, new Vector3(1.25f, 1.35f, 1.25f));
            return prop;
        }

        private static GameObject CreateWaitingSeatModel(string name, Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            GameObject prop = CreatePropModel(name, WaitingSeatModelPath, WaitingSeatMaterialPath, WaitingSeatTexturePath, WaitingSeatNormalPath, WaitingSeatMetallicPath, position, rotation, Quaternion.Euler(0f, 180f, 0f), fitSize, WaitingSeatPreset);
            AddNavigationObstacle(prop, Vector3.zero, new Vector3(3.05f, 1.15f, 1.05f));
            return prop;
        }

        private static GameObject CreateUltrasoundMachineModel(string name, Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            GameObject prop = CreatePropModel(name, UltrasoundModelPath, UltrasoundMaterialPath, UltrasoundTexturePath, UltrasoundNormalPath, UltrasoundMetallicPath, position, rotation, Quaternion.Euler(0f, 180f, 0f), fitSize);
            AddNavigationObstacle(prop, Vector3.zero, new Vector3(1.25f, 1.65f, 1.05f));
            return prop;
        }

        private static GameObject CreateCoffeeTableModel(string name, Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            GameObject prop = CreatePropModel(name, CoffeeTableModelPath, CoffeeTableMaterialPath, CoffeeTableTexturePath, CoffeeTableNormalPath, CoffeeTableMetallicPath, position, rotation, Quaternion.identity, fitSize, CoffeeTablePreset);
            AddNavigationObstacle(prop, Vector3.zero, new Vector3(1.65f, 0.75f, 1.15f));
            return prop;
        }

        private static GameObject CreateRoomDoorModel(string name, Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            GameObject door = CreatePropModel(name, RoomDoorModelPath, RoomDoorMaterialPath, RoomDoorTexturePath, RoomDoorNormalPath, RoomDoorMetallicPath, position, rotation, Quaternion.Euler(-90f, 0f, 0f), fitSize, RoomDoorPreset);
            return door;
        }

        private static GameObject CreateEntranceDoorModel(Vector3 position, Quaternion rotation, Vector3 fitSize)
        {
            return CreatePropModel("Entrance Door Model", EntranceDoorModelPath, EntranceDoorMaterialPath, EntranceDoorTexturePath, EntranceDoorNormalPath, EntranceDoorMetallicPath, position, rotation, Quaternion.Euler(-90f, 0f, 0f), fitSize);
        }

        private static GameObject CreatePropModel(string name, string modelPath, string materialPath, string texturePath, string normalPath, string metallicPath, Vector3 position, Quaternion rotation, Quaternion modelAxisCorrection, Vector3 fitSize)
        {
            return CreatePropModel(name, modelPath, materialPath, texturePath, normalPath, metallicPath, position, rotation, modelAxisCorrection, fitSize, null);
        }

        private static GameObject CreatePropModel(string name, string modelPath, string materialPath, string texturePath, string normalPath, string metallicPath, Vector3 position, Quaternion rotation, Quaternion modelAxisCorrection, Vector3 fitSize, ModelLocalPreset? preset)
        {
#if UNITY_EDITOR
            GameObject asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (asset == null)
            {
                return null;
            }

            GameObject root = new GameObject(name);
            root.transform.position = Vector3.zero;
            root.transform.rotation = Quaternion.identity;

            GameObject model = Object.Instantiate(asset, root.transform);
            model.name = name + " Mesh";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = modelAxisCorrection;
            model.transform.localScale = Vector3.one;
            RemoveChildColliders(model);
            ApplyCharacterMaterial(model, materialPath, texturePath, normalPath, metallicPath);
            if (preset.HasValue)
            {
                ModelLocalPreset local = preset.Value;
                model.transform.localPosition = local.Position;
                model.transform.localRotation = Quaternion.Euler(local.Rotation);
                model.transform.localScale = local.Scale;
            }
            else
            {
                FitModelToWorldBox(model, Vector3.zero, fitSize);
            }

            root.transform.position = position;
            root.transform.rotation = rotation;
            return root;
#else
            return null;
#endif
        }

        private static void CreateFloorAndShell()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Clinic Floor";
            floor.transform.position = new Vector3(0f, -0.05f, 0f);
            floor.transform.localScale = new Vector3(36f, 0.1f, 32f);
            floor.GetComponent<Renderer>().material = Mat(new Color(0.52f, 0.56f, 0.6f));
            floor.isStatic = true;

            Wall("Back Wall", new Vector3(0f, 1.85f, 16f), new Vector3(36f, 3.7f, 0.15f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Left Wall", new Vector3(-18f, 1.85f, 0f), new Vector3(0.15f, 3.7f, 32f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Right Wall", new Vector3(18f, 1.85f, 0f), new Vector3(0.15f, 3.7f, 32f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Front Wall Far Left", new Vector3(-10.8f, 1.85f, -16f), new Vector3(14.4f, 3.7f, 0.15f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Front Wall Far Right", new Vector3(10.8f, 1.85f, -16f), new Vector3(14.4f, 3.7f, 0.15f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Front Door Left Jamb", new Vector3(-2.05f, 1.85f, -16f), new Vector3(0.3f, 3.7f, 0.15f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Front Door Right Jamb", new Vector3(2.05f, 1.85f, -16f), new Vector3(0.3f, 3.7f, 0.15f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Front Door Header", new Vector3(0f, 3.25f, -16f), new Vector3(3.4f, 0.9f, 0.15f), new Color(0.78f, 0.82f, 0.84f), ExteriorWallTexturePath);
            Wall("Ceiling", new Vector3(0f, 3.72f, 0f), new Vector3(36f, 0.12f, 32f), new Color(0.68f, 0.72f, 0.74f));
            GameObject slidingLeft = Wall("Sliding Door Trigger L", new Vector3(-1.15f, 1.45f, -16.05f), new Vector3(1.7f, 2.9f, 0.08f));
            GameObject slidingRight = Wall("Sliding Door Trigger R", new Vector3(1.15f, 1.45f, -16.05f), new Vector3(1.7f, 2.9f, 0.08f));
            slidingLeft.GetComponent<Renderer>().enabled = false;
            slidingRight.GetComponent<Renderer>().enabled = false;
            Object.Destroy(slidingLeft.GetComponent<Collider>());
            Object.Destroy(slidingRight.GetComponent<Collider>());
            slidingLeft.AddComponent<SlidingDoor>().Configure(-1.05f);
            slidingRight.AddComponent<SlidingDoor>().Configure(1.05f);
            GameObject entranceDoor = CreateEntranceDoorModel(new Vector3(0f, 1.65f, -15.99f), Quaternion.Euler(0f, 180f, 0f), new Vector3(4.25f, 3.35f, 0.42f));
            ConfigureEntranceDoorModelMotion(entranceDoor);

            CreateWaitingAreaFurniture();

            GameObject lightObject = new GameObject("Main Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.45f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            CreateCeilingLight("Lobby Light", new Vector3(0f, 3.35f, -6f), 8f, 2.8f);
            CreateCeilingLight("Back Corridor Light", new Vector3(0f, 3.35f, 5.2f), 8f, 2.6f);
            CreateCeilingLight("Left Rooms Light", new Vector3(-10f, 3.35f, 6.5f), 6.5f, 2.4f);
            CreateCeilingLight("Right Rooms Light", new Vector3(10f, 3.35f, 6.5f), 6.5f, 2.4f);
        }

        private static void CreateRoomWalls(string name, Vector3 position, Color color, DoorSide doorSide)
        {
            Color wall = Color.Lerp(color, Color.white, 0.55f);
            OrientedWall(name + " Back Wall", position, doorSide, new Vector3(0f, 1.8f, 3.15f), new Vector3(6.3f, 3.6f, 0.1f), wall);
            OrientedWall(name + " Left Wall", position, doorSide, new Vector3(-3.15f, 1.8f, 0f), new Vector3(0.1f, 3.6f, 6.3f), wall);
            OrientedWall(name + " Right Wall", position, doorSide, new Vector3(3.15f, 1.8f, 0f), new Vector3(0.1f, 3.6f, 6.3f), wall);
            OrientedWall(name + " Front Wall L", position, doorSide, new Vector3(-2.25f, 1.8f, -3.15f), new Vector3(1.8f, 3.6f, 0.1f), wall);
            OrientedWall(name + " Front Wall R", position, doorSide, new Vector3(2.25f, 1.8f, -3.15f), new Vector3(1.8f, 3.6f, 0.1f), wall);
            OrientedWall(name + " Door Header", position, doorSide, new Vector3(0f, 3.15f, -3.15f), new Vector3(2.7f, 0.9f, 0.1f), wall);
            float openAngle = doorSide == DoorSide.West ? -82f : 82f;
            CreateRoomDoorModel(name + " Door Frame Model", position + Local(doorSide, -0.5f, -3.18f) + Vector3.up * 1.42f, DoorRotation(doorSide), new Vector3(1.18f, 2.55f, 0.18f));
            CreateRoomSwingLeaf(name + " Swing Door", position, doorSide, openAngle);
        }

        private static void CreateRoomSwingLeaf(string name, Vector3 roomCenter, DoorSide doorSide, float openAngle)
        {
            GameObject hinge = new GameObject(name + " Hinge");
            hinge.transform.position = roomCenter + Local(doorSide, -0.98f, -3.08f) + Vector3.up * 1.35f;
            hinge.transform.rotation = DoorRotation(doorSide);

            GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = name + " Leaf";
            leaf.transform.SetParent(hinge.transform, false);
            leaf.transform.localPosition = new Vector3(0.58f, 0f, 0f);
            leaf.transform.localScale = new Vector3(1.16f, 2.5f, 0.06f);
            leaf.GetComponent<Renderer>().material = TexturedMat(new Color(0.94f, 0.9f, 0.8f), RoomDoorTexturePath, Vector2.one);
            Object.Destroy(leaf.GetComponent<Collider>());

            GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            handle.name = name + " Handle";
            handle.transform.SetParent(leaf.transform, false);
            handle.transform.localPosition = new Vector3(0.34f, -0.05f, -0.62f);
            handle.transform.localScale = Vector3.one * 0.1f;
            handle.GetComponent<Renderer>().material = Mat(new Color(0.88f, 0.72f, 0.28f));
            Object.Destroy(handle.GetComponent<Collider>());

            hinge.AddComponent<HingedDoor>().Configure(openAngle, 2.5f);
        }

        private static void ConfigureEntranceDoorModelMotion(GameObject entranceDoor)
        {
            if (entranceDoor == null)
            {
                return;
            }

            Renderer[] renderers = entranceDoor.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length >= 2)
            {
                float centerX = entranceDoor.transform.position.x;
                foreach (Renderer renderer in renderers)
                {
                    float offset = renderer.bounds.center.x < centerX ? -1.15f : 1.15f;
                    renderer.gameObject.AddComponent<SlidingDoor>().Configure(offset);
                }

                return;
            }

            entranceDoor.AddComponent<SlidingDoor>().Configure(1.15f);
        }

        private static void CreateRoomSign(string roomName, Vector3 position, DoorSide doorSide)
        {
            GameObject sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sign.name = roomName + " Tabelasi";
            sign.transform.position = position + Local(doorSide, 0f, -3.23f) + Vector3.up * 2.55f;
            sign.transform.rotation = DoorRotation(doorSide);
            sign.transform.localScale = new Vector3(2.55f, 0.46f, 0.06f);
            sign.GetComponent<Renderer>().material = Mat(new Color(0.08f, 0.18f, 0.24f));

            GameObject textObject = new GameObject(roomName + " Tabela Yazisi");
            textObject.transform.SetParent(sign.transform, false);
            textObject.transform.localPosition = new Vector3(0f, -0.04f, -0.08f);
            textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMesh text = textObject.AddComponent<TextMesh>();
            text.text = roomName;
            text.fontSize = 42;
            text.characterSize = 0.07f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
        }

        private static void CreateFurniture(string roomName, Vector3 position, ProcedureType procedure, DoorSide doorSide)
        {
            GameObject bed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bed.name = roomName + " Sedyasi";
            bed.transform.position = position + Local(doorSide, -1.05f, -0.1f) + Vector3.up * 0.45f;
            bed.transform.rotation = DoorRotation(doorSide);
            bed.transform.localScale = new Vector3(2.45f, 0.3f, 1.05f);
            bed.GetComponent<Renderer>().material = Mat(new Color(0.9f, 0.95f, 1f));
            bed.GetComponent<Renderer>().enabled = false;
            CreateStretcherModel(roomName + " Stretcher Model", bed.transform.position + Vector3.up * 0.12f, bed.transform.rotation, new Vector3(2.2f, 0.72f, 0.9f));

            GameObject machine = GameObject.CreatePrimitive(procedure == ProcedureType.XRay ? PrimitiveType.Cube : PrimitiveType.Cylinder);
            machine.name = roomName + " Cihazi";
            machine.transform.position = position + Local(doorSide, 1.65f, 0.35f) + Vector3.up * 0.8f;
            machine.transform.rotation = DoorRotation(doorSide);
            machine.transform.localScale = procedure == ProcedureType.XRay ? new Vector3(1.45f, 1.85f, 0.28f) : new Vector3(0.82f, 0.95f, 0.82f);
            machine.GetComponent<Renderer>().material = Mat(new Color(0.18f, 0.22f, 0.26f));
            machine.AddComponent<ClinicUpgradeableObject>().Configure(UpgradeVisualType.Machine, 0.14f);

            if (procedure == ProcedureType.Ultrasound)
            {
                machine.GetComponent<Renderer>().enabled = false;
                CreateUltrasoundMachineModel(roomName + " Ultrasound Model", machine.transform.position + Local(doorSide, 0.15f, 0.15f), machine.transform.rotation, new Vector3(0.95f, 1.45f, 0.85f));
            }
            else if (procedure == ProcedureType.Vaccine || procedure == ProcedureType.Medicine || procedure == ProcedureType.Examination)
            {
                CreateMedicalChairModel(roomName + " Medical Chair Model", position + Local(doorSide, 1.15f, -0.85f) + Vector3.up * 0.5f, DoorRotation(doorSide), new Vector3(0.85f, 1.05f, 0.85f));
            }
        }

        private static void CreateWaitingAreaFurniture()
        {
            Vector3 sofaSize = new Vector3(2.7f, 0.95f, 0.82f);
            CreateWaitingSeatModel("Waiting Sofa Left", new Vector3(-6.6f, 0.48f, -6.4f), Quaternion.Euler(0f, 90f, 0f), sofaSize);
            CreateWaitingSeatModel("Waiting Sofa Right", new Vector3(6.6f, 0.48f, -6.4f), Quaternion.Euler(0f, -90f, 0f), sofaSize);
            CreateWaitingSeatModel("Waiting Sofa Back", new Vector3(-2.0f, 0.48f, -2.25f), Quaternion.Euler(0f, 180f, 0f), sofaSize);
            CreateWaitingSeatModel("Waiting Sofa Entrance", new Vector3(-2.0f, 0.48f, -10.25f), Quaternion.identity, sofaSize);
            CreateCoffeeTableModel("Waiting Coffee Table", new Vector3(0.4f, 0.28f, -5.0f), Quaternion.identity, new Vector3(1.35f, 0.48f, 0.9f));
        }

        private static void CreateCeilingLight(string name, Vector3 position, float range, float intensity)
        {
            GameObject lightObject = new GameObject(name);
            lightObject.transform.position = position;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = range;
            light.intensity = intensity;

            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = name + " Panel";
            panel.transform.position = position + Vector3.up * 0.08f;
            panel.transform.localScale = new Vector3(2.2f, 0.05f, 0.75f);
            panel.GetComponent<Renderer>().material = Mat(new Color(1f, 0.96f, 0.82f));
        }

        private static void ChairRow(string name, Vector3 start, int count, float spacing, float yaw)
        {
            for (int i = 0; i < count; i++)
            {
                GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                seat.name = name + " Seat " + (i + 1);
                seat.transform.position = start + new Vector3(i * spacing, 0.35f, 0f);
                seat.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                seat.transform.localScale = new Vector3(0.75f, 0.22f, 0.75f);
                seat.GetComponent<Renderer>().material = Mat(new Color(0.22f, 0.5f, 0.62f));

                GameObject back = GameObject.CreatePrimitive(PrimitiveType.Cube);
                back.name = name + " Back " + (i + 1);
                back.transform.position = seat.transform.position + seat.transform.forward * -0.33f + Vector3.up * 0.45f;
                back.transform.rotation = seat.transform.rotation;
                back.transform.localScale = new Vector3(0.75f, 0.75f, 0.14f);
                back.GetComponent<Renderer>().material = Mat(new Color(0.18f, 0.42f, 0.54f));
            }
        }

        private static ClinicHUD CreateHud()
        {
            GameObject canvasObject = new GameObject("HUD Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            Text prompt = Text(canvasObject.transform, "Prompt", new Vector2(0f, -210f), 28, TextAnchor.MiddleCenter);
            Text message = Text(canvasObject.transform, "Message", new Vector2(0f, 205f), 24, TextAnchor.MiddleCenter);
            Text result = Text(canvasObject.transform, "Result", new Vector2(0f, 145f), 22, TextAnchor.MiddleCenter);
            Text money = Text(canvasObject.transform, "Money", new Vector2(-370f, 255f), 22, TextAnchor.MiddleLeft);
            Text vitals = Text(canvasObject.transform, "Vitals", new Vector2(-35f, 255f), 18, TextAnchor.MiddleCenter);
            Text upgrades = Text(canvasObject.transform, "Upgrades", new Vector2(300f, 255f), 18, TextAnchor.MiddleRight);
            prompt.color = Color.white;
            message.color = new Color(1f, 0.95f, 0.7f);
            result.color = new Color(0.7f, 1f, 0.95f);
            money.color = new Color(0.55f, 1f, 0.55f);
            vitals.color = new Color(1f, 0.82f, 0.72f);
            upgrades.color = new Color(0.75f, 0.9f, 1f);

            ClinicHUD hud = canvasObject.AddComponent<ClinicHUD>();
            SetPrivate(hud, "promptText", prompt);
            SetPrivate(hud, "messageText", message);
            SetPrivate(hud, "resultText", result);
            SetPrivate(hud, "moneyText", money);
            SetPrivate(hud, "vitalsText", vitals);
            SetPrivate(hud, "upgradeText", upgrades);
            CreateMobileControls(canvasObject.transform);
            return hud;
        }

        private static void CreateMobileControls(Transform canvas)
        {
            GameObject lookPad = Panel(canvas, "Look Pad", new Vector2(-210f, 18f), new Vector2(420f, 300f), new Color(0.08f, 0.1f, 0.12f, 0.055f));
            AnchorRect(lookPad.GetComponent<RectTransform>(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f));
            lookPad.AddComponent<MobileLookPad>();

            GameObject joystickBase = Panel(canvas, "Move Joystick", new Vector2(130f, 118f), new Vector2(176f, 176f), new Color(0.05f, 0.08f, 0.1f, 0.36f));
            AnchorRect(joystickBase.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            GameObject knob = Panel(joystickBase.transform, "Move Knob", Vector2.zero, new Vector2(62f, 62f), new Color(0.52f, 0.85f, 0.88f, 0.78f));
            MobileJoystick joystick = joystickBase.AddComponent<MobileJoystick>();
            SetPrivate(joystick, "knob", knob.GetComponent<RectTransform>());

            MobileButton(canvas, "E", MobileAction.Interact, new Vector2(-92f, 118f), new Vector2(82f, 82f), new Color(0.18f, 0.55f, 0.44f, 0.86f), Vector2.right);
            MobileButton(canvas, "G", MobileAction.ToggleView, new Vector2(-184f, 118f), new Vector2(64f, 64f), new Color(0.28f, 0.36f, 0.62f, 0.82f), Vector2.right);
            MobileButton(canvas, "Y", MobileAction.Punch, new Vector2(-92f, 210f), new Vector2(70f, 64f), new Color(0.72f, 0.2f, 0.18f, 0.84f), Vector2.right);
            MobileButton(canvas, "T", MobileAction.Kick, new Vector2(-172f, 210f), new Vector2(70f, 64f), new Color(0.82f, 0.42f, 0.16f, 0.84f), Vector2.right);
            MobileButton(canvas, "C", MobileAction.UpgradeStaff, new Vector2(-236f, 42f), new Vector2(58f, 52f), new Color(0.36f, 0.32f, 0.62f, 0.78f), Vector2.right);
            MobileButton(canvas, "M", MobileAction.UpgradeMachine, new Vector2(-166f, 42f), new Vector2(58f, 52f), new Color(0.36f, 0.32f, 0.62f, 0.78f), Vector2.right);
            MobileButton(canvas, "O", MobileAction.UpgradeRoom, new Vector2(-96f, 42f), new Vector2(58f, 52f), new Color(0.36f, 0.32f, 0.62f, 0.78f), Vector2.right);
        }

        private static void MobileButton(Transform parent, string label, MobileAction action, Vector2 position, Vector2 size, Color color, Vector2 anchor)
        {
            GameObject buttonObject = Panel(parent, "Mobile " + label, position, size, color);
            AnchorRect(buttonObject.GetComponent<RectTransform>(), anchor, anchor);
            MobileActionButton actionButton = buttonObject.AddComponent<MobileActionButton>();
            actionButton.Configure(action);
            Text text = Text(buttonObject.transform, label + " Label", Vector2.zero, 24, TextAnchor.MiddleCenter);
            text.text = label;
            text.color = Color.white;
            text.rectTransform.sizeDelta = size;
        }

        private static void AnchorRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            if (rect == null)
            {
                return;
            }

            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(anchorMin.x, anchorMin.y);
        }

        private static DialoguePanel CreateDialoguePanel()
        {
            GameObject canvasObject = new GameObject("Dialogue Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject panel = Panel(canvasObject.transform, "Dialogue Panel", new Vector2(0f, -185f), new Vector2(680f, 230f), new Color(0.08f, 0.09f, 0.1f, 0.88f));
            Text name = Text(panel.transform, "Patient Name", new Vector2(0f, 82f), 24, TextAnchor.MiddleCenter);
            Text complaint = Text(panel.transform, "Complaint", new Vector2(0f, 35f), 18, TextAnchor.MiddleCenter);
            complaint.rectTransform.sizeDelta = new Vector2(610f, 70f);

            Button exam = Button(panel.transform, "Muayene", new Vector2(-220f, -35f));
            Button ultrasound = Button(panel.transform, "Ultrason", new Vector2(0f, -35f));
            Button xray = Button(panel.transform, "Rontgen", new Vector2(220f, -35f));
            Button vaccine = Button(panel.transform, "Asi", new Vector2(-220f, -92f));
            Button pharmacy = Button(panel.transform, "Ilac", new Vector2(0f, -92f));
            Button delivery = Button(panel.transform, "Dogum", new Vector2(220f, -92f));
            Button close = Button(panel.transform, "Kapat", new Vector2(0f, -145f));

            DialoguePanel dialogue = canvasObject.AddComponent<DialoguePanel>();
            SetPrivate(dialogue, "root", panel);
            SetPrivate(dialogue, "patientNameText", name);
            SetPrivate(dialogue, "complaintText", complaint);
            SetPrivate(dialogue, "examinationButton", exam);
            SetPrivate(dialogue, "ultrasoundButton", ultrasound);
            SetPrivate(dialogue, "xrayButton", xray);
            SetPrivate(dialogue, "vaccinationButton", vaccine);
            SetPrivate(dialogue, "pharmacyButton", pharmacy);
            SetPrivate(dialogue, "deliveryButton", delivery);
            SetPrivate(dialogue, "closeButton", close);
            dialogue.InitializeClosed();
            return dialogue;
        }

        private static List<Transform> CreateReceptionQueuePoints()
        {
            List<Transform> points = new List<Transform>();
            for (int i = 0; i < 5; i++)
            {
                points.Add(Marker("Reception Queue " + (i + 1), new Vector3(-3.2f, 0f, 0.35f - i * 0.95f)));
            }
            return points;
        }

        private static void CreateUpgradeCounter(ClinicHUD hud)
        {
            GameObject counter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            counter.name = "Upgrade Counter";
            counter.transform.position = new Vector3(7f, 0.55f, -9.4f);
            counter.transform.localScale = new Vector3(2.5f, 1.1f, 0.9f);
            counter.GetComponent<Renderer>().material = Mat(new Color(0.4f, 0.32f, 0.65f));
            UpgradeCounter upgrade = counter.AddComponent<UpgradeCounter>();
            SetPrivate(upgrade, "hud", hud);
        }

        private static void CreateEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static GameObject Wall(string name, Vector3 position, Vector3 scale) => Wall(name, position, scale, new Color(0.78f, 0.82f, 0.84f), null);
        private static GameObject Wall(string name, Vector3 position, Vector3 scale, Color color) => Wall(name, position, scale, color, null);
        private static GameObject Wall(string name, Vector3 position, Vector3 scale, Color color, string texturePath)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = scale;
            wall.GetComponent<Renderer>().material = !string.IsNullOrEmpty(texturePath) ? TexturedMat(color, texturePath, Vector2.one) : Mat(color);
            wall.isStatic = true;
            return wall;
        }

        private static GameObject OrientedWall(string name, Vector3 roomCenter, DoorSide doorSide, Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject wall = Wall(name, roomCenter + Local(doorSide, localPosition.x, localPosition.z) + Vector3.up * localPosition.y, localScale, color, InteriorWallTexturePath);
            wall.transform.rotation = DoorRotation(doorSide);
            return wall;
        }

        private static Vector3 Local(DoorSide doorSide, float x, float z)
        {
            return doorSide switch
            {
                DoorSide.North => new Vector3(-x, 0f, -z),
                DoorSide.East => new Vector3(-z, 0f, x),
                DoorSide.West => new Vector3(z, 0f, -x),
                _ => new Vector3(x, 0f, z)
            };
        }

        private static Quaternion DoorRotation(DoorSide doorSide)
        {
            return doorSide switch
            {
                DoorSide.North => Quaternion.Euler(0f, 180f, 0f),
                DoorSide.East => Quaternion.Euler(0f, 90f, 0f),
                DoorSide.West => Quaternion.Euler(0f, -90f, 0f),
                _ => Quaternion.identity
            };
        }

        private static Transform Marker(string name, Vector3 position)
        {
            GameObject marker = new GameObject(name);
            marker.transform.position = position;
            return marker.transform;
        }

        private static void RemoveChildColliders(GameObject root)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            foreach (Collider collider in colliders)
            {
                Object.Destroy(collider);
            }
        }

        private static void AddNavigationObstacle(GameObject root, Vector3 center, Vector3 size)
        {
            if (root == null)
            {
                return;
            }

            NavMeshObstacle obstacle = root.GetComponent<NavMeshObstacle>();
            if (obstacle == null)
            {
                obstacle = root.AddComponent<NavMeshObstacle>();
            }

            obstacle.shape = NavMeshObstacleShape.Box;
            obstacle.center = center;
            obstacle.size = size;
            obstacle.carving = true;
            obstacle.carveOnlyStationary = true;
        }

        private static void FitModelToWorldBox(GameObject model, Vector3 targetCenter, Vector3 targetSize)
        {
            if (!TryGetRendererBounds(model, out Bounds bounds))
            {
                return;
            }

            Vector3 size = bounds.size;
            if (size.x <= 0.001f || size.y <= 0.001f || size.z <= 0.001f)
            {
                return;
            }

            float scale = Mathf.Min(targetSize.x / size.x, targetSize.y / size.y, targetSize.z / size.z);
            model.transform.localScale *= scale;

            if (TryGetRendererBounds(model, out bounds))
            {
                model.transform.position += targetCenter - bounds.center;
            }
        }

        private static bool TryGetRendererBounds(GameObject model, out Bounds bounds)
        {
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
            bounds = default;
            bool hasBounds = false;

            foreach (Renderer renderer in renderers)
            {
                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            return hasBounds;
        }

        private static GameObject Panel(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            Image image = panel.AddComponent<Image>();
            image.color = color;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return panel;
        }

        private static Button Button(Transform parent, string label, Vector2 position)
        {
            GameObject buttonObject = Panel(parent, label + " Button", position, new Vector2(190f, 48f), new Color(0.18f, 0.45f, 0.52f));
            Button button = buttonObject.AddComponent<Button>();
            Text text = Text(buttonObject.transform, label + " Text", Vector2.zero, 20, TextAnchor.MiddleCenter);
            text.text = label;
            text.color = Color.white;
            text.rectTransform.sizeDelta = new Vector2(180f, 42f);
            return button;
        }

        private static Text Text(Transform parent, string name, Vector2 position, int size, TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = anchor;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.rectTransform.sizeDelta = new Vector2(900f, 70f);
            text.rectTransform.anchoredPosition = position;
            return text;
        }

        private static Sprite CreateCircleSprite()
        {
            const int size = 64;
            Texture2D texture = new Texture2D(size, size);
            Color clear = new Color(1f, 1f, 1f, 0f);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(size / 2f, size / 2f));
                    texture.SetPixel(x, y, d <= 28f && d >= 18f ? Color.white : clear);
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Material Mat(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            return material;
        }

        private static Material TexturedMat(Color color, string texturePath, Vector2 tiling)
        {
            Material material = Mat(color);
#if UNITY_EDITOR
            Texture2D texture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture != null)
            {
                SetPointFilter(texture);
                material.mainTexture = texture;
                material.mainTextureScale = tiling;
            }
#endif
            return material;
        }

#if UNITY_EDITOR
        private static void SetPointFilter(Texture2D texture)
        {
            if (texture == null)
            {
                return;
            }

            string path = UnityEditor.AssetDatabase.GetAssetPath(texture);
            UnityEditor.TextureImporter importer = UnityEditor.AssetImporter.GetAtPath(path) as UnityEditor.TextureImporter;
            if (importer != null && importer.filterMode != FilterMode.Point)
            {
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }

            texture.filterMode = FilterMode.Point;
        }
#endif

        private static void SetPrivate(object target, string fieldName, object value)
        {
            System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field?.SetValue(target, value);
        }
    }
}
