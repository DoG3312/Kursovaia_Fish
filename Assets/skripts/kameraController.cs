using UnityEngine;

public class kameraController : MonoBehaviour
{
    public Transform stoSmotret;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (stoSmotret != null)
        {
            transform.position = new Vector3(stoSmotret.position.x,stoSmotret.position.y,-10);
        }
        else
        {
            if (FindObjectOfType<buletStroitel>() != null)
            {
                stoSmotret = FindObjectOfType<buletStroitel>().transform;
            }
        }
    }
}
