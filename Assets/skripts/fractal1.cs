using UnityEngine;

public class fractal1 : MonoBehaviour
{
    public GameObject fractal;
    public Transform fractakSpavn;
    public bool isCriete = false;
    public float tymeToCreate = 0.5f;
    private float tymer;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isCriete == false && tymer < tymeToCreate)
        {
            tymer += Time.deltaTime;
            if (tymer > tymeToCreate) 
            { 
                Instantiate(fractal );
            }

        }
    }
}
