using UnityEngine;

public class ClippingPreventor : MonoBehaviour
{
    private EnemyFly enemyFly;
    void Start()
    {
        enemyFly = GetComponent<EnemyFly>();
    }

    private void TeleportToPlayer()
    {
        if(enemyScript.GetClosestPlayer() == null || !canTeleport)  return;

        if(!enemyScript.GetClosestPlayer().GetComponent<BoxCollider2D>().IsTouchingLayers(LayerMask.GetMask("InAirPlatform"))) return;
        
        if(FindClosestInAirPlatfrom(new Vector2(enemyScript.GetClosestPlayer().transform.position.x, enemyScript.GetClosestPlayer().transform.position.y)).name == enemyOnPlatform.name) return;
        
        float error = 0f;

        int direction = TeleportDirection();
        
        gameObject.transform.position = new Vector2(enemyScript.GetClosestPlayer().transform.position.x + (direction*2) - error, enemyScript.GetClosestPlayer().transform.position.y);
        
        if (enemyAnimator.GetCurrentAnimatorStateInfo(0).IsName("Spawn")) return;

        enemyAnimator.SetTrigger("Spawn");
        canTeleport = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Preventor"))
        {
            
        }
    }
}
