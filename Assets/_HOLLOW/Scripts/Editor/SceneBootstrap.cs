using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Hollow.Core;
using Hollow.Player;
using Hollow.Interaction;
using Hollow.Dialogue;
using Hollow.Story;
using Hollow.UI;

namespace Hollow.Editor
{
    /// <summary>
    /// Creates the first HOLLOW vertical-slice greybox. This is a scene
    /// authoring utility, not a substitute for Editor compilation/playtesting.
    /// </summary>
    public static class SceneBootstrap
    {
        private const string ScenePath = "Assets/_HOLLOW/Scenes/VerticalSlice.unity";
        private const string DataRoot = "Assets/_HOLLOW/Data/";

        [System.Serializable]
        private class EvidenceAssetData
        {
            public string id;
            public string title;
            public string bodyText;
            public bool isPlaceholder;
        }

        [MenuItem("HOLLOW/Bootstrap Vertical Slice Scene")]
        public static void Bootstrap()
        {
            if (File.Exists(ScenePath) || AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorUtility.DisplayDialog("HOLLOW", $"A scene already exists at {ScenePath}. It was not overwritten.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildEnvironment();
            var player = BuildPlayer();
            BuildPostOffice();
            BuildManagers(player);
            BuildUI();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError($"[HOLLOW] Failed to save scene at {ScenePath}.");
                return;
            }
            AssetDatabase.Refresh();
            Debug.Log($"[HOLLOW] Greybox scene created: {ScenePath}. Unity import, compilation and playtest are still required.");
            EditorUtility.DisplayDialog("HOLLOW",
                "VerticalSlice greybox created. This is an early playable-scene candidate, not a verified build. Check the Console and Bug_Risk_Register.md.",
                "OK");
        }

        private static GameObject Cube(string name, Vector3 position, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            return go;
        }

        private static void BuildEnvironment()
        {
            var sun = new GameObject("Directional Light (Overcast)");
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.7f;
            light.color = new Color(0.82f, 0.86f, 0.91f);
            sun.transform.rotation = Quaternion.Euler(38f, -28f, 0f);

            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.62f, 0.67f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.018f;
            RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.57f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Village Ground (Greybox)";
            ground.transform.localScale = new Vector3(12f, 1f, 12f);

            Cube("Mountain Road", new Vector3(0f, 0.02f, -19f), new Vector3(4f, 0.08f, 24f));
            Cube("Roadside Rock L", new Vector3(-3.2f, 0.45f, -17f), new Vector3(1.2f, 0.9f, 2.2f));
            Cube("Roadside Rock R", new Vector3(3.1f, 0.35f, -21f), new Vector3(1.0f, 0.7f, 2.8f));

            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0) ? -7f : 7f;
                float z = -3f + (i / 2) * 7f;
                var house = Cube($"Village House {i + 1} (Greybox)", new Vector3(x, 1.5f, z), new Vector3(4f, 3f, 4f));
                house.GetComponent<Renderer>().material.color = new Color(0.34f, 0.32f, 0.29f);
            }

            // Post office is assembled from walls so the entrance remains open.
            Cube("Post Office Floor", new Vector3(0f, 0.08f, 9f), new Vector3(9f, 0.16f, 8f));
            Cube("Post Office Back Wall", new Vector3(0f, 1.6f, 13f), new Vector3(9f, 3.2f, 0.25f));
            Cube("Post Office Left Wall", new Vector3(-4.5f, 1.6f, 9f), new Vector3(0.25f, 3.2f, 8f));
            Cube("Post Office Right Wall", new Vector3(4.5f, 1.6f, 9f), new Vector3(0.25f, 3.2f, 8f));
            Cube("Post Office Front Left", new Vector3(-3.2f, 1.6f, 5f), new Vector3(2.6f, 3.2f, 0.25f));
            Cube("Post Office Front Right", new Vector3(3.2f, 1.6f, 5f), new Vector3(2.6f, 3.2f, 0.25f));
            Cube("Post Office Roof", new Vector3(0f, 3.25f, 9f), new Vector3(9.2f, 0.25f, 8.2f));
            Cube("Post Office Counter", new Vector3(0f, 0.85f, 10.2f), new Vector3(5f, 1.5f, 0.8f));
            Cube("Notice Board", new Vector3(-3.8f, 1.9f, 11.5f), new Vector3(0.08f, 1.2f, 1.6f));
        }

        private static FirstPersonController BuildPlayer()
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, -27f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;

            var cameraGo = new GameObject("Player Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(player.transform, false);
            cameraGo.transform.localPosition = new Vector3(0f, 0.62f, 0f);
            var camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = 70f;
            cameraGo.AddComponent<AudioListener>();

            var controller = player.AddComponent<FirstPersonController>();
            SetRef(controller, "playerCamera", camera);
            return controller;
        }

