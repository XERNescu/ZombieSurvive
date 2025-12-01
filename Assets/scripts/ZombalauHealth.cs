using UnityEditor.Tilemaps;
using UnityEngine;

public class ZombalauHealth : MonoBehaviour
{
    public int health;
    public PlayerBank PlayerBank;
    public ZombalauSpawn zHealth;

    void Start()
    {
     
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        PlayerBank = GameObject.Find("sprite_0").GetComponent<PlayerBank>();
        PlayerBank.Bank += 10;
        if (health <= 0)
        {
            Destroy(gameObject);
            PlayerBank.Bank += 100;
        }
    }
}
