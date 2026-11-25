using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class CountDown : MonoBehaviour
{

    private float base_Time = 120f;
    private float start_Time;
    public float active_Time;

    public TMP_Text CountDownText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        start_Time = base_Time;
    }

    // Update is called once per frame
    void Update()
    {
        active_Time = base_Time -= Time.deltaTime;

        CountDownText.text = active_Time.ToString();

        if (active_Time < 0)
        {
            Time.timeScale = 0.0000001f;
            CountDownText.text = "TIMES UP!";
        }
    }

}
