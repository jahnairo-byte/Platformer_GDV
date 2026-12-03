using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
           Player player = collision.gameObject.GetComponent<Player>();
           player.coins += 1;
           Destroy(gameObject);
        }
    }
}
