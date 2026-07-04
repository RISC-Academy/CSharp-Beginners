//using System.Numerics;
//using UnityEngine;
//using UnityEngine.AI;

//public class EnemyPatrolAI : MonoBehaviour
//{
//    public Transform[] patrolPoints;
//    public float detectionRange = 10f;
//    public float attackRange = 2f;
//    public float rotationSpeed = 5f;

//    private NavMeshAgent agent;
//    private Animator animator;
//    private AudioSource audioSource;
//    private Transform player;
//    private int currentPoint;

//    void Start()
//    {
//        agent = GetComponent<NavMeshAgent>();
//        animator = GetComponent<Animator>();
//        audioSource = GetComponent<AudioSource>();

//        player = GameObject.FindGameObjectWithTag("Player").transform;

//        if (patrolPoints.Length > 0)
//            agent.SetDestination(patrolPoints[currentPoint].position);
//    }

//    void Update()
//    {
//        float distance = Vector3.Distance(transform.position, player.position);

//        if (distance <= detectionRange)
//        {
//            agent.SetDestination(player.position);
//            animator.SetBool("Running", true);

//            Vector3 direction = (player.position - transform.position).normalized;
//            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
//            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);

//            if (distance <= attackRange)
//            {
//                agent.isStopped = true;
//                animator.SetTrigger("Attack");

//                if (!audioSource.isPlaying)
//                    audioSource.Play();
//            }
//            else
//            {
//                agent.isStopped = false;
//            }
//        }
//        else
//        {
//            animator.SetBool("Running", false);

//            if (!agent.pathPending && agent.remainingDistance < 0.5f)
//            {
//                currentPoint = (currentPoint + 1) % patrolPoints.Length;
//                agent.SetDestination(patrolPoints[currentPoint].position);
//            }
//        }
//    }
//}