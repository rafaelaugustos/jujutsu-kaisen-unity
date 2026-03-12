using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Bootstraps the entire scene procedurally:
/// - Terrain with grass-like material
/// - Procedural humanoid character (Megumi-inspired)
/// - Third-person camera
/// - Lighting and atmosphere
///
/// Attach this to an empty GameObject in the scene.
/// </summary>
public class GameSetup : MonoBehaviour
{
    void Awake()
    {
        CreateSkybox();
        CreateTerrain();
        CreateEnvironmentObjects();
        GameObject player = CreatePlayer();
        CreateCamera(player.transform);
        CreateLighting();
        CreateAtmosphere();
    }

    // =========================================================
    // TERRAIN
    // =========================================================

    private void CreateTerrain()
    {
        // Main ground plane
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(30f, 1f, 30f);
        ground.layer = LayerMask.NameToLayer("Default");

        var renderer = ground.GetComponent<Renderer>();
        Material groundMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        groundMat.color = new Color(0.15f, 0.22f, 0.12f); // Dark grass green
        groundMat.SetFloat("_Smoothness", 0.1f);
        renderer.material = groundMat;

        // Add some variation — second darker plane slightly below for depth
        GameObject groundDark = GameObject.CreatePrimitive(PrimitiveType.Plane);
        groundDark.name = "GroundDark";
        groundDark.transform.position = new Vector3(0, -0.01f, 0);
        groundDark.transform.localScale = new Vector3(35f, 1f, 35f);
        var darkRenderer = groundDark.GetComponent<Renderer>();
        Material darkMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        darkMat.color = new Color(0.08f, 0.12f, 0.06f);
        darkRenderer.material = darkMat;

        // Path (lighter strip)
        GameObject path = GameObject.CreatePrimitive(PrimitiveType.Plane);
        path.name = "Path";
        path.transform.position = new Vector3(0, 0.005f, 0);
        path.transform.localScale = new Vector3(1.5f, 1f, 30f);
        var pathRenderer = path.GetComponent<Renderer>();
        Material pathMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        pathMat.color = new Color(0.35f, 0.3f, 0.2f); // Dirt path
        pathMat.SetFloat("_Smoothness", 0.05f);
        pathRenderer.material = pathMat;
    }

    // =========================================================
    // ENVIRONMENT OBJECTS (trees, rocks, etc.)
    // =========================================================

    private void CreateEnvironmentObjects()
    {
        // Trees (cylinder trunk + sphere canopy)
        Vector3[] treePositions = {
            new Vector3(-8, 0, -5), new Vector3(-12, 0, 3), new Vector3(-6, 0, 15),
            new Vector3(10, 0, -8), new Vector3(14, 0, 5), new Vector3(8, 0, 20),
            new Vector3(-15, 0, -15), new Vector3(18, 0, -12), new Vector3(-10, 0, 25),
            new Vector3(5, 0, -20), new Vector3(-20, 0, 10), new Vector3(12, 0, 18),
        };

        foreach (var pos in treePositions)
        {
            float height = Random.Range(3f, 6f);
            float canopySize = Random.Range(1.5f, 3f);
            CreateTree(pos, height, canopySize);
        }

        // Rocks
        Vector3[] rockPositions = {
            new Vector3(-3, 0, 8), new Vector3(5, 0, -3), new Vector3(-7, 0, -12),
            new Vector3(15, 0, 10), new Vector3(-18, 0, -5), new Vector3(9, 0, -15),
        };

        foreach (var pos in rockPositions)
        {
            float scale = Random.Range(0.5f, 1.5f);
            CreateRock(pos, scale);
        }

        // Torii gate (iconic Japanese gate)
        CreateToriiGate(new Vector3(0, 0, 10));
    }

