using UnityEngine;

public class Player_Controls : MonoBehaviour
{
    public float vertical;
    //private Vector3 moveVector; // for broken funktion

    public bool ifonland = false;  // changes if character standing on floor
    public float jumpSp = 10.0f;
    public int speed = 10; // player's speed
    public GameObject player_st_pos; // position where you will spawn
    public GameObject player; // charackter
    public Rigidbody rb; // player's rigidbody


    void FixedUpdate()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //MovementLogic(); // broken funktion
        if (ifonland && Input.GetKey(KeyCode.Space))
        {
            Jump();
        }

        vertical = Input.GetAxis("Vertical");

        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed * vertical); // for going forward and backward
            //transform.Translate(Vector3.back * Time.deltaTime * speed * horizontal); // it's for turning around but it's too buggy
        }

        if (Input.GetKey(KeyCode.A)) // for turning left
        {
            transform.Rotate(0, -2, 0);
        }
        if (Input.GetKey(KeyCode.D)) // for turning right
        {
            transform.Rotate(0, 2, 0);
        }
        if (Input.GetKey(KeyCode.R)) // for respawn if you are stuck
        {
            player.transform.position = player_st_pos.transform.position;
            player.transform.rotation = player_st_pos.transform.rotation;
        }
    }
    private void Jump() // funktion for Jumping
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpSp, rb.linearVelocity.z);
        ifonland = false;
    }

    private void OnCollisionEnter(Collision collision) // checks if player toches floor
    {
        if (collision.gameObject.CompareTag("land"))
        {
            ifonland = true;
        }
        if (collision.gameObject.CompareTag("animal"))
        {
            ifonland = true;
        }
        //if (collision.gameObject.CompareTag("Key1"))
        //{
        //ifonland = true;
        //}
    }
}
