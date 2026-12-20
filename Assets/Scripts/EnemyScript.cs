using UnityEngine;
using System;

public class EnemyScript : MonoBehaviour
{
    //----Components----
    private Rigidbody2D enemyRb;
    private BoxCollider2D boxCollider;
    private GameObject[] players;

    //----Variables----
    private bool isTouchingTower = false;
    private float movingForce = 60f;
    
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        print(boxCollider);
    }

    private void Update()
    {
        isTouchingTower = boxCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        //isTouchingPlatform = boxCollider.IsTouchingLayers(LayerMask.GetMask("Platform"));
        if (players.Length > 0 && !isTouchingTower)
        {
            Chase();
        }
    }


    private GameObject GetClosestPlayer()
    {
        if (players.Length == 0)
        {
            return null;
        }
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
        print("Chasing player");
        int direction;
        GameObject closestPlayer = GetClosestPlayer();
        if (closestPlayer != null)
        {
            direction = Math.Sign(closestPlayer.transform.position.x - transform.position.x);
            enemyRb.AddForce(new Vector2(direction * movingForce, 0f), ForceMode2D.Force);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            movingForce = 0f; // Stop moving when colliding with a player
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            movingForce = 60f; // Resume moving when no longer colliding with a player
        }
    }

    public void GetPlayers()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
        print(players.Length);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        StuckPreventor(collision);
    }

    private void StuckPreventor(Collision2D collision)
    {
        if(LayerMask.LayerToName(collision.gameObject.layer) == "Tower" && Physics2D.Distance(boxCollider, collision.gameObject.GetComponent<EdgeCollider2D>()).isOverlapped)
        {
            int direction = Math.Sign(transform.position.x - collision.transform.position.x);
            gameObject.transform.Translate(0.01f * direction, 0, 0);
        }  
    }

}
