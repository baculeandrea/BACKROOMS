
using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour
{
    private NavMeshObstacle obstacle;
    private bool opened = false;

    [SerializeField]
    private AudioClip Alarma;
    [SerializeField]
    private Animator animator;
    public static bool AlarmaActivada = false;

    private void Start()
    {
        obstacle = GetComponent<NavMeshObstacle>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (opened) return;

        Inventory inventory = other.GetComponent<Inventory>();

        if (inventory != null && inventory.HasKey)
        {
            Debug.Log("SUENA LA ALARMA");

            AudioSource.PlayClipAtPoint(Alarma, transform.position);
            animator.SetTrigger("Open");
            opened = true;
            AlarmaActivada = true;

            obstacle.enabled = false;
            

            Debug.Log("PUERTA ABIERTA");
        }
    }
}