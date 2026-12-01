using UnityEngine;

public class IsometricCamera : MonoBehaviour
{
    [SerializeField]
    private Transform target;
    [SerializeField]
    private float distance = 25f;
    [SerializeField]
    private float smoothTime = 0.2f;

    private Vector3 velocity;

    private void Start()
    {
        if (target != null)
        {
            transform.position = target.position - transform.forward * distance;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desired = target.position - transform.forward * distance;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}

