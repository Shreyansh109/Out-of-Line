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
    private Animator enemyAnimator;
    private GameObject[] players;

    //----Variables----
    private bool isTouchingTower = false;
    private bool isTowerInFront = false;
    private bool isUpwardPath = false;
    private float movingForce = 60f;
    private GameObject closestPlayer = null;
    private Vector2 enemyPreviousPosition;
    
    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        circleCollider = GetComponent<CircleCollider2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        enemyAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        isTouchingTower = boxCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        isTowerInFront = circleCollider.IsTouchingLayers(LayerMask.GetMask("Tower"));
        isUpwardPath = capsuleCollider.IsTouchingLayers(LayerMask.GetMask("GroundedPath"));
        //isTouchingPlatform = boxCollider.IsTouchingLayers(LayerMask.GetMask("Platform"));
        if (players.Length > 0)
        {
            Chase();
            Climb();
            
        }
    }


    private GameObject FindClosestPlayer()
    {
        if (players.Length == 0)
        {
            return null;
        }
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

    public GameObject GetClosestPlayer()
    {
        return closestPlayer;
    }

    private void Chase()
    {
        // Implement logic to change direction of the enemy
        if (isTouchingTower)
        {
            enemyAnimator.SetBool("isRunning",false);
            return;
        }
        int direction;
        GameObject closestPlayer = FindClosestPlayer();
        if (closestPlayer != null)
        {
            direction = Math.Sign(closestPlayer.transform.position.x - transform.position.x); //-ve for left and +ve for right
            enemyRb.AddForce(new Vector2(direction * movingForce, 0f), ForceMode2D.Force);
            gameObject.transform.localScale = direction > 0 ? new Vector2(1, 1) : new Vector2(-1, 1);
        }
        else
        {
            enemyAnimator.SetBool("isRunning",false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            movingForce = 0f; // Stop moving when colliding with a player
            enemyAnimator.SetBool("isRunning", false);
        }

        if (isTowerInFront)
        {
            movingForce = 50f;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            movingForce = 0f; // Stop moving when colliding with a player
            //enemyAnimator.SetBool("isRunning", false);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            movingForce = 60f; // Resume moving when no longer colliding with a player
            enemyAnimator.SetBool("isRunning", true);
        }

        
        if (!isTowerInFront ) //&& LayerMask.LayerToName(other.gameObject.layer) == "Tower"
        {
            movingForce = 60f;
            enemyAnimator.SetBool("isRunning", true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Tower"))
        {
            enemyPreviousPosition = transform.position;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        StuckPreventor(collision);
    }

    public void GetPlayers()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
    }


    private void StuckPreventor(Collision2D collision)
    {
        // if (collision.gameObject.layer == LayerMask.NameToLayer("Tower"))
        // {
        //     int direction = Math.Sign(transform.position.x - collision.transform.position.x);
        //     gameObject.transform.position = enemyPreviousPosition;
        //     gameObject.transform.Translate(0.1f * direction, 0.1f, 0);
        // }
        if(LayerMask.LayerToName(collision.gameObject.layer) == "Tower" && Physics2D.Distance(boxCollider, collision.gameObject.GetComponent<EdgeCollider2D>()).isOverlapped)
        {
            int direction = Math.Sign(transform.position.x - collision.transform.position.x);
            gameObject.transform.Translate(0.01f * direction, 0.1f, 0);
        }  
    }

    private void Climb()
    {
        //if(!isTowerInFront) return;
        enemyRb.AddForce(new Vector2(0f, 150f*Convert.ToInt32(isUpwardPath)), ForceMode2D.Force);
        //if(isTouchingTower) enemyRb.AddForce(new Vector2(0f, 50f), ForceMode2D.Force);
    }

}