        private static void BuildPostOffice()
        {
            var gopinath = new GameObject("Gopinath Sahu (NPC Placeholder)");
            gopinath.transform.position = new Vector3(0f, 0f, 11.4f);
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Gopinath Body";
            body.transform.SetParent(gopinath.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            var trigger = gopinath.AddComponent<GopinathDialogueTrigger>();
            SetRef(trigger, "dialogueJson", AssetDatabase.LoadAssetAtPath<TextAsset>(DataRoot + "Dialogue/Gopinath_FirstMeeting.json"));
            SetFloat(trigger, "interactionRange", 3.0f);

            CreateEvidence("Prakash Photograph", new Vector3(-1.1f, 1.65f, 9.5f),
                "Evidence/Prakash_Photograph.json", "collected_photograph");
            CreateEvidence("Prakash Message", new Vector3(1.1f, 1.65f, 9.5f),
                "Evidence/Prakash_Message_PLACEHOLDER.json", "collected_message");
        }

        private static void CreateEvidence(string name, Vector3 position, string assetPath, string flag)
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(DataRoot + assetPath);
            var data = asset != null ? JsonUtility.FromJson<EvidenceAssetData>(asset.text) : null;
            if (data == null)
            {
                Debug.LogError("[HOLLOW] Could not load evidence data: " + assetPath);
                return;
            }

            var root = new GameObject(name);
            root.transform.position = position;
            var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mesh.name = name + " Mesh";
            mesh.transform.SetParent(root.transform, false);
            mesh.transform.localScale = new Vector3(0.45f, 0.08f, 0.32f);
            var inspectable = root.AddComponent<InspectableObject>();
            SetString(inspectable, "evidenceId", data.id);
            SetString(inspectable, "evidenceTitle", data.title);
            SetString(inspectable, "evidenceBody", data.bodyText);
            SetString(inspectable, "storyFlagOnInspect", flag);
            SetBool(inspectable, "isPlaceholder", data.isPlaceholder);
            SetString(inspectable, "promptText", "Inspect " + data.title);
            SetFloat(inspectable, "interactionRange", 2.5f);
        }

        private static void BuildManagers(FirstPersonController player)
        {
            var manager = new GameObject("GameManager");
            manager.AddComponent<GameManager>();
            manager.AddComponent<SaveSystem>();
            manager.AddComponent<SceneTransitionManager>();

            var dialogue = new GameObject("DialogueManager");
            dialogue.AddComponent<DialogueManager>();

            var objectives = new GameObject("ObjectiveManager");
            var objectiveManager = objectives.AddComponent<ObjectiveManager>();
            SetRef(objectiveManager, "objectivesJson",
                AssetDatabase.LoadAssetAtPath<TextAsset>(DataRoot + "Objectives/VerticalSlice_Objectives.json"));

            var evidence = new GameObject("EvidenceManager");
            evidence.AddComponent<EvidenceManager>();
            var journal = new GameObject("JournalManager");
            journal.AddComponent<JournalManager>();
            var raycaster = new GameObject("InteractionRaycaster");
            var interaction = raycaster.AddComponent<InteractionRaycaster>();
            SetRef(interaction, "interactionCamera", player.GetComponentInChildren<Camera>());
        }

