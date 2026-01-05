using UnityEngine;
using TMPro;
using System;

public class Uiskript : MonoBehaviour
{
    private GameObject bulet;
    public TextMeshProUGUI x1;
    public TextMeshProUGUI x2;
    public TextMeshProUGUI y1;
    public GameObject panel;
    public bool IsFinis = false;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (bulet != null)
        {
            x1.text = "x:" + Convert.ToString(bulet.transform.position.x);
            x2.text = "x:" + Convert.ToString(bulet.transform.position.x);
            y1.text = "y:" + Convert.ToString(bulet.transform.position.y);
        }
        else
        {
            if (FindObjectOfType<buletStroitel>() != null)
            {
                bulet = FindObjectOfType<buletStroitel>().gameObject;
            }
        }

        if (IsFinis)
        {
            panel.SetActive(true);
        }
    }

    public void ExitFromGame()
    {
        Application.Quit();
    }
}
