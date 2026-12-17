using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(NavMeshAgent))]

public class EnemyController : MonoBehaviour
{
    private enum EnemyState { Patrol, Suspicious, Chase, Search, Attack }

    [Header("Referencias")]
    [SerializeField]
    private Transform player;

    [SerializeField] private Animator playerAnimator;

    [SerializeField]
    private Transform[] waypoints;


    [Header("Velocidades")]
    [SerializeField]
    private float patrolSpeed = 3f;


    [SerializeField]
    private float chaseSpeed = 6f;


    [Header("Visión")]

    [SerializeField]
    private float viewDistance = 20f;

    [SerializeField] private GameObject iconoAlerta;


    [SerializeField, Range(0f, 360f)]
    private float viewAngle = 120f;



    [SerializeField]
    private float eyeHeight = 0.6f;

    [Header("Sospecha")]

    [SerializeField] private UnityEngine.UI.Image barraSospecha;
    [SerializeField] private float tiempoSospecha = 2f;

    private float sospecha;

    [SerializeField]
    private float playerAminHeight;



    [SerializeField]
    private LayerMask sightMask;


    [Header("Persecución y ataque")]



    [SerializeField]
    private float loseSightTime = 3f;



    [SerializeField]
    private float searchTime = 4f;



    [SerializeField]
    private float attackDistance = 1.2f;


    [SerializeField]
    private float repathInterval = 0.2f;



    [SerializeField]
    private float attackCooldown = 1.5f;



    [SerializeField]
    private int attackDamage = 10;


    [Header("Zona de impacto")]

    [SerializeField]
    private float hitForwardOffset = 1f;



    [SerializeField]
    private float hitRadius = 0.6f;


    [SerializeField]
    private LayerMask hitMask;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonidoDeteccion;
    [SerializeField] private AudioClip sonidoDerrota;

    private bool jugadorDetectadoAntes = false;



    private NavMeshAgent agent;

    public bool puedeMoverse = true;

    private EnemyState state;


    private int waypointIndex;



    private Vector3 lastKnownPosition;



    private float timeSinceSeen;



    private float searchTimer;



    private float repathTimer;



    private float attackTimer;



    private bool seesPlayer;


    private static int speedHash = Animator.StringToHash("Speed");


    private static int attackHash = Animator.StringToHash("Attack");


    private Animator animator;

    private float damping = 0.1f;


    public bool SeesPlayer
    {
        get
        {
            return seesPlayer;
        }
    }

    public Vector3 PlayerPosition
    {
        get
        {
            return player.position;
        }
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();


        if (hitMask.value == 0)
        {
            hitMask = LayerMask.GetMask("Player");
        }



        if (agent.stoppingDistance >= attackDistance)
        {
            Debug.LogWarning("Stopping distance tiene que ser inferior a attack distance. Ajustamos a la fuerza");

            // Forzamos a que el stopping distance sea un 80% del attack distance
            agent.stoppingDistance = attackDistance * 0.8f;
        }


        if (player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }



        sospecha = 0f;
        barraSospecha.fillAmount = 0f;

    }


    void Start()
    {
        EnterPatrol();
    }


