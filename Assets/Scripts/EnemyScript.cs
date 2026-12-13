using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;

    [Header("References")]
    [SerializeField] private BoxCollider2D towerCollider;

    private Rigidbody2D rb;

    private bool hasFlownAtTower;
    private Transform target;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (target == null)
            ChooseRandomPlayer();
    }

    private void FixedUpdate()
    {
        if (target != null)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
        }

        EnemyFly();
    }

    private void ChooseRandomPlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        if (players.Length == 0)
            return;

        target = players[Random.Range(0, players.Length)].transform;
    }

    private void EnemyFly()
    {
        bool isTouchingTower = towerCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        bool playerIsAbove = target != null && target.position.y > transform.position.y;

        if (!isTouchingTower || !playerIsAbove)
            hasFlownAtTower = false;

        if (!isTouchingTower || !playerIsAbove || hasFlownAtTower)
            return;

        rb.AddForce(new Vector2(0f, 8f), ForceMode2D.Impulse);
        hasFlownAtTower = true;
    }
}
