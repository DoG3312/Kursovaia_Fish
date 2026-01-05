using UnityEngine;
using TMPro;
using System;

public class AnglProverkSlov : MonoBehaviour
{
    [Header("TMP")]
    public TextMeshProUGUI slovaUI;
    public TextMeshProUGUI helpAnglSlov;
    [Header("Data")]
    public AnglSlovaData slovaData;
    [Header("Filds")]
    public TMP_InputField slovaFild;

    public int index = 0;
    private bool isSvipe=false;
    private bool upOrDaun=true;

    private void Start()
    {
        slovaFild.onValueChanged.AddListener(ProverkaSlova);
    }

    public void StartTrenirivki()
    {
        helpAnglSlov.text = "";
        if (!isSvipe)
        {
            slovaUI.text = slovaData.rusSlova[index];
        }
        else
        {
            slovaUI.text = slovaData.anglSlova[index];
        }
    }

    public void ProverkaSlova(string text)
    {
        string normText = text.ToLower();
        if (!isSvipe)
        {
            if (slovaData.anglSlova[index] == normText)
            {
                slovaFild.text = null;
                helpAnglSlov.text = "";

                if (upOrDaun) index++; else index--;
                
                if (index == slovaData.anglSlova.Count || index == -1)
                {
                    if (upOrDaun) index = 0; else index = slovaData.anglSlova.Count - 1;
                }
                StartTrenirivki();
            }
        }
        else
        {
            if (slovaData.rusSlova[index] == normText)
            {
                slovaFild.text = null;
                helpAnglSlov.text = "";

                if (upOrDaun) index++; else index--;

                if (index == slovaData.anglSlova.Count || index == -1)
                {
                    if (upOrDaun) index = 0; else index = slovaData.anglSlova.Count - 1;
                }
                StartTrenirivki();
            }
        }
        
    }

    public void Helper()
    {
        if (!isSvipe)
        {
            helpAnglSlov.text = slovaData.anglSlova[index];
        }
        else
        {
            helpAnglSlov.text = slovaData.rusSlova[index];
        }
    }

    public void Svipe()
    {
        isSvipe = !isSvipe;
        if (upOrDaun) index = 0; else index = slovaData.anglSlova.Count - 1;
        StartTrenirivki();
    }

    public void UpOrDaun()
    {
        upOrDaun = !upOrDaun;
        if (upOrDaun)
        {
            index = 0;
        }
        else
        {
            index = slovaData.anglSlova.Count-1;
        }
        StartTrenirivki();
    }

    public void Urok(AnglSlovaData slova)
    {
        slovaData = slova;

        index = 0;
        isSvipe = false;
        upOrDaun = true;

        StartTrenirivki();
    }

}
