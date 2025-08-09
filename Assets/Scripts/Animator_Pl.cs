using UnityEngine;

public class Animator_Pl : MonoBehaviour
{
    public Animator Player;

    
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            Player.SetBool("Walk", true);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            Player.SetBool("Walk_back", true);
        }
        else if (Input.GetKey(KeyCode.Q))
        {
            Player.SetBool("Dance", true);
        }
        else
        {
            Player.SetBool("Dance", false);
            Player.SetBool("Walk", false);
            Player.SetBool("Walk_back", false);
        }
    }
}
