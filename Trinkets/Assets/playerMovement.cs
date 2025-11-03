using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float HorizontalMovement = Input.GetAxisRaw("Horizontal");
        rb.velocity = Vector2.right * HorizontalMovement * speed;
    }
}