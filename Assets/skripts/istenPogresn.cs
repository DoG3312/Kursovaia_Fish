using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;

public class istenPogresn : MonoBehaviour
{
    public int n;
    public float coffStudenta;
    private float sredN;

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
            GameObject setParent = Instantiate(inputFild,transform);
            setParent.transform.SetParent(transform);
            chisl.Add(setParent.GetComponent<TMP_InputField>());
            UbdateText();
        }
    }

    public void Remuwen()
    {
        if (n > 0)
        {
            Destroy(chisl[n-1].gameObject); // Удаление поля ввода
            chisl.RemoveAt(n-1); // Удаление элемента из списка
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
        if(chisl[0].text  != null && chisl[1].text != null)
        {
            if (n > 1)
            {
                for (int i = 0; i < chisl.Count; i++)
                {
                    sredN += Convert.ToSingle(chisl[i].text);
                }
                sredN = sredN / chisl.Count;
                if (n == 2)
                {
                    coffStudenta = coffechientStudenta[n];
                }
                else if (n == 3)
                {
                    coffStudenta = coffechientStudenta[n];
                }
                else if (n == 4)
                {
                    coffStudenta = coffechientStudenta[n];
                }
                else if (n == 5)
                {
                    coffStudenta = coffechientStudenta[n];
                }

                string blocTexta;
                string formulaTexta = coffStudenta + "* √(1/(" + n + "*(" + n + "-1)))*";
                for (int i = 0; i < chisl.Count; i++)
                {
                    blocTexta = "(" + chisl[i].text + "-" + sredN + ")^2+";
                    formulaTexta += blocTexta;
                }
                formulaTexta = formulaTexta.Substring(0, formulaTexta.Length - 1);

                float bloks = 0f;

                for (int i = 0; i < chisl.Count; i++)
                {
                    bloks += ((Convert.ToSingle(chisl[i].text) * (Convert.ToSingle(chisl[i].text)) - (sredN * sredN)));
                }

                float nach = (1 / n * (n - 1));
                float aNach = bloks * nach;
                float aConech = coffStudenta * (float)Math.Pow(aNach, 1 / 2);

                formulaText.text = formulaTexta + ")=" + aConech;
            }

            
        }
    }
        

}
