using UnityEngine;

public class CameraFollowHorde2D : MonoBehaviour
{
    [SerializeField] private Transform hordeTarget;
    [SerializeField] private float followSmooth = 8f;

    public void SetTarget(Transform target)
    {
        hordeTarget = target;
    }

    void LateUpdate()
    {
        if (hordeTarget == null) return;

        Vector3 p = transform.position;
        float targetX = hordeTarget.position.x;

        p.x = Mathf.Lerp(p.x, targetX, 1f - Mathf.Exp(-followSmooth * Time.deltaTime));
        transform.position = p;
    }
}
