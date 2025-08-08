
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float horizontalInput;
    public float verticalInput;
    public float speed = 5f;
    public Vector3 orignal;
    private bool IsGameStarted = false;
    private int pauseCount = 0;
    void Start()
    {
        orignal = GetComponent<Transform>().localScale;

    }

    // Update is called once per frame
    private void Update()
    {
        //this is pause section

        if (Input.GetKeyDown("p"))
        {
            if (pauseCount == 0)
            {
                Time.timeScale = 0f;
                pauseCount++;
                Debug.Log("this is up one");
                Debug.Log(pauseCount);
            }
            else if (pauseCount == 1)
            {
                Time.timeScale = 1f;
                pauseCount = 0;
                Debug.Log("this is down one");
                Debug.Log(pauseCount);
            }
        }
    }
    void FixedUpdate()
    {
        //this is Code for starting game
            if (Input.GetKey("f"))
            {
                IsGameStarted = true;
            }
        //this is Code for quiting game
            if (Input.GetKey(KeyCode.Escape))
            {
                IsGameStarted = false;
                GetComponent<Transform>().localScale = orignal;
            }

      
        //this is where all logic of movement is applied
        if (IsGameStarted)
        {
            verticalInput = Input.GetAxis("Vertical");
            GetComponent<Transform>().Rotate(Vector3.forward * speed * Time.deltaTime * verticalInput);
            horizontalInput = Input.GetAxis("Horizontal");
            GetComponent<Transform>().Rotate(Vector3.right * speed * Time.deltaTime * horizontalInput);
            if (Input.GetKey("space"))
                {
                    if (transform.localScale.magnitude < 10)
                        {
                            transform.localScale = GetComponent<Transform>().localScale * 1.01f;

                        }
                }
                else if (!Input.GetKey("space"))
                {
                        if (transform.localScale.magnitude > 2f)
                            {
                                transform.localScale = GetComponent<Transform>().localScale * 0.99f;
                            }
                }
        }
       
    }
}
