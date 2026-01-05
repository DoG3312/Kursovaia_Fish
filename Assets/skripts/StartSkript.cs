using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class StartSkript : MonoBehaviour
{
    public TMP_InputField x1;
    public TMP_InputField y1;
    public TMP_InputField x2;
    public TMP_InputField y2;

    public hraniliche hraniliche;

    public void StartSistem()
    {
        hraniliche.x1 = Convert.ToSingle(x1.text);
        hraniliche.y1 = Convert.ToSingle(x2.text);
        hraniliche.x2 = Convert.ToSingle(y1.text);
        hraniliche.y2 = Convert.ToSingle(y2.text);

        if (hraniliche.y2 != 0)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    public void ExitFromGame()
    {
        Application.Quit();
    }

}
