using UnityEngine;

public class ClippingPreventor : MonoBehaviour
{
    private EnemyScript enemyScript;
    private GameObject closestPlayer;
    void Start()
    {
        enemyScript = GetComponent<EnemyScript>();
    }

    private void TeleportToPlayer()
    {
        closestPlayer = enemyScript.GetClosestPlayer();
        if(closestPlayer == null) return;
        print("Teleporting to player");
        gameObject.transform.position = new Vector2(closestPlayer.transform.position.x-2f, closestPlayer.transform.position.y+ 0.5f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Preventor"))
        {
            TeleportToPlayer();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Preventor"))
        {
            TeleportToPlayer();
        }
    }
}
