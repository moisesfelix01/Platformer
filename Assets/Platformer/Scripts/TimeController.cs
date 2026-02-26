using TMPro;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    public TextMeshProUGUI timeText;

    float timeLeft = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft -= Time.deltaTime;
        timeText.text = $"TIME\n{((int)timeLeft).ToString()}";
        if(timeLeft <= 0)
        {
            Debug.Log("Game over, times up!");
        }
    }
}
