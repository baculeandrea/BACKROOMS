using UnityEngine;

public class EnemyHeadLook : MonoBehaviour
{
    [SerializeField]

    private float targetHeight = 0.5f;

    [SerializeField]

    private float maxAngle = 90f;

    [SerializeField, Range(0f, 1f)]
    private float maxWeight = 1f;

    [SerializeField, Range(0f, 1f)]
    private float bodyWeight = 0.2f;

    [SerializeField, Range(0f, 1f)]
    private float headWeight = 1f;

    [SerializeField, Range(0f, 1f)]
    private float eyesWeight = 0f;

    [SerializeField]

    private float blendSpeed = 3f;

    private Animator animator;
    private EnemyController enemy;

    private float currentWeight;

    private Vector3 lookPosition;

    private void Awake()
    {

        animator = GetComponent<Animator>();
        enemy = GetComponentInParent<EnemyController>();
        // Que mire hacia adelante al comenzar 

        lookPosition = transform.position + Vector3.up * targetHeight;

    }

    private void OnAnimatorIK(int layerIndex)
    {
        Vector3 target = enemy.PlayerPosition + Vector3.up * targetHeight;

        Vector3 flat = target - transform.position;

        flat.y = 0f;

        bool wantsToLook = enemy.SeesPlayer;

        if (Vector3.Angle(transform.forward, flat) < maxAngle)
        {
            wantsToLook = false;
        }

        if (wantsToLook)
        {
            lookPosition = target;
        }

        float goalWeight = 0f;

        if (wantsToLook)
        {
            lookPosition = target;
            goalWeight = maxWeight;

        }

        currentWeight = Mathf.MoveTowards(currentWeight, goalWeight, blendSpeed * Time.deltaTime);

        animator.SetLookAtWeight(currentWeight, bodyWeight, headWeight, eyesWeight, 0.5f);
        animator.SetLookAtPosition(lookPosition);
    }
}
