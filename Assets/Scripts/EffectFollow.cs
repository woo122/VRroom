using UnityEngine;

public class EffectFollow : MonoBehaviour
{
    public Transform target; // 따라갈 오브젝트 (SciFiRifle)
    public Vector3 offset = new Vector3(0, -0.2f, 0); // 총 아래쪽에 위치

    void LateUpdate()
    {
        if (target != null)
            transform.position = target.position + offset;
    }
}