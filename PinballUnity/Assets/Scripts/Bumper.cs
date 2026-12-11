using UnityEngine;
using System.Collections;

public class Bumper : MonoBehaviour
{
    GameObject ball;
    Rigidbody2D ballRb;
    ball ballsc;
    public float bumpForce = 10f;
    void Start()
    {
        ballsc = FindAnyObjectByType<ball>();
        ball = FindAnyObjectByType<ball>().gameObject;
        ballRb = ball.GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(bumperCollision());
        }
    }

    IEnumerator bumperCollision()
    {
        Vector2 bumpDir = (ball.transform.position - transform.position).normalized;
        ballRb.linearVelocity = bumpDir * bumpForce + (ballRb.linearVelocity / 10);
        float bumperSizeInc = 0.5f;
        SpriteRenderer collisionRender = gameObject.GetComponent<SpriteRenderer>();
        collisionRender.color = Color.yellow;
        gameObject.GetComponent<CircleCollider2D>().enabled = false;
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.01f);
            collisionRender.transform.localScale = new Vector3(collisionRender.transform.localScale.x + bumperSizeInc, collisionRender.transform.localScale.y + bumperSizeInc, collisionRender.transform.localScale.z);
        }
        StartCoroutine(ballsc.freezeFrame(0.1f));
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.01f);
            collisionRender.transform.localScale = new Vector3(collisionRender.transform.localScale.x - bumperSizeInc, collisionRender.transform.localScale.y - bumperSizeInc, collisionRender.transform.localScale.z);
        }
        collisionRender.color = Color.white;
        yield return new WaitForSeconds(0.3f);
        gameObject.GetComponent<CircleCollider2D>().enabled = true;
        yield return null;
    }
    void Update()
    {
        
    }
}