    private void CreateTree(Vector3 position, float height, float canopySize)
    {
        GameObject tree = new GameObject("Tree");
        tree.transform.position = position;

        // Trunk
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.transform.parent = tree.transform;
        trunk.transform.localPosition = new Vector3(0, height / 2f, 0);
        trunk.transform.localScale = new Vector3(0.3f, height / 2f, 0.3f);

        Material trunkMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        trunkMat.color = new Color(0.25f, 0.15f, 0.08f);
        trunk.GetComponent<Renderer>().material = trunkMat;

        // Canopy
        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        canopy.transform.parent = tree.transform;
        canopy.transform.localPosition = new Vector3(0, height + canopySize * 0.3f, 0);
        canopy.transform.localScale = Vector3.one * canopySize;

        Material canopyMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        float g = Random.Range(0.2f, 0.4f);
        canopyMat.color = new Color(0.05f, g, 0.05f);
        canopy.GetComponent<Renderer>().material = canopyMat;

        // Second canopy blob for volume
        GameObject canopy2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        canopy2.transform.parent = tree.transform;
        canopy2.transform.localPosition = new Vector3(
            Random.Range(-0.5f, 0.5f),
            height + canopySize * 0.1f,
            Random.Range(-0.5f, 0.5f)
        );
        canopy2.transform.localScale = Vector3.one * canopySize * 0.7f;
        canopy2.GetComponent<Renderer>().material = canopyMat;
    }

    private void CreateRock(Vector3 position, float scale)
    {
        GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rock.name = "Rock";
        rock.transform.position = position + Vector3.up * scale * 0.3f;
        rock.transform.localScale = new Vector3(scale * 1.3f, scale * 0.7f, scale);
        rock.transform.rotation = Quaternion.Euler(
            Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f)
        );

