using UnityEngine;

public class FunkKreator : MonoBehaviour
{
    public GameObject funkTochkPrefab1;
    public GameObject funkTochkPrefab2;
    public GameObject funkTochkPrefab3;
    public GameObject funkTochkPrefab4;
    public GameObject origTochkPrefab;

    public DataMetodKvadratFunkc kvadratFunkc;

    // Added to control the range of x values
    public float xMin = -10f;
    public float xMax = 10f;
    public float xStep = 0.1f;

    private void Start()
    {
        //Check for null references
        if (kvadratFunkc == null)
        {
            Debug.LogError("kvadratFunkc is not assigned!");
            return;
        }

        if (!ValidateData(kvadratFunkc))
        {
            return;
        }

        GenerateAndPlacePoints();
    }


    void GenerateAndPlacePoints()
    {
        // Generate original data points
        for (int i = 0; i < kvadratFunkc.xs.Count; i++)
        {
            Instantiate(origTochkPrefab, new Vector3(kvadratFunkc.xs[i], kvadratFunkc.ys[i], -1), Quaternion.identity);
        }

        //Generate points for functions
        for (float x = xMin; x <= xMax; x += xStep)
        {
            Instantiate(funkTochkPrefab1, new Vector3(x, CalculateY1(x), -1), Quaternion.identity);
            Instantiate(funkTochkPrefab2, new Vector3(x, CalculateY2(x), -1), Quaternion.identity);
            Instantiate(funkTochkPrefab3, new Vector3(x, CalculateY3(x), -1), Quaternion.identity);
            Instantiate(funkTochkPrefab4, new Vector3(x, CalculateY4(x), -1), Quaternion.identity);
        }
    }

    float CalculateY1(float x) => kvadratFunkc.a1 * x - kvadratFunkc.b1;
    float CalculateY2(float x) => kvadratFunkc.b2 * Mathf.Pow(x, kvadratFunkc.a2);
    float CalculateY3(float x) => kvadratFunkc.b3 * Mathf.Pow(Mathf.Exp(1), kvadratFunkc.a3 * x); // Use Mathf.Exp(1)
    float CalculateY4(float x) => kvadratFunkc.a4*(x*x) + kvadratFunkc.b4 * x + kvadratFunkc.c1;


    bool ValidateData(DataMetodKvadratFunkc data)
    {
        if (data.xs == null || data.ys == null || data.xs.Count == 0 || data.ys.Count == 0 || data.xs.Count != data.ys.Count)
        {
            Debug.LogError("Error: Invalid data in kvadratFunkc");
            return false;
        }
        return true;
    }
}
