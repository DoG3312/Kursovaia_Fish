using System.Collections.Generic;
using UnityEngine;

public class menuskripts : MonoBehaviour
{
    public List<GameObject> panels;

    public void CloseAllPanels()
    {
        for (int i = 0; i < panels.Count; i++) 
        {
            panels[i].SetActive(false);
        }
    }

    public void OpenMenu()
    {
        CloseAllPanels();
        panels[0].SetActive(true);
    }

    public void OpenTrenie()
    {
        CloseAllPanels();
        panels[1].SetActive(true);
    }

    public void OpenPogreshnost()
    {
        CloseAllPanels();
        panels[2].SetActive(true);
    }

    public void OpenAnglSlova()
    {
        CloseAllPanels();
        panels[3].SetActive(true);
    }
    
    public void OpenDiskretka()
    {
        CloseAllPanels();
        panels[4].SetActive(true);
    }

    public void OpenMetodNaimKvadratov()
    {
        CloseAllPanels();
        panels[5].SetActive(true);
    }

    public void OpenMurawei()
    {
        CloseAllPanels();
        panels[6].SetActive(true);
    }

    public void OpenZadachaKoshi()
    {
        CloseAllPanels();
        panels[7].SetActive(true);
    }
}
