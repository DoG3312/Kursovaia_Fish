using org.mariuszgromada.math.mxparser;
using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquationCalculator : MonoBehaviour
{
    public TMP_InputField equationInput;
    public TMP_InputField yInput;
    public TMP_InputField hInput;
    public TMP_InputField otkuda;
    public TMP_InputField kuda;
    public Button calculateButton;

    public GameObject kc1;
    public GameObject hc2;
    public GameObject fc3;
    public GameObject yc4;
    public GameObject k1c5;
    public GameObject th1c6;
    public GameObject yk1c7;
    public GameObject Fc8;
    public GameObject k2c9;
    public GameObject dyc10;
    public GameObject yEilc11;

    public GameObject textObgekt; // Префаб текстового объекта с TMP_Text

    void Start()
    {
        if (calculateButton != null)
        {
            calculateButton.onClick.AddListener(CalkulateAll);
        }
    }

    public void CalkulateAll()
    {
        CultureInfo culture = CultureInfo.InvariantCulture;
        double hStart, hEnd, shagH, y, yEul;

        // Безопасное преобразование данных
        if (!double.TryParse(otkuda.text, NumberStyles.Float, culture, out hStart))
        {
            Debug.LogError("Ошибка при преобразовании otkuda");
            return;
        }

        if (!double.TryParse(kuda.text, NumberStyles.Float, culture, out hEnd))
        {
            Debug.LogError("Ошибка при преобразовании kuda");
            return;
        }

        if (!double.TryParse(hInput.text, NumberStyles.Float, culture, out shagH))
        {
            Debug.LogError("Ошибка при преобразовании hInput");
            return;
        }

        if (!double.TryParse(yInput.text, NumberStyles.Float, culture, out y))
        {
            Debug.LogError("Ошибка при преобразовании yInput");
            return;
        }

        if (!double.TryParse(yInput.text, NumberStyles.Float, culture, out yEul))
        {
            Debug.LogError("Ошибка при преобразовании yInput");
            return;
        }

        int n = 0; // Сколько итераций считает


        for (; hStart <= hEnd + shagH; hStart += shagH)
        {
            double f = CalculateF(hStart, y); // Передаем hStart и y как float
            double k1 = CalkulateK(f, shagH);
            double k2 = CalkulateK(CalculateF(hStart + shagH, y + k1), shagH);
            double dy = (k1 + k2) / 2;

            VivodStroki(n, hStart, f, y, k1, hStart + shagH, y + k1, CalculateF(hStart + shagH, y + k1), k2, dy,yEul); // Передаем значения
            yEul = CalkulateY_k(yEul,shagH,f);
            y = y + dy;

            n += 1;
        }
    }

    public double CalculateF(double t, double y) // Принимаем float t и y
    {
        string equation = equationInput.text;

        // Используем MathParser.org-mXparser
        Argument tArg = new Argument("t = " + t.ToString(CultureInfo.InvariantCulture)); // CultureInfo
        Argument yArg = new Argument("y = " + y.ToString(CultureInfo.InvariantCulture));

        Expression e = new Expression(equation, tArg, yArg);
        double result = e.calculate();

        return result;
    }

    public void VivodOdnBukv(double chislo, GameObject obgekt)
    {
        GameObject kObgekt = Instantiate(textObgekt, obgekt.transform); // Instantiate textObgekt
        TMP_Text tMP_Text = kObgekt.GetComponent<TMP_Text>();
        tMP_Text.text = chislo.ToString(CultureInfo.InvariantCulture); // Format with CultureInfo
    }

    public void VivodStroki(int k, double t_k, double f, double y_k, double k1, double th, double yk1, double F, double k2, double dy, double yEuler)
    {
        VivodOdnBukv(k, kc1);
        VivodOdnBukv(t_k, hc2);
        VivodOdnBukv(f, fc3);
        VivodOdnBukv(y_k, yc4);
        VivodOdnBukv(k1, k1c5);
        VivodOdnBukv(th, th1c6);
        VivodOdnBukv(yk1, yk1c7);
        VivodOdnBukv(F, Fc8);
        VivodOdnBukv(k2, k2c9);
        VivodOdnBukv(dy, dyc10);
        VivodOdnBukv(yEuler, yEilc11);
    }

    public double CalkulateY_k(double y, double h, double f)
    {
        return y + h * f;
    }

    public double CalkulateK(double f, double h)
    {
        return h * f;
    }
}