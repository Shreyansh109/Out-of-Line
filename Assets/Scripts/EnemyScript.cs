using UnityEngine;
using System;

public class EnemyScript : MonoBehaviour
{
    private Rigidbody2D enemyRb;
    private BoxCollider2D boxCollider;
    private GameObject[] players;
    private bool isTouchingTower;
    private bool isTouchingPlatform;
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        players = GameObject.FindGameObjectsWithTag("Player");
    }

    private void Update()
    {
        isTouchingPlatform = boxCollider.IsTouchingLayers(LayerMask.GetMask("Platform"));
        isTouchingTower = boxCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        if (isTouchingPlatform)
        {
            enemyRb.gravityScale = 0f;
        }
        if (players.Length > 0 && !isTouchingTower)
        {
            Chase();
        }
    }

    private GameObject GetClosestPlayer()
    {
        GameObject closestPlayer = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject player in players)
        {
            float distance = Vector2.Distance(transform.position, player.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlayer = player;
            }
        }

        return closestPlayer;
    }

    private void Chase()
    {
        // Implement logic to change direction of the enemy
        int direction;
        GameObject closestPlayer = GetClosestPlayer();
        if (closestPlayer != null)
        {
            direction = Math.Sign(closestPlayer.transform.position.x - transform.position.x);
            enemyRb.AddForce(new Vector2(direction * 10f, 0f), ForceMode2D.Force);
        }
    }

}
