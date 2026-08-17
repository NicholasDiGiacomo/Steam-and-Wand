using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SteamAndWand.CameraSystem
{
    /// <summary>
    /// controlls the movment and zoom capabilities of the main camera
    /// </summary>
    public class CamerController : MonoBehaviour
{
   [SerializeField] float moveSpeed = 15f;
   [SerializeField]  float zoomSpeed = 5f;
   [SerializeField] float minZoom = 4f;
   [SerializeField] float maxZoom = 15f;

   private Camera gamrplayCamera;
    
    void Start()
    {
        gamrplayCamera = GetComponent<Camera>();
    }

    
    void Update()
    {
        MoveCamera();
        ZoomCamera();
    }
/// <summary>
/// hamdles camera zoom 
/// </summary>
    private void ZoomCamera()
    {
        if (ShouldBlockCameraInput())
            {
                return;
            }
        float scroll = Input.mouseScrollDelta.y;
        gamrplayCamera.orthographicSize -= scroll * zoomSpeed * Time.deltaTime * 25f;

        gamrplayCamera.orthographicSize = Mathf.Clamp(gamrplayCamera.orthographicSize, minZoom, maxZoom);
    }

/// <summary>
/// handles camera movement with WASD input 
/// </summary>
    private void MoveCamera()
    {
       float h = Input.GetAxis("Horizontal");
       float v = Input.GetAxis("Vertical");

       Vector3 forward = transform.forward;
       Vector3 right = transform.right;

       forward.y = 0;
       right.y = 0;

       forward.Normalize();
       right.Normalize();

       Vector3 movment = (forward * v + right * h);

       transform.position += movment * moveSpeed * Time.deltaTime;
    }

    private bool ShouldBlockCameraInput()
{
    bool pointerIsOverUi =
        EventSystem.current != null &&
        EventSystem.current.IsPointerOverGameObject();

    return pointerIsOverUi;
}
}

}

