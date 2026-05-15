using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class HuangHomeGenerator
{
    private const string AssetRoot = "Assets/generated_3d";
    private const string MaterialRoot = AssetRoot + "/CleanMaterials";
    private const string ScenePath = "Assets/Scenes/HuangHome3D.unity";
    private const string StampPath = AssetRoot + "/Generated/.huang_home_clean_v1";

    private const float WallHeight = 2.8f;
    private const float WallThickness = 0.16f;
    private const float FloorThickness = 0.035f;
    private const float DoorHeight = 2.08f;
    private const float DoorThickness = 0.055f;
    private const float WindowBottom = 0.86f;
    private const float WindowHeight = 1.08f;
    // Coordinates are meters converted from the detected wall mask bbox.
    // The plan's bottom dimension is 3335 + 2876 + 3319 = 9530mm.
    private const float PlanDepthMeters = 9.62f;

    private struct RectDef
    {
        public string Name;
        public float X0, Z0, X1, Z1;

        public RectDef(string name, float x0, float z0, float x1, float z1)
        {
            Name = name;
            X0 = x0;
            Z0 = z0;
            X1 = x1;
            Z1 = z1;
        }
    }

    private struct OpeningDef
    {
        public string Name;
        public float X, Z, Width, Yaw;
        public bool IsDoor;

        public OpeningDef(string name, float x, float z, float width, float yaw, bool isDoor)
        {
            Name = name;
            X = x;
            Z = z;
            Width = width;
            Yaw = yaw;
            IsDoor = isDoor;
        }
    }

    [InitializeOnLoadMethod]
    private static void AutoBuildOnce()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            if (File.Exists(StampPath) && File.Exists(ScenePath))
            {
                return;
            }

            RebuildCleanScene();
            Directory.CreateDirectory(Path.GetDirectoryName(StampPath));
            File.WriteAllText(StampPath, System.DateTime.Now.ToString("O"));
            AssetDatabase.Refresh();
        };
    }

    [MenuItem("Tools/Huang Home/Rebuild Clean 3D Scene")]
    public static void RebuildCleanScene()
    {
        Directory.CreateDirectory(MaterialRoot);

        Material floorMat = Mat("Clean_Floor", new Color(0.78f, 0.76f, 0.70f, 1f));
        Material wetFloorMat = Mat("Clean_Wet_Floor", new Color(0.62f, 0.72f, 0.76f, 1f));
        Material wallMat = Mat("Clean_Wall", new Color(0.86f, 0.84f, 0.78f, 1f));
        Material exteriorWallMat = Mat("Clean_Exterior_Wall", new Color(0.74f, 0.72f, 0.66f, 1f));
        Material doorMat = Mat("Clean_Door", new Color(0.50f, 0.30f, 0.16f, 1f));
        Material windowMat = Mat("Clean_Window", new Color(0.25f, 0.62f, 0.86f, 0.55f));
        Material frameMat = Mat("Clean_Dark_Frame", new Color(0.12f, 0.12f, 0.11f, 1f));
        Material darkWoodMat = Mat("NewChinese_Dark_Wood", new Color(0.20f, 0.11f, 0.06f, 1f));
        Material warmWoodMat = Mat("NewChinese_Warm_Wood", new Color(0.55f, 0.36f, 0.18f, 1f));
        Material fabricMat = Mat("NewChinese_Linen_Fabric", new Color(0.64f, 0.60f, 0.52f, 1f));
        Material accentMat = Mat("NewChinese_Muted_Red_Accent", new Color(0.46f, 0.08f, 0.06f, 1f));
        Material stoneMat = Mat("NewChinese_Light_Stone", new Color(0.70f, 0.69f, 0.64f, 1f));
        Material plantMat = Mat("NewChinese_Plant_Green", new Color(0.16f, 0.34f, 0.18f, 1f));

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("Huang Home Clean Model");

        BuildFloors(root.transform, floorMat, wetFloorMat);
        BuildWalls(root.transform, wallMat, exteriorWallMat);
        BuildDoorsAndWindows(root.transform, doorMat, windowMat, frameMat);
        BuildFurniture(root.transform, darkWoodMat, warmWoodMat, fabricMat, accentMat, stoneMat, plantMat);
        BuildPlayerCameraAndLight(root.transform);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true),
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated clean semantic model: " + ScenePath);
    }

    private static void BuildFloors(Transform parent, Material floorMat, Material wetFloorMat)
    {
        GameObject floors = new GameObject("Floor clipped to apartment footprint");
        floors.transform.SetParent(parent, false);

        // Slight overlaps avoid top-view cracks, while keeping the slab inside the apartment footprint.
        RectDef[] floorZones =
        {
            new RectDef("Bedroom C floor", 1.66f, 1.82f, 4.56f, 4.30f),
            new RectDef("Bathroom floor base", 4.58f, 1.94f, 6.11f, 4.30f),
            new RectDef("North balcony floor", 4.56f, 0.00f, 5.66f, 1.82f),
            new RectDef("Kitchen floor", 5.66f, 0.00f, 8.17f, 2.57f),
            new RectDef("Living room main floor", 6.11f, 2.45f, 9.53f, 9.39f),
            new RectDef("Central hall floor", 3.20f, 4.30f, 6.24f, 5.60f),
            new RectDef("Bedroom A floor", 0.00f, 4.30f, 3.44f, 7.97f),
            new RectDef("Bedroom B floor", 3.20f, 5.47f, 6.24f, 8.51f),
            new RectDef("Living south extension floor", 5.99f, 8.27f, 9.53f, 9.62f),
        };

        foreach (RectDef zone in floorZones)
        {
            AddRect(zone.Name, zone, FloorThickness, -FloorThickness * 0.5f, floorMat, floors.transform);
        }

        AddRect("Bathroom wet floor finish", new RectDef("Bathroom wet floor finish", 4.58f, 1.94f, 6.11f, 4.30f), 0.006f, 0.003f, wetFloorMat, floors.transform);
    }

    private static void BuildWalls(Transform parent, Material wallMat, Material exteriorWallMat)
    {
        GameObject walls = new GameObject("Clean aligned walls - merged wall segments");
        walls.transform.SetParent(parent, false);

        // Wall segments converted from the detected horizontal/vertical strokes.
        H("North exterior wall", 4.56f, 8.17f, 0.12f, exteriorWallMat, walls.transform);
        V("North balcony/room divider", 5.66f, 0.00f, 1.00f, wallMat, walls.transform);
        V("Kitchen east exterior", 8.06f, 0.00f, 2.57f, exteriorWallMat, walls.transform);

        H("Entry upper wall left", 7.94f, 8.33f, 1.62f, exteriorWallMat, walls.transform);
        H("Entry upper wall right", 9.07f, 9.54f, 1.62f, exteriorWallMat, walls.transform);
        V("East exterior wall", 9.42f, 1.50f, 9.62f, exteriorWallMat, walls.transform);

        H("Bedroom C north wall", 1.65f, 4.99f, 1.94f, exteriorWallMat, walls.transform);
        H("Bathroom north wall", 5.44f, 6.24f, 2.00f, wallMat, walls.transform);
        H("Kitchen lower wall", 7.09f, 8.06f, 2.50f, wallMat, walls.transform);

        V("Bedroom C west upper", 1.76f, 1.82f, 2.28f, exteriorWallMat, walls.transform);
        V("Bedroom C west lower", 1.76f, 3.77f, 4.53f, exteriorWallMat, walls.transform);
        V("Bedroom C / bath divider", 4.64f, 1.94f, 4.53f, wallMat, walls.transform);
        V("Bathroom east wall", 6.17f, 1.94f, 4.53f, wallMat, walls.transform);

        H("Living upper west wall", 0.00f, 3.26f, 4.42f, wallMat, walls.transform);
        H("Bedroom B north wall", 4.26f, 6.24f, 5.60f, wallMat, walls.transform);
        V("West exterior wall", 0.12f, 4.30f, 7.97f, exteriorWallMat, walls.transform);
        V("Bedroom A/B divider", 3.33f, 5.47f, 8.51f, wallMat, walls.transform);
        V("Bedroom B/east wall", 6.11f, 5.55f, 9.62f, wallMat, walls.transform);

        H("Bedroom A south wall left", 0.00f, 0.84f, 7.86f, exteriorWallMat, walls.transform);
        H("Bedroom A south wall right", 2.17f, 3.45f, 7.86f, exteriorWallMat, walls.transform);
        H("Bedroom B south wall left", 3.21f, 4.10f, 8.39f, wallMat, walls.transform);
        H("Bedroom B south wall right", 5.33f, 6.24f, 8.39f, wallMat, walls.transform);
        H("South balcony exterior left", 5.99f, 6.73f, 9.50f, exteriorWallMat, walls.transform);
        H("South balcony exterior right", 8.66f, 9.54f, 9.50f, exteriorWallMat, walls.transform);
    }

    private static void BuildDoorsAndWindows(Transform parent, Material doorMat, Material windowMat, Material frameMat)
    {
        GameObject openings = new GameObject("Semantic doors and windows");
        openings.transform.SetParent(parent, false);

        OpeningDef[] doors =
        {
            new OpeningDef("Entry door - visible door gap", 8.70f, 1.62f, 0.72f, 0f, true),
            new OpeningDef("Bedroom C door", 4.10f, 4.42f, 0.86f, 0f, true),
            new OpeningDef("Bathroom door", 5.15f, 4.42f, 0.78f, 0f, true),
            new OpeningDef("Bedroom B door", 6.11f, 5.10f, 0.82f, 90f, true),
            new OpeningDef("Bedroom A door", 3.33f, 4.78f, 0.86f, 90f, true),
            new OpeningDef("Bedroom A balcony sliding door", 1.50f, 7.86f, 1.20f, 0f, true),
            new OpeningDef("Bedroom B balcony sliding door", 4.70f, 8.39f, 1.05f, 0f, true),
        };

        OpeningDef[] windows =
        {
            new OpeningDef("Bedroom C west window", 1.76f, 3.00f, 1.25f, 90f, false),
            new OpeningDef("Kitchen north window", 6.80f, 0.12f, 1.45f, 0f, false),
            new OpeningDef("East entry window", 9.42f, 2.70f, 1.15f, 90f, false),
            new OpeningDef("East living window", 9.42f, 6.00f, 1.65f, 90f, false),
            new OpeningDef("Bedroom A south window", 1.50f, 7.86f, 1.20f, 0f, false),
            new OpeningDef("Bedroom B balcony window", 4.70f, 8.39f, 1.05f, 0f, false),
            new OpeningDef("South balcony window", 7.70f, 9.50f, 1.55f, 0f, false),
        };

        foreach (OpeningDef door in doors)
        {
            AddInteractiveDoor(door, doorMat, frameMat, openings.transform);
        }

        foreach (OpeningDef window in windows)
        {
            AddWindow(window, windowMat, frameMat, openings.transform);
        }
    }

    private static void AddInteractiveDoor(OpeningDef door, Material doorMat, Material frameMat, Transform parent)
    {
        GameObject hinge = new GameObject(door.Name + " hinge");
        hinge.transform.SetParent(parent, false);
        hinge.transform.localPosition = door.Yaw == 0f
            ? P(door.X - door.Width * 0.5f, 0f, door.Z)
            : P(door.X, 0f, door.Z - door.Width * 0.5f);
        hinge.transform.localRotation = Quaternion.Euler(0f, ToUnityYaw(door.Yaw), 0f);
        Component interactable = hinge.AddComponent(System.Type.GetType("DoorInteractable, Assembly-CSharp"));
        if (interactable != null)
        {
            SerializedObject serializedDoor = new SerializedObject(interactable);
            serializedDoor.FindProperty("openAngle").floatValue = 88f;
            serializedDoor.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject panel = AddBox(
            door.Name + " panel",
            new Vector3(door.Width * 0.5f, DoorHeight * 0.5f, 0f),
            new Vector3(door.Width, DoorHeight, DoorThickness),
            0f,
            doorMat,
            hinge.transform
        );

        AddBox(
            door.Name + " dark side trim",
            new Vector3(door.Width * 0.5f, DoorHeight + 0.035f, 0f),
            new Vector3(door.Width + 0.08f, 0.07f, DoorThickness + 0.035f),
            0f,
            frameMat,
            hinge.transform
        );

        GameObject arc = new GameObject(door.Name + " swing arc");
        arc.transform.SetParent(parent, false);
        arc.transform.localPosition = hinge.transform.localPosition + new Vector3(0f, 0.035f, 0f);
        arc.transform.localRotation = Quaternion.Euler(0f, ToUnityYaw(door.Yaw), 0f);

        LineRenderer line = arc.AddComponent<LineRenderer>();
        line.sharedMaterial = frameMat;
        line.useWorldSpace = false;
        line.widthMultiplier = 0.025f;
        line.positionCount = 20;
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = Mathf.Lerp(0f, 90f, i / (line.positionCount - 1f)) * Mathf.Deg2Rad;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * door.Width, 0f, Mathf.Sin(angle) * door.Width));
        }
    }

    private static void AddWindow(OpeningDef window, Material windowMat, Material frameMat, Transform parent)
    {
        Vector3 glassSize = window.Yaw == 0f
            ? new Vector3(window.Width, WindowHeight, 0.045f)
            : new Vector3(0.045f, WindowHeight, window.Width);
        AddBox(window.Name + " glass", P(window.X, WindowBottom + WindowHeight * 0.5f, window.Z), glassSize, 0f, windowMat, parent);

        Vector3 frameSize = window.Yaw == 0f
            ? new Vector3(window.Width + 0.10f, 0.06f, 0.07f)
            : new Vector3(0.07f, 0.06f, window.Width + 0.10f);
        AddBox(window.Name + " lower frame", P(window.X, WindowBottom, window.Z), frameSize, 0f, frameMat, parent);
        AddBox(window.Name + " upper frame", P(window.X, WindowBottom + WindowHeight, window.Z), frameSize, 0f, frameMat, parent);
    }

    private static void BuildFurniture(Transform parent, Material darkWood, Material warmWood, Material fabric, Material accent, Material stone, Material plant)
    {
        GameObject furniture = new GameObject("New Chinese style furniture layout");
        furniture.transform.SetParent(parent, false);

        // Living room: real-world sized sofa/tea table/TV console, leaving a 900mm+ walking path.
        AddBox("Living room 2.2m linen sofa cushion", P(4.45f, 0.48f, 6.95f), new Vector3(2.20f, 0.42f, 0.86f), 0f, fabric, furniture.transform);
        AddBox("Living room 2.2m sofa dark wood base", P(4.45f, 0.20f, 6.95f), new Vector3(2.28f, 0.22f, 0.92f), 0f, darkWood, furniture.transform);
        AddBox("Living room sofa back", P(4.45f, 0.82f, 7.40f), new Vector3(2.28f, 0.72f, 0.12f), 0f, darkWood, furniture.transform);
        AddBox("Living room 1.2m tea table", P(5.90f, 0.22f, 6.65f), new Vector3(1.20f, 0.22f, 0.60f), 0f, darkWood, furniture.transform);
        AddBox("Living room tea table stone top", P(5.90f, 0.36f, 6.65f), new Vector3(1.26f, 0.06f, 0.66f), 0f, stone, furniture.transform);
        AddBox("Living room 1.8m TV console", P(8.75f, 0.28f, 6.45f), new Vector3(0.38f, 0.48f, 1.80f), 0f, darkWood, furniture.transform);
        AddBox("Living room wood screen panel", P(8.93f, 1.18f, 6.45f), new Vector3(0.05f, 1.35f, 1.95f), 0f, warmWood, furniture.transform);
        AddBox("Muted red 2.0m rug", P(5.65f, 0.026f, 6.65f), new Vector3(2.00f, 0.018f, 1.35f), 0f, accent, furniture.transform);

        // Dining: compact round table suitable for a small dining corner near the living room.
        AddBox("900mm round dining table top", P(7.45f, 0.74f, 4.15f), new Vector3(0.90f, 0.08f, 0.90f), 0f, darkWood, furniture.transform);
        AddBox("Dining table pedestal", P(7.45f, 0.36f, 4.15f), new Vector3(0.24f, 0.70f, 0.24f), 0f, darkWood, furniture.transform);
        AddDiningChair("Dining chair west", P(6.82f, 0f, 4.15f), 90f, fabric, darkWood, furniture.transform);
        AddDiningChair("Dining chair east", P(8.08f, 0f, 4.15f), -90f, fabric, darkWood, furniture.transform);
        AddDiningChair("Dining chair south", P(7.45f, 0f, 4.78f), 180f, fabric, darkWood, furniture.transform);

        // Kitchen: cabinet, refrigerator and counter only. No bed or bedroom furniture in this room.
        AddBox("Kitchen refrigerator", P(6.18f, 0.95f, 0.78f), new Vector3(0.65f, 1.90f, 0.62f), 0f, warmWood, furniture.transform);
        AddBox("Kitchen tall storage cabinet", P(7.20f, 1.10f, 0.62f), new Vector3(0.75f, 2.20f, 0.46f), 0f, warmWood, furniture.transform);

        AddBed("Bedroom B 1.35m bed", P(4.75f, 0f, 6.90f), 1.35f, 2.00f, 0f, darkWood, fabric, furniture.transform);
        AddBox("Bedroom B 600mm wardrobe", P(5.70f, 1.15f, 7.25f), new Vector3(0.55f, 2.30f, 1.10f), 0f, warmWood, furniture.transform);
        AddBox("Bedroom B 1m writing desk", P(3.85f, 0.38f, 5.85f), new Vector3(1.00f, 0.10f, 0.50f), 0f, darkWood, furniture.transform);
        AddDiningChair("Bedroom B desk chair", P(3.85f, 0f, 6.32f), 0f, fabric, darkWood, furniture.transform);

        AddBed("Bedroom A 1.5m bed", P(1.55f, 0f, 6.05f), 1.50f, 2.00f, 90f, darkWood, fabric, furniture.transform);
        AddBox("Bedroom A 600mm wardrobe", P(2.80f, 1.15f, 6.55f), new Vector3(0.55f, 2.30f, 1.20f), 0f, warmWood, furniture.transform);
        AddBox("Bedroom A low cabinet", P(1.60f, 0.28f, 4.70f), new Vector3(1.20f, 0.45f, 0.38f), 0f, darkWood, furniture.transform);

        // Kitchen and bath large fixtures in realistic depths.
        AddBox("Kitchen 600mm counter north", P(6.85f, 0.45f, 0.55f), new Vector3(1.85f, 0.90f, 0.60f), 0f, stone, furniture.transform);
        AddBox("Kitchen 600mm counter east", P(7.75f, 0.45f, 1.35f), new Vector3(0.60f, 0.90f, 1.35f), 0f, stone, furniture.transform);
        AddBox("Kitchen upper cabinets", P(6.85f, 1.72f, 0.38f), new Vector3(1.75f, 0.62f, 0.34f), 0f, darkWood, furniture.transform);
        AddBox("Bathroom vanity 700mm", P(5.10f, 0.43f, 2.40f), new Vector3(0.70f, 0.86f, 0.48f), 0f, stone, furniture.transform);
        AddBox("Bathroom shower glass", P(5.70f, 1.00f, 3.30f), new Vector3(0.05f, 1.70f, 0.80f), 0f, stone, furniture.transform);

        AddBox("Entry wall-mounted shoe cabinet", P(9.22f, 0.55f, 2.28f), new Vector3(0.28f, 1.10f, 0.90f), 0f, darkWood, furniture.transform);
        AddBox("Balcony plant stand", P(7.80f, 0.50f, 8.85f), new Vector3(0.34f, 1.00f, 0.34f), 0f, plant, furniture.transform);
    }

    private static void AddBed(string name, Vector3 basePos, float width, float length, float yaw, Material wood, Material fabric, Transform parent)
    {
        AddBox(name + " dark wood platform", new Vector3(basePos.x, 0.16f, basePos.z), new Vector3(width, 0.32f, length), yaw, wood, parent);
        AddBox(name + " linen mattress", new Vector3(basePos.x, 0.42f, basePos.z), new Vector3(width - 0.08f, 0.24f, length - 0.10f), yaw, fabric, parent);
        Vector3 headboardPosition = LocalOffset(basePos, yaw, 0f, -length * 0.5f + 0.06f, 0.72f);
        AddBox(name + " headboard", headboardPosition, new Vector3(width + 0.10f, 0.92f, 0.12f), yaw, wood, parent);
    }

    private static void AddDiningChair(string name, Vector3 basePos, float yaw, Material fabric, Material wood, Transform parent)
    {
        AddBox(name + " seat", new Vector3(basePos.x, 0.26f, basePos.z), new Vector3(0.46f, 0.12f, 0.46f), yaw, fabric, parent);
        Vector3 backPosition = LocalOffset(basePos, yaw, 0f, -0.23f, 0.62f);
        AddBox(name + " back", backPosition, new Vector3(0.46f, 0.70f, 0.08f), yaw, wood, parent);
    }

    private static Vector3 LocalOffset(Vector3 origin, float yaw, float localX, float localZ, float y)
    {
        float rad = ToUnityYaw(yaw) * Mathf.Deg2Rad;
        float sin = Mathf.Sin(rad);
        float cos = Mathf.Cos(rad);
        return new Vector3(origin.x + localX * cos - localZ * sin, y, origin.z + localX * sin + localZ * cos);
    }

    private static void BuildPlayerCameraAndLight(Transform parent)
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.68f, 0.69f, 0.70f, 1f);

        GameObject light = new GameObject("Directional Light");
        light.transform.SetParent(parent, false);
        light.transform.rotation = Quaternion.Euler(52f, -36f, 0f);
        Light l = light.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 1.25f;

        GameObject player = new GameObject("First Person Player");
        player.transform.SetParent(parent, false);
        player.transform.position = P(6.95f, 0.08f, 2.18f);
        player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.72f;
        controller.radius = 0.24f;
        controller.center = new Vector3(0f, 0.86f, 0f);

        GameObject camera = new GameObject("Player Camera");
        camera.transform.SetParent(player.transform, false);
        camera.transform.localPosition = new Vector3(0f, 1.58f, 0f);
        Camera c = camera.AddComponent<Camera>();
        c.tag = "MainCamera";
        c.fieldOfView = 68f;
        c.nearClipPlane = 0.03f;
        c.farClipPlane = 80f;

        Component fp = player.AddComponent(System.Type.GetType("FirstPersonHomeController, Assembly-CSharp"));
        if (fp != null)
        {
            SerializedObject serializedController = new SerializedObject(fp);
            serializedController.FindProperty("playerCamera").objectReferenceValue = c;
            serializedController.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void H(string name, float x0, float x1, float z, Material mat, Transform parent)
    {
        AddBox(name, new Vector3((x0 + x1) * 0.5f, WallHeight * 0.5f, Fz(z)), new Vector3(Mathf.Abs(x1 - x0), WallHeight, WallThickness), 0f, mat, parent);
    }

    private static void V(string name, float x, float z0, float z1, Material mat, Transform parent)
    {
        AddBox(name, new Vector3(x, WallHeight * 0.5f, Fz((z0 + z1) * 0.5f)), new Vector3(WallThickness, WallHeight, Mathf.Abs(z1 - z0)), 0f, mat, parent);
    }

    private static void AddRect(string name, RectDef rect, float height, float y, Material mat, Transform parent)
    {
        Vector3 center = new Vector3((rect.X0 + rect.X1) * 0.5f, y, Fz((rect.Z0 + rect.Z1) * 0.5f));
        Vector3 size = new Vector3(Mathf.Abs(rect.X1 - rect.X0), height, Mathf.Abs(rect.Z1 - rect.Z0));
        AddBox(name, center, size, 0f, mat, parent);
    }

    private static Vector3 P(float x, float y, float z)
    {
        return new Vector3(x, y, Fz(z));
    }

    private static float Fz(float z)
    {
        return PlanDepthMeters - z;
    }

    private static float ToUnityYaw(float yaw)
    {
        return -yaw;
    }

    private static GameObject AddBox(string name, Vector3 position, Vector3 scale, float yaw, Material mat, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localRotation = Quaternion.Euler(0f, ToUnityYaw(yaw), 0f);
        obj.transform.localScale = scale;
        MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        return obj;
    }

    private static Material Mat(string name, Color color)
    {
        string path = MaterialRoot + "/" + name + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(mat, path);
        }

        mat.shader = Shader.Find("Standard");
        mat.color = color;
        if (color.a < 0.99f)
        {
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
        else
        {
            mat.SetFloat("_Mode", 0f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = -1;
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }
}
