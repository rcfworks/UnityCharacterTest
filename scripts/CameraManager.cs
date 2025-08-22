using UnityEngine;
using UnityEngine.UIElements;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private Camera m_camera;
    [SerializeField] private MousePointerHandler m_zoomIn;
    [SerializeField] private MousePointerHandler m_zoomOut;

    private int zoomDirection = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_zoomIn.PointerDown += OnZoomIn;
        m_zoomOut.PointerDown += OnZoomOut;

        m_zoomIn.PointerUp += StopZoom;
        m_zoomOut.PointerUp += StopZoom;
    }
    
    private void OnZoomIn()
    {
        zoomDirection = 1; // Set zoom direction to zoom in
    }
    private void OnZoomOut()
    {
        zoomDirection = -1; // Set zoom direction to zoom out
    }
    private void StopZoom()
    {
        zoomDirection = 0;
    }
    private void Zoom()
    {
        if (zoomDirection == 0 || targetTransform == null || m_camera == null)
            return;

        float zoomSpeed = 5f;
        float step = zoomSpeed * Time.deltaTime;

        Vector3 direction = (targetTransform.position - m_camera.transform.position).normalized;

        if (zoomDirection > 0)
        {
            // Zoom in
            m_camera.transform.position += direction * step;
        }
        else if (zoomDirection < 0)
        {
            // Zoom out
            m_camera.transform.position -= direction * step;
        }

    }
    // Update is called once per frame
    void Update()
    {
        Zoom();
    }
    public void Reset()
    {
        //reset the camera
    }
}
