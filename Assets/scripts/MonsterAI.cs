using UnityEngine;
using UnityEngine.AI;

public class MonsterAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;

    public float normalSpeed = 3.5f;
    public float rageSpeed = 8f;

    public float chaseDistance = 10f; 
    public float stopChaseDistance = 15f; 

    public float wanderRadius = 15f; 
    public float changePointAfter = 5f; 

    public float stuckCheckTime = 2f;
    public float stuckDistance = 0.2f;

    public AudioSource screamAudio;

    private float wanderTimer = 0f;
    private float stuckTimer = 0f;
    private Vector3 lastPosition;

    private bool isChasing = false;
    private bool isRage = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        agent.speed = normalSpeed;
        lastPosition = transform.position;

        ChooseRandomPlace();
    }

    void Update()
    {
        if (agent == null || player == null)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // إذا اللاعب دخل منطقة الكشف
        if (distanceToPlayer <= chaseDistance)
        {
            isChasing = true;
        }

        // إذا اللاعب بعد كثير، الوحش يوقف مطاردة ويرجع يدور
        if (distanceToPlayer >= stopChaseDistance)
        {
            isChasing = false;
        }

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Wander();
            CheckIfStuck();
        }
    }

    void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    void Wander()
    {
        wanderTimer += Time.deltaTime;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            ChooseRandomPlace();
        }

        if (wanderTimer >= changePointAfter)
        {
            ChooseRandomPlace();
        }

        if (agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            ChooseRandomPlace();
        }
    }

    void ChooseRandomPlace()
    {
        wanderTimer = 0f;

        for (int i = 0; i < 20; i++)
        {
            Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
            randomDirection += transform.position;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                return;
            }
        }
    }

    void CheckIfStuck()
    {
        stuckTimer += Time.deltaTime;

        if (stuckTimer >= stuckCheckTime)
        {
            float movedDistance = Vector3.Distance(transform.position, lastPosition);

            if (movedDistance < stuckDistance)
            {
                ChooseRandomPlace();
            }

            lastPosition = transform.position;
            stuckTimer = 0f;
        }
    }

    public void StartRage()
    {
        isRage = true;
        agent.speed = rageSpeed;

        if (screamAudio != null)
            screamAudio.Play();
    }

    public void StopRage()
    {
        isRage = false;
        agent.speed = normalSpeed;
    }

    void OnDrawGizmosSelected()
    {

        Gizmos.DrawWireSphere(transform.position, chaseDistance);


        Gizmos.DrawWireSphere(transform.position, stopChaseDistance);
    }
}