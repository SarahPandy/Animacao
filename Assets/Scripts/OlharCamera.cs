using UnityEngine;

public class OlharCamera : MonoBehaviour
{
    public Transform cameraPlayer;

    void Start()
    {
        cameraPlayer = Camera.main.transform;
    }

    void LateUpdate()
    {
        transform.forward = cameraPlayer.forward;
    }
}