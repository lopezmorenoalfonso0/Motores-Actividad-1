using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public static class SetupPlayerAndTorches
{
    const string CharacterPng = "Assets/EJE1/2D Pixel Dungeon Asset Pack/character and tileset/Dungeon_Character.png";
    const string PlayerSprite = "Dungeon_Character_1";   // cambia el nombre para usar otro sprite
    // Sprites de antorchas/candelabros en Dungeon_Tileset
    static readonly string[] TorchSprites = { "Dungeon_Tileset_90", "Dungeon_Tileset_91", "Dungeon_Tileset_93", "Dungeon_Tileset_95" };

    [MenuItem("Tools/Crear jugador y luces de antorchas")]
    public static void Run()
    {
        // Limpiar ejecuciones anteriores
        var old = GameObject.Find("Player"); if (old) Object.DestroyImmediate(old);
        foreach (var l in GameObject.FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            if (l.name == "TorchLight") Object.DestroyImmediate(l.gameObject);

        // Luz global mas tenue para que se noten las antorchas
        foreach (var l in GameObject.FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            if (l.lightType == Light2D.LightType.Global) l.intensity = 0.35f;

        int torches = 0;
        Vector3 spawn = Vector3.zero;
        foreach (var tm in GameObject.FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            if (tm.name == "Suelo") spawn = tm.localBounds.center + tm.transform.position;
            if (tm.name == "Paredes" && tm.GetComponent<TilemapCollider2D>() == null)
                tm.gameObject.AddComponent<TilemapCollider2D>();

            foreach (var pos in tm.cellBounds.allPositionsWithin)
            {
                var s = tm.GetSprite(pos);
                if (s == null || System.Array.IndexOf(TorchSprites, s.name) < 0) continue;
                var go = new GameObject("TorchLight");
                go.transform.position = tm.GetCellCenterWorld(pos);
                var light = go.AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.color = new Color(1f, 0.6f, 0.2f);
                light.intensity = 1.5f;
                light.pointLightInnerRadius = 0.5f;
                light.pointLightOuterRadius = 4f;
                torches++;
            }
        }

        // Jugador
        Sprite sprite = null;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(CharacterPng))
            if (o is Sprite sp && sp.name == PlayerSprite) sprite = sp;

        var player = new GameObject("Player");
        player.transform.position = spawn;
        var sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 10;
        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var col = player.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.6f, 0.6f);
        player.AddComponent<PlayerController>();

        // La camara sigue al jugador
        var cam = Camera.main;
        if (cam)
        {
            cam.transform.SetParent(player.transform);
            cam.transform.localPosition = new Vector3(0, 0, -10);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = player;
        Debug.Log($"Jugador creado y {torches} luces de antorcha. Guarda la escena con Ctrl+S.");
    }
}
