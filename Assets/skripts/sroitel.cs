using UnityEngine;

public class sroitel : MonoBehaviour
{
    public GameObject obgect1;
    public GameObject obgect2;
    public float x, y;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Instantiate(obgect2, new Vector3(0, y, -1), Quaternion.identity);
        y = y + 2f;
        Instantiate(obgect1, new Vector3(x, 0, -1), Quaternion.identity);
        x = x + 2f;
        
    }
}
