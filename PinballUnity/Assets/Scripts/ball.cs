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
        //if (collision.gameObject.CompareTag("Bumper"))
        //{
        //    StartCoroutine(bumperCollision(collision.gameObject));
        //}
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
