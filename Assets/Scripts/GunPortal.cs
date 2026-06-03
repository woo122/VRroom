using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GunPortal : MonoBehaviour
{
    public GameObject portalA;
    public GameObject portalB;
    private XRGrabInteractable grabInteractable;
    private AudioSource audioSource;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.activated.AddListener(OnTriggerPulled);
        audioSource = GetComponent<AudioSource>();
        portalA.SetActive(false);
        portalB.SetActive(false);
    }

    void OnTriggerPulled(ActivateEventArgs args)
    {
        portalA.SetActive(true);
        portalB.SetActive(true);
        audioSource.Play();

        if (args.interactorObject is XRBaseInputInteractor interactor)
        {
            interactor.SendHapticImpulse(0.7f, 0.2f);
        }
    }
}