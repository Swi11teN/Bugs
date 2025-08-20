using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 5f;
    private float force = 7f;
    public bool isGround = true;
    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    public GameManager gm;
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * horizontal * Time.deltaTime * speed);
        sprite.flipX = horizontal < 0;

        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            rb.AddForce(Vector2.up * force, ForceMode2D.Impulse);
            isGround = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGround = true;
        }

        if (collision.collider.CompareTag("Back"))
        {
            Destroy(collision.gameObject);
            Debug.Log("Back");
        }

        if (collision.gameObject.CompareTag("Bug"))
        {
            Debug.Log("Bug");
            gm.TakeDamage();
        }

        if (collision.collider.CompareTag("NextLevel"))
        {
            gm.NextLevel();
        }

        if (collision.collider.CompareTag("GameOver"))
        {
            gm.GameOver();
        }

        if (collision.collider.CompareTag("Finish"))
        {
            gm.Victory();
            Debug.Log("Finish");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            gm.AddCoin();
            Destroy(collision.gameObject);
        }
    }
}
