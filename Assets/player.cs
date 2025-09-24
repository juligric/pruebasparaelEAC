using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    public int health = 100;
    public float speed = 5f;

    void Update()
    {
        // Movimiento simple con WASD / flechas
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0, v) * speed * Time.deltaTime;
        transform.Translate(move, Space.World);
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        Debug.Log("Vida actual: " + health);

        if (health <= 0)
        {
            Debug.Log("GAME OVER");
        }
    }
}




