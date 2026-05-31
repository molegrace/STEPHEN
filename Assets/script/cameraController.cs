using UnityEngine;

public class cameraController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform[] targets;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    private Transform FindActiveTarget()
    {
        foreach (var target in targets)
        {
            if (target != null && target.gameObject.activeInHierarchy)
            {
                return target;
            }
        }
        return null;
    }

    void LateUpdate()
    {
        Transform activeTarget = FindActiveTarget();
        if (activeTarget == null)
        {
            return;
        }

        Vector3 desiredPosition = activeTarget.position + offset;
        desiredPosition.y = transform.position.y;
        // Vector3 smoothedPosition = Vector3.Lerp(transform.position,)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}