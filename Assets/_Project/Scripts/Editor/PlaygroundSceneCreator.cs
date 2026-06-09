using PatronsCollab.Bootstrap;
using PatronsCollab.Input;
using PatronsCollab.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PatronsCollab.Editor
{
    public static class PlaygroundSceneCreator
    {
        const string ScenePath = "Assets/_Project/Scenes/Main.unity";
        const string InputActionsPath = "Assets/_Project/Input/PlayerInputActions.inputactions";

        [MenuItem("Patrons Collab/Create Playground Scene")]
        public static void CreatePlaygroundScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            CreateGround();
            var player = CreatePlayer();
            CreateCamera(player);
            CreateBootstrap(player);

            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);

            var buildScenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            EditorBuildSettings.scenes = buildScenes;

            Debug.Log($"Playground scene saved to {ScenePath}");
        }

        static void CreateLighting()
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        static void CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(4f, 1f, 4f);
        }

        static GameObject CreatePlayer()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1f, 0f);

            Object.DestroyImmediate(player.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(player.GetComponent<MeshFilter>());

            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.35f;
            controller.center = Vector3.zero;

            var inputReader = player.AddComponent<PlayerInputReader>();
            var inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            var serializedInput = new SerializedObject(inputReader);
            serializedInput.FindProperty("inputActions").objectReferenceValue = inputAsset;
            serializedInput.ApplyModifiedPropertiesWithoutUndo();

            player.AddComponent<ThirdPersonMotor>();
            return player;
        }

        static void CreateCamera(GameObject player)
        {
            var motor = player.GetComponent<ThirdPersonMotor>();
            var pivot = motor.CameraPivot;

            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.AddComponent<Camera>();
            camera.nearClipPlane = 0.1f;
            cameraGo.AddComponent<AudioListener>();

            var follow = cameraGo.AddComponent<ThirdPersonCamera>();
            var serializedCamera = new SerializedObject(follow);
            serializedCamera.FindProperty("target").objectReferenceValue = pivot;
            serializedCamera.ApplyModifiedPropertiesWithoutUndo();

            cameraGo.transform.position = pivot.position + new Vector3(0f, 0f, -4f);
            cameraGo.transform.LookAt(pivot);
        }

        static void CreateBootstrap(GameObject player)
        {
            var bootstrapGo = new GameObject("GameBootstrap");
            var bootstrap = bootstrapGo.AddComponent<GameBootstrap>();
            var camera = Object.FindFirstObjectByType<ThirdPersonCamera>();
            var motor = player.GetComponent<ThirdPersonMotor>();

            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("player").objectReferenceValue = motor;
            serialized.FindProperty("followCamera").objectReferenceValue = camera;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
