using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class AutoGrab : MonoBehaviour
{
    public float grabDistance = 0.3f; // 자동 잡기 거리
    private XRGrabInteractable grabInteractable;
    private bool isGrabbed = false;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void Update()
    {
        if (isGrabbed) return;

        // 가장 가까운 Interactor 찾기
        XRBaseInteractor[] interactors = FindObjectsOfType<XRBaseInteractor>();
        foreach (var interactor in interactors)
        {
            float dist = Vector3.Distance(transform.position, interactor.transform.position);
            if (dist < grabDistance)
            {
                grabInteractable.interactionManager.SelectEnter(interactor as IXRSelectInteractor, grabInteractable);
                break;
            }
        }
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        isGrabbed = true;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        isGrabbed = false;
    }
}