        private static void BuildUI()
        {
            var canvasGo = new GameObject("HOLLOW Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var hud = new GameObject("HUDManager");
            hud.transform.SetParent(canvasGo.transform, false);
            var hudManager = hud.AddComponent<HUDManager>();
            var prompt = CreateText(hud.transform, "Interaction Prompt", "[E] Interact",
                new Vector2(0.5f, 0.18f), new Vector2(0.5f, 0.18f), new Vector2(500f, 55f), 24f, TextAlignmentOptions.Center);
            var objective = CreateText(hud.transform, "Objective", "Return to the village",
                new Vector2(0.03f, 0.93f), new Vector2(0.03f, 0.93f), new Vector2(620f, 70f), 22f, TextAlignmentOptions.Left);
            var crosshair = CreateText(hud.transform, "Crosshair", "+",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, 30f), 24f, TextAlignmentOptions.Center).gameObject;
            var pausePanel = CreatePanel(canvasGo.transform, "Pause Panel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(520f, 220f));
            CreateText(pausePanel.transform, "Pause Text", "PAUSED\nPress ESC to resume",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(480f, 160f), 30f, TextAlignmentOptions.Center);
            pausePanel.SetActive(false);
            SetRef(hudManager, "promptText", prompt);
            SetRef(hudManager, "objectiveText", objective);
            SetRef(hudManager, "crosshair", crosshair);
            SetRef(hudManager, "pausePanel", pausePanel);

            var subtitle = new GameObject("SubtitleDisplay");
            subtitle.transform.SetParent(canvasGo.transform, false);
            var subtitleDisplay = subtitle.AddComponent<SubtitleDisplay>();
            var subtitlePanel = CreatePanel(canvasGo.transform, "Subtitle Panel",
                new Vector2(0.5f, 0.06f), new Vector2(0.5f, 0.06f), new Vector2(1250f, 150f));
            var speaker = CreateText(subtitlePanel.transform, "Speaker", "",
                new Vector2(0.05f, 0.68f), new Vector2(0.95f, 0.92f), new Vector2(0f, 0f), 22f, TextAlignmentOptions.Left);
            var subtitleBody = CreateText(subtitlePanel.transform, "Subtitle Text", "",
                new Vector2(0.05f, 0.12f), new Vector2(0.95f, 0.68f), new Vector2(0f, 0f), 26f, TextAlignmentOptions.Left);
            SetRef(subtitleDisplay, "speakerText", speaker);
            SetRef(subtitleDisplay, "bodyText", subtitleBody);
            SetRef(subtitleDisplay, "subtitlePanel", subtitlePanel);
            subtitlePanel.SetActive(false);

            var journal = new GameObject("JournalUI");
            journal.transform.SetParent(canvasGo.transform, false);
            var journalUI = journal.AddComponent<JournalUI>();
            var journalPanel = CreatePanel(canvasGo.transform, "Journal Panel",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1000f, 650f));
            CreateText(journalPanel.transform, "Journal Heading", "FIELD JOURNAL",
                new Vector2(0.06f, 0.84f), new Vector2(0.94f, 0.96f), Vector2.zero, 30f, TextAlignmentOptions.Left);
            var journalObjective = CreateText(journalPanel.transform, "Journal Objective", "",
                new Vector2(0.06f, 0.55f), new Vector2(0.94f, 0.82f), Vector2.zero, 23f, TextAlignmentOptions.TopLeft);
            var discoveries = CreateText(journalPanel.transform, "Discoveries", "No discoveries yet.",
                new Vector2(0.06f, 0.08f), new Vector2(0.94f, 0.5f), Vector2.zero, 21f, TextAlignmentOptions.TopLeft);
            SetRef(journalUI, "journalPanel", journalPanel);
            SetRef(journalUI, "objectiveText", journalObjective);
            SetRef(journalUI, "discoveriesText", discoveries);
            journalPanel.SetActive(false);

            var evidenceUIObject = new GameObject("EvidenceViewerUI");
            evidenceUIObject.transform.SetParent(canvasGo.transform, false);
            var evidenceUI = evidenceUIObject.AddComponent<EvidenceViewerUI>();
            var evidencePanel = CreatePanel(canvasGo.transform, "Evidence Panel",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1050f, 620f));
            var evidenceTitle = CreateText(evidencePanel.transform, "Evidence Title", "",
                new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.94f), Vector2.zero, 30f, TextAlignmentOptions.Left);
            var evidenceBody = CreateText(evidencePanel.transform, "Evidence Body", "",
                new Vector2(0.06f, 0.22f), new Vector2(0.94f, 0.74f), Vector2.zero, 23f, TextAlignmentOptions.TopLeft);
            var placeholder = CreateText(evidencePanel.transform, "Placeholder Label", "",
                new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.18f), Vector2.zero, 16f, TextAlignmentOptions.Left);
            SetRef(evidenceUI, "viewerPanel", evidencePanel);
            SetRef(evidenceUI, "titleText", evidenceTitle);
            SetRef(evidenceUI, "bodyText", evidenceBody);
            SetRef(evidenceUI, "placeholderLabel", placeholder);
            evidencePanel.SetActive(false);

            // Keep the UI hierarchy and input module in the saved scene.
            EditorUtility.SetDirty(canvasGo);
            EditorUtility.SetDirty(eventSystem);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = new Color(0.035f, 0.045f, 0.055f, 0.88f);
            return panel;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string value,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            if (size != Vector2.zero) rect.sizeDelta = size;
            var text = go.GetComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.enableWordWrapping = true;
            return text;
        }

        private static void SetRef(Object target, string property, Object value)
        {
            if (target == null || value == null) return;
            var serialized = new SerializedObject(target);
            var item = serialized.FindProperty(property);
            if (item != null) item.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetString(Object target, string property, string value)
        {
            var serialized = new SerializedObject(target);
            var item = serialized.FindProperty(property);
            if (item != null) item.stringValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string property, float value)
        {
            var serialized = new SerializedObject(target);
            var item = serialized.FindProperty(property);
            if (item != null) item.floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string property, bool value)
        {
            var serialized = new SerializedObject(target);
            var item = serialized.FindProperty(property);
            if (item != null) item.boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
