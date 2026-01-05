using UnityEngine;


public class gun : MonoBehaviour
{
    public GameObject bullet;
    private Transform cuda;

    void Start()
    {
        cuda = FindObjectOfType<pustishka>().transform;
        Vector3 direction = cuda.transform.position - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);


        Instantiate(bullet, transform.position, transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
