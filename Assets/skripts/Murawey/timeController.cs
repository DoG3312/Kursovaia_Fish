using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class timeController : MonoBehaviour
{
    public float timeSpeed = 1.0f;
    public void TimeIncrise()
    {
        timeSpeed *= 2;
        Time.timeScale = timeSpeed;
    }
    public void TimeReduce()
    {
        timeSpeed /= 2;
        Time.timeScale = timeSpeed;
    }
}
