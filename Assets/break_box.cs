using UnityEngine;
using System.Collections;

public class break_box : MonoBehaviour
{
    public float breakDelay = 1f; 
    public float animationDuration = 1f; 

    public Animator anim;
    public Collider boxCollider;
    public GameObject hiddenTrap;
    private bool isBreaking;
    private bool playerOnTop;
    private float timer;


    private void Awake(){
        anim = GetComponent<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (playerOnTop && !isBreaking)
        {
            timer += Time.deltaTime;
            if (timer >= breakDelay)
            {
                StartCoroutine(StartBreaking());
            }
        }
        print(timer);
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Something collided with Break_box: "
              + collision.gameObject.name);

        if (collision.rigidbody != null &&
            collision.rigidbody.CompareTag("Player"))
        {
            Debug.Log("PLAYER DETECTED!");

            playerOnTop = true;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player left platform!");
            playerOnTop = false;
            timer = 0f;
        }
    }
    IEnumerator StartBreaking()
        {
            isBreaking = true;

            anim.SetTrigger("trigger");

            yield return new WaitForSeconds(animationDuration);

            GetComponent<Collider2D>().enabled = false;

            if (hiddenTrap != null)
            {
                hiddenTrap.transform.SetParent(null, true);
                hiddenTrap.SetActive(true);
            }

            Destroy(gameObject);
        }
}
