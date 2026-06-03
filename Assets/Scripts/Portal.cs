using UnityEngine;

public class Portal : MonoBehaviour
{
    public Transform destination;
    private static bool isCooldown = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCooldown)
        {
            Transform xrOrigin = other.transform;
            while (xrOrigin.parent != null)
                xrOrigin = xrOrigin.parent;

            xrOrigin.position = destination.position;

            if (audioSource != null)
                audioSource.Play();

            isCooldown = true;
            Invoke("ResetCooldown", 1f);
        }
    }

    void ResetCooldown()
    {
        isCooldown = false;
    }
}