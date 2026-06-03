using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FloatAnimation : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float floatHeight = 0.1f;
    public float rotateSpeed = 90f;
    private Vector3 startPos;
    private float fixedY;
    public Vector3 centerOffset;
    private XRGrabInteractable grabInteractable;
    private bool isGrabbed = false;

    void Start()
    {
        startPos = transform.position;
        fixedY = transform.position.y;

        // 메쉬 중심점 계산
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
            centerOffset = renderer.bounds.center - transform.position;

        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void Update()
    {
        if (!isGrabbed)
        {
            float newY = fixedY + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
            transform.position = new Vector3(startPos.x, newY, startPos.z);

            // 메쉬 중심 기준으로 회전
            transform.Rotate(0, rotateSpeed * Time.deltaTime, 0, Space.World);

        }
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
        startPos = new Vector3(transform.position.x, fixedY, transform.position.z);
        fixedY = startPos.y;
        transform.rotation = Quaternion.identity;
    }
}