        Material rockMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        float gray = Random.Range(0.25f, 0.4f);
        rockMat.color = new Color(gray, gray * 0.95f, gray * 0.9f);
        rockMat.SetFloat("_Smoothness", 0.15f);
        rock.GetComponent<Renderer>().material = rockMat;
    }

    private void CreateToriiGate(Vector3 position)
    {
        GameObject gate = new GameObject("ToriiGate");
        gate.transform.position = position;

        Material toriiMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        toriiMat.color = new Color(0.7f, 0.1f, 0.05f); // Traditional red

        // Left pillar
        GameObject leftPillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        leftPillar.transform.parent = gate.transform;
        leftPillar.transform.localPosition = new Vector3(-2f, 3f, 0);
        leftPillar.transform.localScale = new Vector3(0.3f, 3f, 0.3f);
        leftPillar.GetComponent<Renderer>().material = toriiMat;

        // Right pillar
        GameObject rightPillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rightPillar.transform.parent = gate.transform;
        rightPillar.transform.localPosition = new Vector3(2f, 3f, 0);
        rightPillar.transform.localScale = new Vector3(0.3f, 3f, 0.3f);
        rightPillar.GetComponent<Renderer>().material = toriiMat;

        // Top beam
        GameObject topBeam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        topBeam.transform.parent = gate.transform;
        topBeam.transform.localPosition = new Vector3(0, 6.2f, 0);
        topBeam.transform.localScale = new Vector3(5.5f, 0.35f, 0.5f);
        topBeam.GetComponent<Renderer>().material = toriiMat;

        // Lower beam
        GameObject lowerBeam = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lowerBeam.transform.parent = gate.transform;
        lowerBeam.transform.localPosition = new Vector3(0, 5.2f, 0);
        lowerBeam.transform.localScale = new Vector3(4.5f, 0.2f, 0.35f);
        lowerBeam.GetComponent<Renderer>().material = toriiMat;
    }

    // =========================================================
    // PLAYER (procedural humanoid)
    // =========================================================

    private GameObject CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0, 0.05f, 0);

        // --- Build humanoid body ---
        GameObject body = new GameObject("Body");
        body.transform.parent = player.transform;
        body.transform.localPosition = Vector3.zero;

        // Colors (Megumi-inspired: dark blue/purple)
        Material bodyMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        bodyMat.color = new Color(0.1f, 0.08f, 0.2f); // Dark uniform
        bodyMat.SetFloat("_Smoothness", 0.3f);

        Material skinMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        skinMat.color = new Color(0.85f, 0.72f, 0.6f); // Skin tone
        skinMat.SetFloat("_Smoothness", 0.4f);

        Material hairMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        hairMat.color = new Color(0.05f, 0.05f, 0.1f); // Dark hair
        hairMat.SetFloat("_Smoothness", 0.5f);

        Material eyeMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        eyeMat.color = new Color(0.2f, 0.6f, 0.3f); // Green eyes
        eyeMat.SetFloat("_Smoothness", 0.8f);
        eyeMat.EnableKeyword("_EMISSION");
        eyeMat.SetColor("_EmissionColor", new Color(0.1f, 0.4f, 0.2f));

        // Torso
        GameObject torso = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        torso.name = "Torso";
        torso.transform.parent = body.transform;
        torso.transform.localPosition = new Vector3(0, 1.1f, 0);
        torso.transform.localScale = new Vector3(0.45f, 0.5f, 0.3f);
        torso.GetComponent<Renderer>().material = bodyMat;
        Destroy(torso.GetComponent<Collider>());

        // Head
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.parent = body.transform;
        head.transform.localPosition = new Vector3(0, 1.75f, 0);
        head.transform.localScale = new Vector3(0.28f, 0.3f, 0.28f);
        head.GetComponent<Renderer>().material = skinMat;
        Destroy(head.GetComponent<Collider>());

        // Hair (slightly larger sphere on top/back of head)
        GameObject hair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        hair.name = "Hair";
        hair.transform.parent = body.transform;
        hair.transform.localPosition = new Vector3(0, 1.82f, -0.02f);
        hair.transform.localScale = new Vector3(0.32f, 0.28f, 0.32f);
        hair.GetComponent<Renderer>().material = hairMat;
        Destroy(hair.GetComponent<Collider>());

        // Spiky hair bangs
        GameObject bangs = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bangs.name = "Bangs";
        bangs.transform.parent = body.transform;
        bangs.transform.localPosition = new Vector3(0, 1.88f, 0.1f);
        bangs.transform.localScale = new Vector3(0.22f, 0.08f, 0.08f);
        bangs.transform.rotation = Quaternion.Euler(15, 0, 0);
        bangs.GetComponent<Renderer>().material = hairMat;
        Destroy(bangs.GetComponent<Collider>());

        // Eyes
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eye.name = side < 0 ? "LeftEye" : "RightEye";
            eye.transform.parent = body.transform;
            eye.transform.localPosition = new Vector3(side * 0.065f, 1.76f, 0.12f);
            eye.transform.localScale = Vector3.one * 0.045f;
            eye.GetComponent<Renderer>().material = eyeMat;
            Destroy(eye.GetComponent<Collider>());
        }

        // Arms
        for (int side = -1; side <= 1; side += 2)
        {
            // Upper arm
            GameObject upperArm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            upperArm.name = side < 0 ? "LeftUpperArm" : "RightUpperArm";
            upperArm.transform.parent = body.transform;
            upperArm.transform.localPosition = new Vector3(side * 0.35f, 1.2f, 0);
            upperArm.transform.localScale = new Vector3(0.12f, 0.22f, 0.12f);
            upperArm.transform.localRotation = Quaternion.Euler(0, 0, side * 10f);
            upperArm.GetComponent<Renderer>().material = bodyMat;
            Destroy(upperArm.GetComponent<Collider>());

            // Lower arm (skin visible)
            GameObject lowerArm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            lowerArm.name = side < 0 ? "LeftLowerArm" : "RightLowerArm";
            lowerArm.transform.parent = body.transform;
            lowerArm.transform.localPosition = new Vector3(side * 0.38f, 0.82f, 0);
            lowerArm.transform.localScale = new Vector3(0.1f, 0.2f, 0.1f);
            lowerArm.GetComponent<Renderer>().material = skinMat;
            Destroy(lowerArm.GetComponent<Collider>());

            // Hand
            GameObject hand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hand.name = side < 0 ? "LeftHand" : "RightHand";
            hand.transform.parent = body.transform;
            hand.transform.localPosition = new Vector3(side * 0.38f, 0.62f, 0);
            hand.transform.localScale = Vector3.one * 0.09f;
            hand.GetComponent<Renderer>().material = skinMat;
            Destroy(hand.GetComponent<Collider>());
        }

        // Legs
        for (int side = -1; side <= 1; side += 2)
        {
            // Upper leg
            GameObject upperLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            upperLeg.name = side < 0 ? "LeftUpperLeg" : "RightUpperLeg";
            upperLeg.transform.parent = body.transform;
            upperLeg.transform.localPosition = new Vector3(side * 0.12f, 0.55f, 0);
            upperLeg.transform.localScale = new Vector3(0.15f, 0.25f, 0.15f);
            upperLeg.GetComponent<Renderer>().material = bodyMat;
            Destroy(upperLeg.GetComponent<Collider>());

            // Lower leg
            GameObject lowerLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            lowerLeg.name = side < 0 ? "LeftLowerLeg" : "RightLowerLeg";
            lowerLeg.transform.parent = body.transform;
            lowerLeg.transform.localPosition = new Vector3(side * 0.12f, 0.18f, 0);
            lowerLeg.transform.localScale = new Vector3(0.12f, 0.2f, 0.12f);
            lowerLeg.GetComponent<Renderer>().material = bodyMat;
            Destroy(lowerLeg.GetComponent<Collider>());

            // Foot / shoe
            GameObject foot = GameObject.CreatePrimitive(PrimitiveType.Cube);
            foot.name = side < 0 ? "LeftFoot" : "RightFoot";
            foot.transform.parent = body.transform;
            foot.transform.localPosition = new Vector3(side * 0.12f, 0.04f, 0.04f);
            foot.transform.localScale = new Vector3(0.1f, 0.06f, 0.18f);
            foot.GetComponent<Renderer>().material = bodyMat;
            Destroy(foot.GetComponent<Collider>());
        }

        // --- CharacterController ---
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0, 0.9f, 0);
        cc.slopeLimit = 45f;
        cc.stepOffset = 0.3f;

        // --- PlayerInput (Input System) ---
        PlayerInput input = player.AddComponent<PlayerInput>();
        InputActionAsset inputActions = FindInputActions();
        if (inputActions != null)
        {
            input.actions = inputActions;
            input.defaultActionMap = "Player";
            input.notificationBehavior = PlayerNotifications.SendMessages;
        }
        else
        {
            Debug.LogWarning("[GameSetup] InputSystem_Actions not found. Player won't respond to input.");
        }

        // --- Player Controller ---
        player.AddComponent<PlayerController>();

        // --- Simple walk animation (procedural leg/arm swing) ---
        player.AddComponent<ProceduralWalkAnimation>();

        return player;
    }

    private InputActionAsset FindInputActions()
    {
        // Try Resources first
        var asset = Resources.Load<InputActionAsset>("InputSystem_Actions");
        if (asset != null) return asset;

        // Fallback: find it in the project (Editor only)
        #if UNITY_EDITOR
        string[] guids = UnityEditor.AssetDatabase.FindAssets("InputSystem_Actions t:InputActionAsset");
        if (guids.Length > 0)
        {
            string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
            return UnityEditor.AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
        }
        #endif
        return null;
    }

    // =========================================================
    // CAMERA
    // =========================================================

    private void CreateCamera(Transform playerTransform)
    {
        // Use existing main camera or create one
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();
        }

        cam.transform.position = playerTransform.position + new Vector3(0, 3f, -5f);
        cam.transform.LookAt(playerTransform.position + Vector3.up * 1.5f);
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 500f;

        ThirdPersonCamera tpc = cam.gameObject.AddComponent<ThirdPersonCamera>();
        tpc.target = playerTransform;
    }

    // =========================================================
    // LIGHTING
    // =========================================================

    private void CreateLighting()
    {
        // Remove existing directional lights
        foreach (var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type == LightType.Directional)
                Destroy(light.gameObject);
        }

        // Main sun
        GameObject sunObj = new GameObject("Sun");
        Light sun = sunObj.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.95f, 0.85f);
        sun.intensity = 1.5f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.7f;
        sunObj.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

        // Ambient fill light (slightly purple/blue for JJK vibe)
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.3f, 0.25f, 0.35f);
    }

    // =========================================================
    // ATMOSPHERE
    // =========================================================

    private void CreateSkybox()
    {
        // Dark atmosphere — we'll use a gradient-ish feel
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.15f, 0.18f, 0.3f); // Twilight blue
        }
    }

    private void CreateAtmosphere()
    {
        // Fog for depth
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.15f, 0.18f, 0.28f);
        RenderSettings.fogStartDistance = 40f;
        RenderSettings.fogEndDistance = 120f;
    }
}
