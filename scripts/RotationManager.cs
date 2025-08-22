using UnityEngine;

public class RotationManager : MonoBehaviour
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private MousePointerHandler m_pointDown;
    [SerializeField] private MousePointerHandler m_pointUp;
    [SerializeField] private MousePointerHandler m_pointLeft;
    [SerializeField] private MousePointerHandler m_pointRight;

    private int xdir = 0;
    private int ydir = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_pointDown.PointerDown += RotateDown;
        m_pointUp.PointerDown += RotateUp;
        m_pointLeft.PointerDown += RotateLeft;
        m_pointRight.PointerDown += RotateRight;

        m_pointDown.PointerUp += StopRotation;
        m_pointUp.PointerUp += StopRotation;
        m_pointLeft.PointerUp += StopRotation;
        m_pointRight.PointerUp += StopRotation;
    }

    // Update is called once per frame
    void Update()
    {
        RotateTransform();
    }
    private void RotateTransform()
    {
        if (ydir > 0)
            targetTransform.Rotate(Vector3.right, 1f);
        else if (ydir < 0)
            targetTransform.Rotate(Vector3.left, 1f);

        if (xdir > 0)
            targetTransform.Rotate(Vector3.up, 1f);
        else if (xdir < 0)
            targetTransform.Rotate(Vector3.down, 1f);
    }
    public void StopRotation()
    {
        xdir = 0;
        ydir = 0;
    }
    public void RotateLeft()
    {
        xdir = -1;
    }
    public void RotateRight()
    {
        xdir = 1;
    }
    public void RotateUp()
    {
        ydir = 1;
    }
    public void RotateDown()
    {
        ydir = -1;
    }
    public void Reset()
    {
        targetTransform.rotation = Quaternion.identity;
    }
}
