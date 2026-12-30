using UnityEngine;

public class EnemyFly : MonoBehaviour
{
    //---Componets---
    private EnemyScript enemyScript;
    private Rigidbody2D enemyRb;
    private BoxCollider2D boxCollider;
    private Animator enemyAnimator;

    //---Variables---
    private bool isTouchingInAirPlatform = false;
    private bool canTeleport = false;
    private GameObject enemyOnPlatform = null;
    private GameObject[] inAirPlatforms;
    GameObject closestPlatform = null;
    GameObject previousCollision = null;

    void Start()
    {
        enemyScript = GetComponent<EnemyScript>();
        enemyRb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        enemyAnimator = GetComponent<Animator>();
        inAirPlatforms = GameObject.FindGameObjectsWithTag("InAirPlatform");
        previousCollision = GameObject.FindGameObjectsWithTag("Enemy")[0];
    }

    // Update is called once per frame
    void Update()
    {
        isTouchingInAirPlatform = boxCollider.IsTouchingLayers(LayerMask.GetMask("InAirPlatform"));
        TeleportToPlayer();
    }

    private void TeleportToPlayer()
    {
        if(enemyScript.GetClosestPlayer() == null || !canTeleport)  return;
        print("first gate passed");

        if(!enemyScript.GetClosestPlayer().GetComponent<BoxCollider2D>().IsTouchingLayers(LayerMask.GetMask("InAirPlatform"))) return;
        print("second gate passed");
        
        if(FindClosestInAirPlatfrom(new Vector2(enemyScript.GetClosestPlayer().transform.position.x, enemyScript.GetClosestPlayer().transform.position.y)).name == enemyOnPlatform.name) return;
        print("third gate passed");
        
        float error = 0f;

        int direction = TeleportDirection();
        
        gameObject.transform.position = new Vector2(enemyScript.GetClosestPlayer().transform.position.x + (direction*2) - error, enemyScript.GetClosestPlayer().transform.position.y);
        
        if (enemyAnimator.GetCurrentAnimatorStateInfo(0).IsName("Spawn")) return;
        print("fourth gate passed");

        enemyAnimator.SetTrigger("Spawn");
        canTeleport = false;
    }

    private int TeleportDirection()
    {

        //return -1;
        
        //player info
        GameObject closestPlayer = enemyScript.GetClosestPlayer(); //get which player we want to reach
        Vector2 closestPlayerPosition = closestPlayer.transform.position;
        
        //platform info
        closestPlatform = FindClosestInAirPlatfrom(closestPlayerPosition); //get platform where we want to teleport

        if (closestPlatform.transform.position.x > closestPlayerPosition.x)
        {
            return 1;
        }
        else
        {
            return -1;
        }
    }

    private GameObject FindClosestInAirPlatfrom(Vector2 position)
    {
        float closestDistance = Mathf.Infinity;

        foreach (GameObject platform in inAirPlatforms)
        {
            float distance = Vector2.Distance(platform.transform.position, position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlatform = platform;
            }
        }

        return closestPlatform;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player")) return;
        enemyOnPlatform = collision.gameObject;
        if (previousCollision.name != enemyOnPlatform.name)
        {
            previousCollision = enemyOnPlatform;
            canTeleport = true;
        }
    }
}
