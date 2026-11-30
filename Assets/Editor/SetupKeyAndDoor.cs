using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupKeyAndDoor
{
    // 1) Selecciona la llave en la Hierarchy.
    // 2) Centra la vista Scene sobre la puerta.
    // 3) Tools > Configurar llave y puerta
    [MenuItem("Tools/Configurar llave y puerta")]
    public static void Run()
    {
        var key = Selection.activeGameObject;
        if (key == null) { Debug.LogError("Selecciona primero el objeto llave en la Hierarchy."); return; }

        var col = key.GetComponent<Collider2D>();
        if (col == null) col = Undo.AddComponent<BoxCollider2D>(key);
        col.isTrigger = true;

        var pickup = key.GetComponent<KeyPickup>();
        if (pickup == null) pickup = Undo.AddComponent<KeyPickup>(key);

        var door = GameObject.Find("PuertaBloqueo");
        if (door == null)
        {
            door = new GameObject("PuertaBloqueo");
            Undo.RegisterCreatedObjectUndo(door, "Crear bloqueo de puerta");
            var view = SceneView.lastActiveSceneView;
            Vector3 pos = view != null ? view.pivot : Vector3.zero;
            pos.z = 0;
            var grid = Object.FindFirstObjectByType<Grid>();
            if (grid != null) pos = grid.GetCellCenterWorld(grid.WorldToCell(pos));
            door.transform.position = pos;
            var box = door.AddComponent<BoxCollider2D>();
            box.size = Vector2.one;
        }
        pickup.door = door;

        EditorUtility.SetDirty(pickup);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = door;
        Debug.Log("Llave configurada. 'PuertaBloqueo' esta en el centro de la vista Scene: muevela encima de la puerta si hace falta. Guarda con Ctrl+S.");
    }
}
