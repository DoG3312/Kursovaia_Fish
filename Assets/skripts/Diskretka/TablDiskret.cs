using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TablDiskret : MonoBehaviour
{
    public GameObject TextPeremennie;
    public DiskretkOsnov diskretkOsnov;
    private int stolbchi=0;

    public List<Skobki> prosFormuli = new List<Skobki>();

    public GameObject x;
    public GameObject y;
    public GameObject z;
    public GameObject w;
    
    public GameObject xChisl;
    public GameObject yChisl;
    public GameObject zChisl;
    public GameObject wChisl;

    public int[,] tablChisl;

    public GameObject Chisl;

    public GameObject DiskretPanel;
    public GameObject TablPanel;

    private int xStolbc = 0;
    private int yStolbc = 0;
    private int zStolbc = 0;
    private int wStolbc = 0;

    public int result = 0;
    
    private void Start()
    {
        diskretkOsnov = FindObjectOfType<DiskretkOsnov>();
    }
    public void PostroeniePeremennix()
    {
        if (stolbchi == 0) return;

        int numVariables = System.Math.Max(0, System.Math.Min(4, stolbchi)); //������������ numVariables �� 0 �� 4
        int numRows = 1 << numVariables; // ��������� ���������� ����� (2 � ������� numVariables)
        int numCols = numVariables;

        tablChisl = new int[numRows, numCols];

        for (int i = 0; i < numRows; i++)
        {
            int temp = i;
            for (int j = numCols - 1; j >= 0; j--)
            {
                tablChisl[i, j] = temp % 2;
                temp /= 2;
            }
        }

        // ������ ���������� GameObjects ������ ���� ��� �� ����������
        GameObject[] variableObjects = { xChisl, yChisl, zChisl, wChisl };
        for (int j = 0; j < numCols; j++)
        {
            for (int i = 0; i < numRows; i++)
            {
                GameObject chislo = Instantiate(Chisl, variableObjects[j].transform);
                chislo.transform.SetParent(variableObjects[j].transform, false);
                TMP_Text textMeshPro = chislo.GetComponent<TMP_Text>();
                textMeshPro.text = tablChisl[i, j].ToString();
            }
        }

        List<string> varNames = new List<string>();
        if (diskretkOsnov.x) varNames.Add("x");
        if (diskretkOsnov.y) varNames.Add("y");
        if (diskretkOsnov.z) varNames.Add("z");
        if (diskretkOsnov.w) varNames.Add("w");


        PrisvoenieZnach(diskretkOsnov.formuli, tablChisl, varNames);

        //Raschet(); //proverka
    }

    private void AddBukv()
    {
        // ������� ��������������� ��������� ����������
        stolbchi = 0;

        //����� ����������� ������ ���������� ���������� ���������� � ������� ���������� ��������� ����������������� ����������
        List<GameObject> variables = new List<GameObject>();
        if (diskretkOsnov.x) { variables.Add(x); stolbchi++; }
        if (diskretkOsnov.y) { variables.Add(y); stolbchi++; }
        if (diskretkOsnov.z) { variables.Add(z); stolbchi++; }
        if (diskretkOsnov.w) { variables.Add(w); stolbchi++; }


        //����������� �������� ����������� ���������� � ���������������� ����������
        for (int i = 0; i < variables.Count; i++)
        {
            GameObject varText = Instantiate(variables[i], TextPeremennie.transform);
            varText.transform.SetParent(TextPeremennie.transform, false);

            //��������� ������ ������� - �������� ��������� ������, ���� ����������
            switch (i)
            {
                case 0: xStolbc = i; break;
                case 1: yStolbc = i; break;
                case 2: zStolbc = i; break;
                case 3: wStolbc = i; break;
            }
        }

        PostroeniePeremennix();
    }

    void PrisvoenieZnach(List<Skobki> skobkiList, int[,] variables, List<string> variableNames)
    {
        // ������������ ������������� ����������.
        Dictionary<string, int> variableMap = new Dictionary<string, int>();
        for (int i = 0; i < variableNames.Count; i++)
        {
            variableMap.Add(variableNames[i], i);
        }

        foreach (Skobki skobka in skobkiList)
        {
            if (variableMap.ContainsKey(skobka.Text))
            {
                int rowToUse = skobka.Rich;
                if (rowToUse >= 0 && rowToUse < variables.GetLength(0))
                {
                    skobka.Znach = variables[rowToUse, variableMap[skobka.Text]];
                    prosFormuli.Add(skobka);
                }
                else
                {
                    Debug.LogError($"�������� ������ ������ {rowToUse} ��� ���������� {skobka.Text}.");
                }
            }
            else
            {
                Debug.LogWarning($"����� ������� '{skobka.Text}' �� �������� ������������ ����������.");
            }
        }
    }

    public void Raschet()
    {
        int polki=0;
        if (stolbchi == 1) polki = 1;
        else if (stolbchi == 2) polki = 3;
        else if (stolbchi == 3) polki = 7;
        else if (stolbchi == 4) polki = 15;

        for (int i = 0; i <= polki; i++)
        {
            for (int j = 0; j <= stolbchi; j++)
            {
                for (int t = 0; t <= diskretkOsnov.formuli.Count; t++)
                {
                    if (diskretkOsnov.formuli[t].Text == "x") diskretkOsnov.formuli[t].Znach = tablChisl[j, 0];
                    if (diskretkOsnov.formuli[t].Text == "y") diskretkOsnov.formuli[t].Znach = tablChisl[j, 1];
                    if (diskretkOsnov.formuli[t].Text == "z") diskretkOsnov.formuli[t].Znach = tablChisl[j, 2];
                    if (diskretkOsnov.formuli[t].Text == "w") diskretkOsnov.formuli[t].Znach = tablChisl[j, 3];
                }
            }
        }
        Uprochenie(); // proverka
    }

    public void Uprochenie()
    {
        int formulinSkobki = diskretkOsnov.formulInSkobk;
        int rich = diskretkOsnov.riches2;
        string uprocSkobkiText = "";
        Skobki skobki;
        List<bool> znachenia = new List<bool>();
        
        
        for (int i = 0; i < diskretkOsnov.formuli.Count; i++)
        {
            for (int j = 0; j < diskretkOsnov.kolichestvoFunkc; j++)
            {
                if (diskretkOsnov.formuli[i].Rich == rich && diskretkOsnov.formuli[i].formulInSkobk == formulinSkobki)
                {
                    uprocSkobkiText += diskretkOsnov.formuli[i].Text;
                    znachenia.Add(Convert.ToBoolean(diskretkOsnov.formuli[i]));
                }
                
                if (formulinSkobki == 0)
                {

                }
            }
            skobki = new Skobki(uprocSkobkiText, rich, 0, formulinSkobki, false);
            prosFormuli.Add(skobki);
            uprocSkobkiText = "";
            rich--;
            formulinSkobki--;
            znachenia = new List<bool>();
        }
    }

    public void Calculate(string deistvie , params bool[] bools)
    {
        switch(deistvie)
        {
            case ("&"):
                diskretkOsnov.and(bools);
                break;
            case ("^"):
                 diskretkOsnov.OR(bools);
                break;
            

        }
    }

    public void StartDiskretTabl()
    {
        DiskretPanel.SetActive(false);
        TablPanel.SetActive(true);
        diskretkOsnov.Ritching(diskretkOsnov.peremenText);
        AddBukv();
    }
}
