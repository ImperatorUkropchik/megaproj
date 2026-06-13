using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScr : MonoBehaviour
{
    public Rigidbody rb;
    private Transform player;
    public float speed = 4f;
    private float Health = 100;

    private void Start()
    {
        player = GameObject.Find("Player").transform;
        gameObject.GetComponent<AudioSource>().pitch = Random.Range(0.3f, 2);
        gameObject.GetComponent<AudioSource>().Play();
    }
    void FixedUpdate()
    {
        Vector3 dir = (player.position - transform.position).normalized;

        // Поворот к игроку
        transform.rotation = Quaternion.LookRotation(dir);

        // Движение через Rigidbody
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }
    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            GameObject.Find("Canvas").GetComponent<CanvaSCR>().kills++;
            Destroy(gameObject);
        }
    }
}
