using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class muraweyStarting : MonoBehaviour
{
    public TMP_InputField colichestwoMurawew;
    public hraniliche hraniliche;
    public void StartMurawey()
    {
        hraniliche.colichestvoMurawew = Convert.ToInt32(colichestwoMurawew.text);
        SceneManager.LoadScene("murawey");
    }
}
