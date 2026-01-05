using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateMuraweys : MonoBehaviour
{
    public hraniliche hraniliche;
    public GameObject murawey;
    public float delay = 1f; // Задержка в секундах

    private void Start()
    {
        Invoke("CreateMuraweysDelayed", delay);
    }

    void CreateMuraweysDelayed()
    {
        for (int i = 0; i < hraniliche.colichestvoMurawew; i++)
        {
            Instantiate(murawey, transform.position,Quaternion.identity);
        }
    }
}