    private void EnterPatrol()
    {
        state = EnemyState.Patrol;
        // Por si anteriormente estuviera parado
        agent.isStopped = false;


        // Reseteamos la velocidad a la de patrulla
        agent.speed = patrolSpeed;


        // Le desactivamos la frenada automática. De esta forma, pasará con fluidez, sin detenerse
        agent.autoBraking = false;


        Transform nw = waypoints.OrderBy(w => Vector3.Distance(w.position, transform.position)).First();
        int nearestWaypointIndex = Array.IndexOf(waypoints, nw);
        //Debug.Log("Me voy al waypoint " + nearestWaypointIndex);
        waypointIndex = nearestWaypointIndex;


        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[waypointIndex].position);
        }
    }


    void Update()
    {

        if (!puedeMoverse)
        {
            animator.SetFloat(speedHash, 0f);
            return;
        }

        if (Door.AlarmaActivada)
        {
            agent.SetDestination(player.position);
        }
        // Por si el jugador no está referenciado
        if (player == null)
        {
            // Salimos del Update, no hacemos nada
            return;
        }

        // Miramos una sola vez por frame si ha visto o no al jugador
        seesPlayer = CanSeePlayer();

        if (seesPlayer && !jugadorDetectadoAntes)
        {
            audioSource.PlayOneShot(sonidoDeteccion);
        }

        jugadorDetectadoAntes = seesPlayer;

        // Comprobamos la percepción aquí y no en cada estado
        // y guardamos el resultado en el campo seesPlayer
        // de esta forma, será accesible desde cualquier estado
        // y, como veremos más tarde, desde otros scripts


        if (seesPlayer)
        {
            lastKnownPosition = player.position;
            timeSinceSeen = 0f;
        }
        // Si no lo vemos, incrementamos el contador
        else
        {
            timeSinceSeen += Time.deltaTime;
        }


        animator.SetFloat(speedHash, agent.velocity.magnitude, damping, Time.deltaTime);


        switch (state)
        {
            case EnemyState.Patrol:
                UpdatePatrol();
                break;


            case EnemyState.Chase:
                UpdateChase();
                break;


            case EnemyState.Search:
                UpdateSearch();
                break;


            case EnemyState.Attack:
                UpdateAttack();
                break;

            case EnemyState.Suspicious:
                UpdateSuspicious();
                break;
        }
        iconoAlerta.SetActive(seesPlayer);

    }


    private void UpdatePatrol()
    {
        // Comprobamos si ha visto al jugador... si es así, pasamos al estado Chase
        if (seesPlayer)
        {
            EnterSuspicious();
            return;
        }


        // Tenemos la lógica para saber si ha llegado a su destino
        // en un método
        if (HasArrived())
        {
            waypointIndex++;


            if (waypointIndex >= waypoints.Length)
            {
                waypointIndex = 0;
            }


            agent.SetDestination(waypoints[waypointIndex].position);
        }
    }

    private void EnterSuspicious()
    {
        state = EnemyState.Suspicious;
        agent.isStopped = true;
        sospecha = 0f;
    }

    private void UpdateSuspicious()
    {
        if (seesPlayer)
        {
            sospecha += Time.deltaTime;
        }
        else
        {
            sospecha -= Time.deltaTime;
        }

        sospecha = Mathf.Clamp(sospecha, 0f, tiempoSospecha);

        barraSospecha.fillAmount = sospecha / tiempoSospecha;

        if (sospecha >= tiempoSospecha)
        {
            barraSospecha.fillAmount = 1f;
            EnterChase();
        }

        if (sospecha <= 0f && !seesPlayer)
        {
            barraSospecha.fillAmount = 0f;
            EnterPatrol();
        }
    }


    /// <summary>
    /// Nos indica si hemos llegado a nuestro destino
    /// </summary>
    /// <returns>true si ha llegado y false si no ha llegado aún</returns>
    private bool HasArrived()
    {
        // pathPending: la ruta se está calculando... si es así, el remainingDistance no es fiable
        // remainingDistance: distancia que le queda para completar la ruta
        // (es mejor usar remainingDistance que Vector3.Distance porque éste último incluye la altura
        // y si por ejemplo el waypoint estuviera más alto o bajo que el pivote, podría ser
        // que el agente no llegara nunca)
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
    }


    /// <summary>
    /// Vamos hacia el jugador (o hacia donde lo vio por última vez)
    /// </summary>
    private void EnterChase()
    {
        state = EnemyState.Chase;
        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.autoBraking = true;


        repathTimer = 0f;


        // por si queda un ataque pendiente, reseteamos el trigger
        animator.ResetTrigger(attackHash);
    }


    private void UpdateChase()
    {
        // Si nos ha perdido de vista demasiado tiempo
        // nos paramos unos instantes
        if (timeSinceSeen > loseSightTime)
        {
            EnterSearch();
            return; // para que el método se detenga en este punto
                    // como el tipo de retorno es void, no devuelve nada
        }


        // Si el jugador está a tiro
        // funcionaria también con remaingingDistance <= attackDistance
        if (Vector3.Distance(transform.position, player.position) <= attackDistance)
        {          
            EnterAttack();
            return;
        }


        // Mientras vemos al jugador, lastKnowPosition es la posición actual del jugador
        // Si lo perdemos de vista, sigue yendo al lugar donde lo vio por última vez
        // Recalculamos ruta en cada repathInterval segundos, no en cada frame
        repathTimer -= Time.deltaTime;


        if (repathTimer <= 0f)
        {
            agent.SetDestination(lastKnownPosition);
            repathTimer = repathInterval;
        }
    }


    private void EnterAttack()
    {
        state = EnemyState.Attack;
        agent.isStopped = true;
        agent.ResetPath();

        attackTimer = attackCooldown;
    }


    private void UpdateAttack()
    {
        // Obtenemos el vector hacia el jugador
        // nuestro objetivo es rotar hasta apuntar el jugador
        // es decir, llegar al toPlayer
        Vector3 toPlayer = player.position - transform.position;
        // le quitamos cualquier inclinación vertical
        toPlayer.y = 0f;


        if (toPlayer.sqrMagnitude > 0.001f)
        {
            // Rotación de destino
            Quaternion look = Quaternion.LookRotation(toPlayer);
            // progresivamente, nos acercamos a la rotación de destino
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
        }

        // Calculamos el tiempo entre hostia y hostia
        attackTimer -= Time.deltaTime;


        // Si el tiempo es superior a 0, no golpeamos
        if (attackTimer > 0f)
        {
            //SceneManager.LoadScene("GameOver");
            return;
        }

        // le damos un margen del 20% de la distancia de ataque para que no alterne
        // entre Attack y Chase en cada frame cuando el jugador está en el límite
        if (toPlayer.magnitude > attackDistance * 1.2f)
        {
            // Volvemos a perseguir
            EnterChase();
            return;
        }


        // Si sigue a tiro, le damos un golpe
        animator.SetTrigger(attackHash);
        attackTimer = attackCooldown;
    }


    private void EnterSearch()
    {
        state = EnemyState.Search;
        agent.isStopped = false;
        agent.speed = patrolSpeed;
        agent.autoBraking = true;
        agent.SetDestination(lastKnownPosition);
        searchTimer = searchTime;
    }


    private void UpdateSearch()
    {
        // Si ve al jugador mientras busca...
        // vuelve a persegirlo
        if (seesPlayer)
        {
            EnterChase();
            return;
        }


        // Si llega a la última posición donde vio al player
        // se quedará un rato buscando...
        if (HasArrived())
        {
            searchTimer -= Time.deltaTime;


            if (searchTimer <= 0)
            {


                EnterPatrol();
            }
        }
    }


    private bool CanSeePlayer()
    {
        // 1. DISTANCIA
        // desde donde mira
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        // hacia donde mira
        Vector3 target = player.position + Vector3.up * playerAminHeight;


        // Obtenemos la distancia en metros que separa al enemigo
        // del player
        Vector3 toPlayer = target - eyes;
        float distance = toPlayer.magnitude;


        // Si no está lo bastante cerca... no lo está viendo
        // podríamos haber usado Vector3.Distance(pos1, pos2)
        if (distance > viewDistance)
        {
            return false;
        }


        // 2. RANGO DE VISIÓN
        // "aplanamos" el vector para que no influya la altura
        Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);


        // Vector3.Angle devuelve el ángulo entre dos vectores (0...180)
        // lo comparamos con la mitad del ángulo total (viewAngle)
        if (Vector3.Angle(transform.forward, flat) > viewAngle * 0.5f)
        {
            return false;
        }


        // 3. ¿HAY ALGO EN MEDIO?
        // eyes: la posición desde la que lanzamos el rayo
        // toPlayer.normalized: la dirección hacia la que irá el rayo
        // hit: objeto que guardará la información de la posible colisión
        // viewDistance: dirección máxima a la que puede llegar el rayo
        // sightMask: los layers que pueden ser colisionados por el rayo (Obstacle y Player
        // QueryTriggerInteraction.Ignore ignoramos los triggers
        if (Physics.Raycast(eyes, toPlayer.normalized, out RaycastHit hit, viewDistance,
            sightMask, QueryTriggerInteraction.Ignore))
        {
            // Devolverá true si ha chocado con el jugador
            return hit.collider.CompareTag("Player");
        }


        return false;
    }


    public void DealDamage()
    {
        if (state != EnemyState.Attack || player == null)
        {
            return;
        }

        Vector3 hitCenter = transform.position + transform.forward * hitForwardOffset;
        Collider[] hits = Physics.OverlapSphere(hitCenter, hitRadius, hitMask, QueryTriggerInteraction.Ignore);

        if (hits.Length > 0)
        {
            player.GetComponent<PlayerMovement>().puedeMoverse = false;
            StartCoroutine(Derrota());
        }
    }

    private IEnumerator Derrota()
    {
        playerAnimator.SetTrigger("Hit");
        audioSource.PlayOneShot(sonidoDerrota);

        yield return new WaitForSeconds(2.2f);

        SceneManager.LoadScene("GameOver");
    }

    //// VERSIÓN 1: DISTANCIA Y ÁNGULO
    //Vector3 toPlayer = player.position - transform.position;
    //toPlayer.y = 0f;
    //// Miramos si el jugador está cerca (con un margen de 20% más respecto a attackDistance)
    //bool inRange = toPlayer.magnitude <= attackDistance * 1.2f;
    //// Si está dentro de nuestro rango de ataque (60 convendría una variable)
    //bool inFront = Vector3.Angle(transform.forward, toPlayer) <= 60f;


    //if (!inRange || !inFront)
    //{
    //    Debug.Log("GOLPE FALLADO");
    //    return;
    //}


    //PlayerHealth health = player.GetComponent<PlayerHealth>();


    //if (health != null)
    //{
    //    health.TakeDamage(attackDamage);
    //}


    //health?.TakeDamage(attackDamage);


    // VERSIÓN 2: OVERLAP SPHERE
    // Creamos una esfera delante del enemigo y obtenemos
    // todos los objetos que estén en la hitmask


    // Creamos el centro de la esfera delante de nosotors
    //  Vector3 hitCenter = transform.position + transform.forward * hitForwardOffset;


    // Obtenemos todos los colliders que chocan con la esfera
    // hitCenter: posición del centro de la esfera
    // hitMask: las máscaras a las que puede afectar la esfera
    // hitRadius: el radio de la propia esfera
    // QueryTriggerInteraction.Ignore: ignoramos los triggers
    //Collider[] hits = Physics.OverlapSphere(hitCenter, hitRadius, hitMask, QueryTriggerInteraction.Ignore);


    //foreach (Collider hit in hits)
    //{
    //    StartCoroutine(GameOver());
    //}




    //Dibuja "ayudas visuales" en la escena (en este caso solo cuando el objeto 
    // este seleccionado)
    private void OnDrawGizmosSelected()
    {
        //Buscampos laaltua de los ojos 
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;


        // Rotamos la mitad del view angle el tranform forward
        //Si multiplicamos un quaternion por un vector, rotamos ese vector
        Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(eyes, eyes + left * viewDistance);
        Gizmos.DrawLine(eyes, eyes + right * viewDistance);
        Gizmos.DrawSphere(transform.position, viewDistance);
    }
}







