using UnityEngine;

public class Tiger_move_scr : MonoBehaviour
{
    public float speed = 30;
    public float rotato_speed = 80;
    public float blend = 0f;

    public Animator animator;

    void Start()
    {

        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        float mouse_Rotate = Input.GetAxis("Mouse X"); 

        transform.Translate(Vector3.forward * Time.deltaTime * speed * vertical);
        transform.Rotate(Vector3.up * Time.deltaTime * rotato_speed * horizontal);
        transform.Rotate(Vector3.up * Time.deltaTime * rotato_speed * mouse_Rotate);

        if(vertical > 0)
        {
            blend = Mathf.Clamp(vertical, 0, 1);

        }
        else if(vertical < 0)
        {
            blend = 0;
        }

        animator.SetFloat("Blend", blend);

    }




}
