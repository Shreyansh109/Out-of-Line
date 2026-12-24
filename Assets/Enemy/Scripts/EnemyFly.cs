using UnityEngine;

public class EnemyFly : MonoBehaviour
{
    //---Componets---
    private EnemyScript enemyScript;
    private Rigidbody2D enemyRb;

    //---Variables---
    private bool isTouchingFlyPath = false;
    private GameObject[] inAirPlatforms;
    GameObject closestPlatform = null;

    void Start()
    {
        enemyScript = GetComponent<EnemyScript>();
        enemyRb = GetComponent<Rigidbody2D>();
        inAirPlatforms = GameObject.FindGameObjectsWithTag("InAirPlatform");
    }

    // Update is called once per frame
    void Update()
    {
        TeleportToPlayer();
    }

    private void TeleportToPlayer()
    {
        if(enemyScript.GetClosestPlayer() == null)  return;

        if(!enemyScript.GetClosestPlayer().GetComponent<BoxCollider2D>().IsTouchingLayers(LayerMask.GetMask("InAirPlatform"))) return;

        gameObject.transform.position = new Vector2(enemyScript.GetClosestPlayer().transform.position.x + (TeleportDirection()*2), enemyScript.GetClosestPlayer().transform.position.y);


    }

    private int TeleportDirection()
    {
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
            float distance = Vector2.Distance(transform.position, position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlatform = platform;
            }
        }

        return closestPlatform;
    }
}
