using UnityEngine;

public class NoteObject : MonoBehaviour
{
    public bool canBePressed;
    public KeyCode keyToPress;
    private bool hasBeenHit = false;


    public GameObject hitEffect, goodEffect, perfectEffect, missEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.hasStarted)
        {
            transform.position -= new Vector3(0f, GameManager.instance.speed * Time.deltaTime, 0f);
        }

        if (Input.GetKeyDown(keyToPress))
        {
            if (canBePressed && !hasBeenHit)
            {
                hasBeenHit = true;
                gameObject.SetActive(false);
                //GameManager.instance.NoteHit();

                if (Mathf.Abs(transform.position.y) > 0.25)
                {
                    //Debug.Log("hit");
                    GameManager.instance.NormalHit();
                    Instantiate(hitEffect, transform.position, hitEffect.transform.rotation);
                }
                else if (Mathf.Abs(transform.position.y) > 0.05)
                {
                    //Debug.Log("good hit");
                    GameManager.instance.GoodHit();
                    Instantiate(goodEffect, transform.position, goodEffect.transform.rotation);

                }
                else
                {
                    //Debug.Log("perfect hit");
                    GameManager.instance.PerfectHit();
                    Instantiate(perfectEffect, transform.position, perfectEffect.transform.rotation);

                }

            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Activator"))
        {
            canBePressed = true;
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Activator") && !hasBeenHit)
        {
            canBePressed = false;
            GameManager.instance.NoteMiss();
            gameObject.SetActive(false);
            Instantiate(missEffect, transform.position, missEffect.transform.rotation);
        }
    }


}
