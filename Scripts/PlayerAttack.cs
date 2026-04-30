using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int danio = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.RecibirDanio(danio);
        }
    }
}