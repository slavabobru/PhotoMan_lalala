using TMPro;
using UnityEngine;

public class CameraMove_script : MonoBehaviour
{
    public Camera camera1;
    public Camera camera2;
    public Light vspishka;
    public Canvas camvas;
    public TextMeshProUGUI ScoreText;
    public int ScoreCount;
    public int r = 1;
    void Start()
    {
        camera1.enabled = true;
        camera2.enabled = false;
        vspishka.intensity = 0;
        camvas.enabled = false;
        ScoreCount = 0;
        ScoreText.text = "SCORE: " + ScoreCount.ToString();
        r = 1;
    }
    void MainKamera()
    {
        camera1.enabled = true;
        camera2.enabled = false;
        camvas.enabled = false;
    }
    void Photoaparat()
    {
        camera1.enabled = false;
        camera2.enabled = true;
        camvas.enabled = true;
    }
    
    void Update()
    {
        
        if (Input.GetKey(KeyCode.E))
        {
            if (r == 1)
            {
                Photoaparat();
                r = 0;
            }
            else if (r == 0)
            {
                MainKamera();
                r = 1;
            }
            
        }

        if (Input.GetKey(KeyCode.Mouse0)&&r==0)
        {
            vspishka.intensity = 1;
            Ray ray = camera2.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("animal"))
                {
                    ScoreCount++;
                    ScoreText.text = "SCORE: " + ScoreCount.ToString();
                }
            }
        }
        else
        {
            vspishka.intensity = 0;
        }

    }
}
