using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxEffect = 0.2f;

    private float startPosX;
    private float startCamPosX;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        startPosX = transform.position.x;
        startCamPosX = cameraTransform.position.x;
    }

    void LateUpdate()
    {
        float camDelta = cameraTransform.position.x - startCamPosX;

        float newX = startPosX + camDelta * parallaxEffect;

        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }
}