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
        if (Health <= 0) Destroy(gameObject);
    }
}
