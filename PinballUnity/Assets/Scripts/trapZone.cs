using UnityEngine;
using System.Collections;

public class trapZone : MonoBehaviour
{
    [SerializeField] GameObject trapWall;
    [SerializeField] GameObject bumperPrefab;
    bool touchedBall;
    void Start()
    {
        
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    Debug.Log("touchhh");
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        Debug.Log("touch baaaaaalllllll!!!!!");
    //        trapZoneTrigger();
    //    }
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("touchhh");
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("touch baaaaaalllllll!!!!!");
            trapZoneTrigger();
        }
    }

    public void trapZoneTrigger()
    {
        if (!touchedBall)
        {
            StartCoroutine(spawnWall());
        }
        touchedBall = true;
    }

    IEnumerator spawnWall()
    {
        float wallOffsetX = 1;
        float wallOffsetY = 1;
        float bumperOffsetX = -0.5f;
        float bumperOffsetY = -0.5f;
        //GameObject bumper = Instantiate(bumperPrefab, new Vector2(transform.position.x + bumperOffsetX, transform.position.y + bumperOffsetY), Quaternion.identity);
        GameObject wallRight = Instantiate(trapWall, new Vector2(transform.position.x + wallOffsetX, transform.position.y), Quaternion.Euler(0, 0, 0));
        GameObject wallLeft  =  Instantiate(trapWall, new Vector2(transform.position.x - wallOffsetX, transform.position.y), Quaternion.Euler(0, 0, 0));
        GameObject wallUp    = Instantiate(trapWall, new Vector2(transform.position.x, transform.position.y + wallOffsetY), Quaternion.Euler(0, 0, 90));
        GameObject wallDown  = Instantiate(trapWall, new Vector2(transform.position.x, transform.position.y - wallOffsetY), Quaternion.Euler(0, 0, 90));
        yield return new WaitForSeconds(2);
        //Destroy(bumper.gameObject);
        Destroy(wallRight.gameObject);
        Destroy(wallLeft.gameObject);
        Destroy(wallUp.gameObject);
        Destroy(wallDown.gameObject);
        touchedBall = false;
    }

    void Update()
    {
        
    }
}
