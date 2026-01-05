using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Globalization;
using System;
using System.Linq;
using UnityEngine.SceneManagement;

public class MetodNaimKvadratov : MonoBehaviour
{
    public DataMetodKvadratFunkc kvadratFunkc;

    public TMP_InputField xInput; // ����������� xInput ������ x
    public TMP_InputField yInput; // ����������� yInput ������ y

    public List<float> xs = new List<float>();
    public List<float> ys = new List<float>();

    public TextMeshProUGUI funkchia1;
    public TextMeshProUGUI funkchia2;
    public TextMeshProUGUI funkchia3;
    public TextMeshProUGUI funkchia4;
    [Header("Text")]
    public TextMeshProUGUI TextN;
    public TextMeshProUGUI TextSumX;
    public TextMeshProUGUI TextSumY;
    public TextMeshProUGUI TextSumXKvadrat;
    public TextMeshProUGUI TextSumXKub;
    public TextMeshProUGUI TextSumX4Step;
    public TextMeshProUGUI F1A;
    public TextMeshProUGUI F1B;

    public float SumxvCvadrat = 0f;
    public float SumXKub = 0f;
    public float SumXChetvertStepen = 0f;
    public float XkvadratY;
    public float SumX = 0f;
    public float SumXY = 0f;
    public float SumY = 0f;

    public float D = 0f;
    public float D1 = 0f;
    public float D2 = 0f;

    public float a = 0f;
    public float b = 0f;

    public float e = 2.71828f;

    public bool funk =false;

    private void Start()
    {

    }

    public void Raschet()
    {
        xs = ConvertStringToList(xInput.text);
        ys = ConvertStringToList(yInput.text);
        PoluchZnach();
        PoluchZnach3();
    }

    public List<float> ConvertStringToList(string input)
    {
        List<float> result = new List<float>();
        if (string.IsNullOrEmpty(input))
        {
            return result;
        }

        string[] numbers = input.Split(new char[] { ' ', ',' }, System.StringSplitOptions.RemoveEmptyEntries);

        foreach (string numStr in numbers)
        {
            if (float.TryParse(numStr.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out float num))
            {
                result.Add(num);
            }
            else
            {
                Debug.LogError($"�� ������� ������������� '{numStr}' � �����. ��������� ������.");
            }
        }
        return result;
    }

    public void PoluchZnach()
    {
        kvadratFunkc.xs = new List<float>(xs);
        kvadratFunkc.ys = new List<float>(ys); 
        for (int i = 0; i < xs.Count; i++)
        {
            SumxvCvadrat +=(float)Math.Pow(xs[i], 2);
            SumXKub += (float)Math.Pow(xs[i], 3);
            SumXChetvertStepen += (float)Math.Pow(xs[i], 3);
            XkvadratY += (float)Math.Pow(xs[i], 2) * ys[i];
        }
        for (int i = 0;i < xs.Count; i++)
        {
            SumX += xs[i];
        }
        for (int i = 0; i < xs.Count ; i++)
        {
            SumXY += xs[i] * ys[i];
        }
        for (int i = 0; i < ys.Count ; i++)
        {
            SumY += ys[i];
        }

        D = (SumxvCvadrat * (float)xs.Count) - (SumX*SumX);
        D1 = (SumXY * (float)xs.Count) - (SumX * SumY);
        D2 = (SumxvCvadrat * SumY) - (SumXY*SumX);

        a = D1 / D;
        b = D2 / D;

        a = Mathf.Round(a * 100f) / 100f;
        b = Mathf.Round(b * 100f) / 100f;

        if ( b > 0 ) funkchia1.text = ($"y={a}x+{b}");
        else funkchia1.text = ($"y={a}x{b}");

        kvadratFunkc.a1 = a;
        kvadratFunkc.b1 = b;

        TextSumX.text = "����=" + SumX.ToString();
        TextN.text = "n=" + xs.Count.ToString();
        TextSumY.text = "����=" + SumY.ToString();
        TextSumXKvadrat.text = "�^2���=" + SumxvCvadrat.ToString();
        TextSumXKub.text = "X^3���=" + SumXKub.ToString();
        F1A.text = "F1A=" + a.ToString();
        F1B.text = "F1A=" + b.ToString();
    }

