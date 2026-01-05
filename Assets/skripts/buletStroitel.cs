using UnityEngine;

public class buletStroitel : MonoBehaviour
{
    public float speed;
    public Uiskript uiskript;
    public GameObject bloc;
    public GameObject panel;

    void Start()
    {
        uiskript = FindObjectOfType<Uiskript>();
    }

    

    void Update()
    {
        Instantiate(bloc,transform.position,Quaternion.identity);
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        if (transform.position.y <= 0)
        {
            uiskript.IsFinis = true;
            Destroy(gameObject);
        }
    }

    
}
