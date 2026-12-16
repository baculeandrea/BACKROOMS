using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class JumpLinks : MonoBehaviour
{
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float jumpDuration = 0.6f;

    [SerializeField] private AnimationClip jumpAnimation;
    private NavMeshAgent agent;
    private bool jumping;
    private Animator animator;
    private void Awake()

    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoTraverseOffMeshLink = false; // lo cruzamos nosotros
        animator = GetComponentInChildren<Animator>();
        jumpDuration = jumpAnimation.length;
    }

    private void Update()
    {
        if (agent.isOnOffMeshLink && !jumping)
        {
            StartCoroutine(Jump());
        }
    }

    private IEnumerator Jump()
    {
        jumping = true;
        // Aquí se puede lanzar la animación
        animator.SetTrigger("Jump");

        OffMeshLinkData data = agent.currentOffMeshLinkData;
        Vector3 start = transform.position;
        Vector3 end = data.endPos + Vector3.up * agent.baseOffset;

        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Min(t + Time.deltaTime / jumpDuration, 1f);
            float arc = jumpHeight * 4f * (t - t * t); // 0 al principio y al final, máximo a la mitad
            transform.position = Vector3.Lerp(start, end, t) + Vector3.up * arc;
            yield return null;
        }

        agent.CompleteOffMeshLink(); // devuelve el control al agente
        jumping = false;
    }
}