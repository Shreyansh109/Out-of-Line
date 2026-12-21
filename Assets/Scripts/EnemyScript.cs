using UnityEngine;
using System;
using System.Runtime.CompilerServices;

public class EnemyScript : MonoBehaviour
{
    //----Components----
    private Rigidbody2D enemyRb;
    private BoxCollider2D boxCollider;
    private CircleCollider2D circleCollider;
    private CapsuleCollider2D capsuleCollider;
    private GameObject[] players;

    //----Variables----
    private bool isTouchingTower = false;
    private bool isTowerInFront = false;
    private bool isUpwardPath = false;
    private float movingForce = 60f;
    
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        circleCollider = GetComponent<CircleCollider2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
    }

    private void Update()
    {
        isTouchingTower = boxCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        isTowerInFront = circleCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        isUpwardPath = capsuleCollider.IsTouchingLayers(LayerMask.GetMask("Path"));
        //isTouchingPlatform = boxCollider.IsTouchingLayers(LayerMask.GetMask("Platform"));
        if (players.Length > 0)
        {
            Chase();
            Climb();
            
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
        if(isTouchingTower) return;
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

    private void Climb()
    {
        if(!isTouchingTower) return;
        print("Climbing");
        enemyRb.AddForce(new Vector2(0f, 8f*Convert.ToInt32(isUpwardPath)), ForceMode2D.Impulse);
    }

}