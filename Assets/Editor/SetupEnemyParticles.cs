using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupEnemyParticles
{
    // Selecciona el/los sistemas de particulas de los enemigos (o el enemigo entero)
    // y pulsa Tools > Configurar particulas de enemigo.
    // Sin seleccion, configura todos los sistemas de particulas de la escena.
    [MenuItem("Tools/Configurar particulas de enemigo")]
    public static void Run()
    {
        var list = new System.Collections.Generic.List<ParticleSystem>();
        foreach (var go in Selection.gameObjects)
            list.AddRange(go.GetComponentsInChildren<ParticleSystem>(true));
        if (list.Count == 0)
            list.AddRange(Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None));

        if (list.Count == 0) { Debug.LogError("No hay ningun Particle System en la escena."); return; }

        foreach (var ps in list) Configure(ps);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"{list.Count} sistema(s) de particulas configurado(s). Guarda con Ctrl+S.");
    }

    static void Configure(ParticleSystem ps)
    {
        Undo.RecordObject(ps.transform, "Particulas enemigo");
        ps.transform.localRotation = Quaternion.identity;     // para que emita en el plano 2D (XY)
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.duration = 1f;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;   // la estela se queda atras si el enemigo se mueve
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.25f, 0.15f), new Color(1f, 0.65f, 0.2f));
        main.gravityModifier = 0f;
        main.maxParticles = 60;

        var em = ps.emission;
        em.enabled = true;
        em.rateOverTime = 15f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.25f;
        shape.rotation = Vector3.zero;
        shape.position = Vector3.zero;

        // Sube suavemente como brasas
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(0f);
        vel.y = new ParticleSystem.MinMaxCurve(0.5f);
        vel.z = new ParticleSystem.MinMaxCurve(0f);

        // Se desvanece
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        col.color = new ParticleSystem.MinMaxGradient(g);

        // Se encoge
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        // Dibujar por encima del suelo y la decoracion
        var r = ps.GetComponent<ParticleSystemRenderer>();
        if (r != null) r.sortingOrder = 6;

        ps.Play();
    }
}