    public void PoluchZnach3()
    {
        if (xs.Count == 0 || ys.Count == 0)
        {
            Debug.LogError("������: ������ xs ��� ys �����!");
            return;
        }

        if (xs.Count != ys.Count)
        {
            Debug.LogError("������: ������ ���������� ��������� � xs � ys!");
            return;
        }

        float sumLogX2 = 0;
        float sumLogX = 0;
        float sumLogXY = 0;
        float sumLogY = 0;
        bool hasError = false; //Flag to track errors

        for (int i = 0; i < xs.Count; i++)
        {
            if (xs[i] <= 0 || ys[i] <= 0)
            {
                Debug.LogError($"������: ������������ �������� x[{i}]={xs[i]} ��� y[{i}]={ys[i]} (������ ���� ��������������)!");
                hasError = true;
                break; // Exit loop if error found
            }
            float logX = (float)Math.Log(xs[i]);
            float logY = (float)Math.Log(ys[i]);
            sumLogX2 += logX * logX;
            sumLogX += logX;
            sumLogXY += logX * logY;
            sumLogY += logY;
        }

        if (hasError) return; //Exit function if error


        float D = sumLogX2 * xs.Count - sumLogX * sumLogX;
        if (D == 0)
        {
            Debug.LogError("������: ����������� D ����� ����! ���������� ��������� ���������.");
            return;
        }

        float a = (sumLogXY * xs.Count - sumLogX * sumLogY) / D;
        float b = (sumLogX2 * sumLogY - sumLogXY * sumLogX) / D;

        float Beta = (float)Math.Pow(Mathf.Exp(1), b); // Use Mathf.Exp(1) for e

        funkchia2.text = $"y = {Beta:F2} * x^{a:F2}"; // Rounding at the end only

        kvadratFunkc.a2 = a;
        kvadratFunkc.b2 = Beta;

        float iD = (SumxvCvadrat * (float)xs.Count) - (SumX * SumX);
        float XumnojLogY = 0f;

        for (int i = 0; i < xs.Count; i++)
        {
            XumnojLogY += xs[i] * (float)Math.Log(ys[i]);
            Debug.Log(Math.Log(ys[i]));
        }
        Debug.Log("x*logy"+XumnojLogY);
        Debug.Log("logy"+sumLogY);
        Debug.Log("id"+iD);
        

        float a2 = ((XumnojLogY * xs.Count) - (SumX * sumLogY)) / iD;
        float b2 = ((SumxvCvadrat * sumLogY) - (XumnojLogY * SumX)) / iD;

        Debug.Log("id1" + (a2));
        Debug.Log("id2" + (b2));

        float Beta2 = (float)Math.Pow(Mathf.Exp(1), b2);
        funkchia3.text = $"y = {Beta2:F2} * e^{a2:F2}x";

        kvadratFunkc.a3 = a2;
        kvadratFunkc.b3 = Beta2;

        //��������� �������
        CalculateQuadraticFit();
    }

    public void CalculateQuadraticFit()
    {

        // Calculate sums efficiently
        float sumX = xs.Sum();
        float sumX2 = xs.Sum(x => x * x);
        float sumX3 = xs.Sum(x => x * x * x);
        float sumX4 = xs.Sum(x => x * x * x * x);
        SumXChetvertStepen = sumX4;
        float sumY = ys.Sum();
        float sumXY = xs.Zip(ys, (x, y) => x * y).Sum();
        float sumX2Y = xs.Zip(ys, (x, y) => x * x * y).Sum();

        // Set up the coefficient matrix and constant vector
        float[,] A = {
            {xs.Count, sumX, sumX2},
            {sumX, sumX2, sumX3},
            {sumX2, sumX3, sumX4}
        };

        float[] B = { sumY, sumXY, sumX2Y };

        // Solve using Cramer's rule
        float[] coefficients = SolveLinearSystem(A, B);

        if (coefficients == null)
        {
            Debug.LogError("������: ����������� ������� ����� ����! ���������� ��������� ���������.");
            return;
        }

        funkchia4.text = $"y = {coefficients[2]:F2}x^2 + {coefficients[1]:F2}x + {coefficients[0]:F2}";

        kvadratFunkc.a4 = coefficients[2];
        kvadratFunkc.b4 = coefficients[1];
        kvadratFunkc.c1 = coefficients[0];

        funk = true;
    }


    // Helper function to solve a system of linear equations using Cramer's rule
    float[] SolveLinearSystem(float[,] A, float[] B)
    {
        float detA = CalculateDeterminant(A);
        if (Mathf.Approximately(detA, 0)) return null; // Singular matrix

        float detA1 = CalculateDeterminant(ReplaceColumn(A, B, 0));
        float detA2 = CalculateDeterminant(ReplaceColumn(A, B, 1));
        float detA3 = CalculateDeterminant(ReplaceColumn(A, B, 2));

        Debug.Log($"D={detA},D1={detA1},D2={detA2},D3={detA3}");
        

        return new float[] { detA1 / detA, detA2 / detA, detA3 / detA };
    }

    // Helper function to calculate the determinant of a 3x3 matrix
    float CalculateDeterminant(float[,] matrix)
    {
        return matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1]) -
               matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0]) +
               matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);
    }

    // Helper function to replace a column of a matrix
    float[,] ReplaceColumn(float[,] matrix, float[] vector, int colIndex)
    {
        float[,] newMatrix = (float[,])matrix.Clone();
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            newMatrix[i, colIndex] = vector[i];
        }
        return newMatrix;
    }

    float VychislitSummu<T>(List<T> list, Func<T, float> func)
    {
        float sum = 0;
        foreach (T item in list)
        {
            sum += func(item);
        }
        return sum;
    }

    // ��������������� ������� ��� ����, ���������� ��� ������
    float VychislitSummu<T1, T2>(List<T1> list1, List<T2> list2, Func<T1, T2, float> func)
    {
        float sum = 0;
        for (int i = 0; i < list1.Count; i++)
        {
            sum += func(list1[i], list2[i]);
        }
        return sum;
    }

    public void PerexodKGrafikam()
    {
        if (funk)
        {
            SceneManager.LoadScene("Funkchii");
        }
    }

}
