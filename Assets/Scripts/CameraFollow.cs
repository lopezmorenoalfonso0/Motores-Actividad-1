using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;         
    public float smoothTime = 0.15f;  
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    Vector3 velocity;

    void Start()
    {
        if (target == null)
        {
            var player = GameObject.Find("Player");
            if (player != null) target = player.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = target.position + offset;
        transform.position = smoothTime > 0f
            ? Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime)
            : goal;
    }
}
