using System;
using UnityEngine;

public class Enemy_Follow_Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float speedAfterPlayerDeath = 5f;
    [SerializeField] private float smothing = 0.1f;


    [Header("Separation")]
    [SerializeField] private float separationRadius = 1.5f;
    [SerializeField] private float separationForce = 2f;


    private Vector2 currentVelocity;

    private bool playerIsDead = false;

    private GameObject player;

    private Rigidbody2D rb;

    private Vector2 lastDirection;

    private Collider2D[] neighbors = new Collider2D[20];


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    if (rb == null)
        rb = gameObject.AddComponent<Rigidbody2D>();

    int enemyLayer = LayerMask.NameToLayer("Enemy");
    Physics2D.IgnoreLayerCollision(enemyLayer, enemyLayer, true);
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }


    void Update()
    {
        if (!SessionManager.Instance.isPlayerAlive)
        {
            return;
        }


        if (player == null || !player.activeInHierarchy || playerIsDead)
            return;

        lastDirection = (player.transform.position - transform.position).normalized;
    }
    

    void FixedUpdate()
    {
        if (!SessionManager.Instance.isPlayerAlive)
        {
            return;
        }

    Vector2 separation = GetSeparationForce() * separationForce;
    Vector2 targetVelocity;

    if (playerIsDead)
    {
        targetVelocity = lastDirection * speedAfterPlayerDeath + separation;
    }

    else if (player == null || !player.activeInHierarchy)
    {
        targetVelocity = Vector2.zero;
    }

    else
    {
        targetVelocity = lastDirection * speed + separation;
    }

    currentVelocity = Vector2.Lerp(currentVelocity, targetVelocity, smothing);
    rb.linearVelocity = currentVelocity;
    }

    Vector2 GetSeparationForce()
{
    Vector2 separation = Vector2.zero;
    
    ContactFilter2D filter = new ContactFilter2D();
    filter.useTriggers = true;
    
    int count = Physics2D.OverlapCircle(
        transform.position,
        separationRadius,
        filter,
        neighbors
    );

    for (int i = 0; i < count; i++)
    {
        if (neighbors[i].gameObject == gameObject) continue;
        if (!neighbors[i].GetComponent<Enemy_Follow_Player>()) continue;

        Vector2 direction = (Vector2)transform.position - (Vector2)neighbors[i].transform.position;
        float distance = direction.magnitude;

        if (distance > 0)
         separation += direction.normalized / distance;
    }

    return separation;
}

    public void OnPlayerDied()
    {
        playerIsDead = true;

        if (player != null)
        {
            Physics2D.IgnoreCollision(
                GetComponent<Collider2D>(),
                player.GetComponent<Collider2D>()
                );
            player = null;
        }
    }
}