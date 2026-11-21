using System;
using TMPro;
using UnityEngine;
using Yakapedia;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text displayText;
    
    private float _startTime;

    private void Start()
    {
        _startTime = Time.time;
    }

    private void Update()
    {
        var elapsed = TimeSpan.FromSeconds(Time.time - _startTime);
        displayText.text = $"<mspace=0.6em>{elapsed:mm':'ss'.'fff}</mspace>";;
    }
}
