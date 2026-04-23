using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform[] patrolPoints;      
    public float patrolSpeed = 2f;        
    public float chaseSpeed = 4f;         
    public float viewRadius = 5f;         
    public LayerMask obstacleLayer;       

    private int currentPatrolIndex = 0;
    private Transform player;
    private bool chasingPlayer = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null) return;

        // Проверяем видимость игрока
        chasingPlayer = CanSeePlayer();

        if (chasingPlayer)
        {
            // Гоняемся за игроком, но не убиваем
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * chaseSpeed * Time.deltaTime;
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Transform targetPoint = patrolPoints[currentPatrolIndex];
        Vector3 direction = (targetPoint.position - transform.position).normalized;
        transform.position += direction * patrolSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        }
    }

    bool CanSeePlayer()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        if (directionToPlayer.magnitude > viewRadius)
            return false;

        // Проверяем препятствия
        if (Physics2D.Raycast(transform.position, directionToPlayer.normalized, directionToPlayer.magnitude, obstacleLayer))
            return false;

        return true;
    }

    // Новый метод: убивает игрока при столкновении с коллайдером
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Die();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, viewRadius);
    }
}