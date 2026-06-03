using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GunHover : MonoBehaviour
{
    public GameObject hoverText;
    public float textHeight = 0.3f;
    private XRGrabInteractable grabInteractable;
    public bool inRange = false;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnSelect);
        grabInteractable.selectExited.AddListener(OnRelease);
        hoverText.SetActive(false);
    }

    void Update()
    {
        if (hoverText.activeSelf)
        {
            hoverText.transform.position = transform.position + Vector3.up * textHeight;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = true;
            hoverText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inRange = false;
            hoverText.SetActive(false);
        }
    }

    void OnSelect(SelectEnterEventArgs args)
    {
        hoverText.SetActive(false);
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (inRange)
            hoverText.SetActive(true);
    }
}