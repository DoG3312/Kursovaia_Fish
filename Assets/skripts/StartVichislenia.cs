using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartVichislenia : MonoBehaviour
{
    public hraniliche hraniliche;

    [Header("������")]
    public GameObject otkuda;
    public GameObject kuda;

    private Vector3 otcudaTransform;
    private Vector3 cudaTransform;

    void Start()
    {
        otcudaTransform = new Vector3(hraniliche.x1,hraniliche.y1);
        cudaTransform = new Vector3(hraniliche.x2,hraniliche.y2);
        Instantiate(kuda,cudaTransform,Quaternion.identity);
        Instantiate(otkuda,otcudaTransform,Quaternion.identity);
    }

    
    void Update()
    {
        
    }
}
