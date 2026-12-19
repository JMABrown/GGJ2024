using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FrameCount : MonoBehaviour
{
    private Queue<float> _frameTimes = new Queue<float>(10);
    private float _avgFrameTime;

    public TextMeshProUGUI Text;
    
    // Update is called once per frame
    void Update()
    {
        _frameTimes.Enqueue(Time.deltaTime);

        float total = 0f;
        foreach (var time in _frameTimes)
        {
            total += time;
        }

        float avg = 1.0f / (total / (float)_frameTimes.Count);

        Text.text = "FPS: " + avg.ToString("F1");
    }
}
