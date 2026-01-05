using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class test1 : MonoBehaviour
{
    public int n;
    public float coffStudenta;
    public float sredN;

    public GameObject inputFild;

    public GameObject cudaFild;

    public TextMeshProUGUI nText;
    public TextMeshProUGUI formulaText;

    public List<TMP_InputField> chisl;

    public List<float> coffechientStudenta;

    public void Addn()
    {
        if (n <= 4)
        {
            n++;
            GameObject setParent = Instantiate(inputFild, transform);
            setParent.transform.SetParent(transform);
            chisl.Add(setParent.GetComponent<TMP_InputField>());
            UbdateText();
        }
    }

    public void Remuwen()
    {
        if (n > 0)
        {
            Destroy(chisl[n - 1].gameObject); // Удаление поля ввода
            chisl.RemoveAt(n - 1); // Удаление элемента из списка
            n--;
            UbdateText();
        }
    }

    public void UbdateText()
    {
        nText.text = Convert.ToString(n);
    }

    public void Rashet()
    {
        if (chisl.Count > 1)
        {
            // Вычисление среднего значения с помощью LINQ
            sredN = chisl.Select(x => float.Parse(x.text)).Average();

            // Выбор коэффициента студента
            if (n >= 2 && n <= 5)
            {
                coffStudenta = coffechientStudenta[n - 2]; // Индекс корректируется для списка
            }

            // Формирование формулы
            string formulaTexta = coffStudenta + "* √(1/(" + n + "*(" + n + "-1)))*";

            // Вычисление дисперсии с использованием LINQ
            float variance = chisl.Select(x => float.Parse(x.text)).Aggregate(0f, (acc, x) => acc + (x - sredN) * (x - sredN)) / (n - 1);

            // Вычисление aConech
            float aConech = coffStudenta * (float)Math.Sqrt(variance / n);

            // Формирование текста для формулы
            for (int i = 0; i < chisl.Count; i++)
            {
                string blocTexta = "(" + chisl[i].text + "-" + sredN + ")^2+";
                formulaTexta += blocTexta;
            }
            formulaTexta = formulaTexta.Substring(0, formulaTexta.Length - 1);

            formulaText.text = formulaTexta + ")";
        }
    }
}
