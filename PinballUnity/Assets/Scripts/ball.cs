using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ball : MonoBehaviour
{
    void Start()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bumper"))
        {
            StartCoroutine(bumperCollision(collision.gameObject));
        }
    }

    IEnumerator bumperCollision(GameObject collision)
    {
        float bumperSizeInc = 0.5f;
        SpriteRenderer collisionRender = collision.GetComponent<SpriteRenderer>();
        collisionRender.color = Color.yellow;
        collision.GetComponent<CircleCollider2D>().enabled = false;
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.01f);
            collisionRender.transform.localScale = new Vector3(collisionRender.transform.localScale.x + bumperSizeInc, collisionRender.transform.localScale.y + bumperSizeInc, collisionRender.transform.localScale.z);
        }
        StartCoroutine(freezeFrame(0.1f));
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(0.01f);
            collisionRender.transform.localScale = new Vector3(collisionRender.transform.localScale.x - bumperSizeInc, collisionRender.transform.localScale.y - bumperSizeInc, collisionRender.transform.localScale.z);
        }
        collisionRender.color = Color.white;
        yield return new WaitForSeconds(0.3f);
        collision.GetComponent<CircleCollider2D>().enabled = true;
        yield return null;
    }
    
    void Update()
    {
        
    }

    public IEnumerator freezeFrame(float freezeTime)
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(freezeTime);
        Time.timeScale = 1;
    }
}
