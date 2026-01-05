using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_ZadachaCoshi : MonoBehaviour
{
    public List<GameObject> metods;

    public void OpenMetod(int number)
    {
        KloseAll();
        metods[number].SetActive(true);
    }

    public void KloseAll()
    {
        for (int i = 0; i < metods.Count; i++)
        {
            metods[i].SetActive(false);
        }
    }
}
