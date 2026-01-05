using UnityEngine;
using UnityEngine.Windows;
using TMPro;
using System.Collections.Generic;
using System;

[Serializable]
public class Skobki
{
    public string Text;
    public int Rich;
    public int Znach;
    public int formulInSkobk;
    public bool znchenia;

    public Skobki(string text, int rich, int znach, int formulInSkobk, bool znchenia)
    {
        Text = text;
        Rich = rich;
        Znach = znach;
        this.formulInSkobk = formulInSkobk;
        this.znchenia = znchenia;
    }
}

public class DiskretkOsnov : MonoBehaviour
{
    public bool x = false;
    public bool y = false;
    public bool z = false;
    public bool w = false;

    public List<Skobki> formuli = new List<Skobki>();

    public string peremenText;

    public bool PeremOrFunkc = true;

    public int riches = 0;
    public int riches2 = 0;
    public int kolichestvoFunkc = 0;
    public int formulInSkobk = 0;

    public TextMeshProUGUI UiText;

    private Skobki promechSkobki;

    private TablDiskret tablDiskret;

    private void Start()
    {
        tablDiskret = FindObjectOfType<TablDiskret>();
    }

    public void Ritching(string peremenTex)
    {
        for (int i = 0; i < peremenText.Length; i++)
        {
            
            if (peremenTex.ToLowerInvariant()[i] == '&'|| peremenTex.ToLowerInvariant()[i] == '^')
            {
                kolichestvoFunkc++;
            }
            if (peremenTex.ToLowerInvariant()[i] == '(')
            {
                riches++;
                riches2++;
                formulInSkobk++;
            }
            if (peremenTex.ToLowerInvariant()[i]  == ')')
            {
                riches--;
            }
            switch (peremenTex.ToLowerInvariant()[i])
            {
                case 'x':
                    Skobki promechSkobki1 = new Skobki("x",riches,0,formulInSkobk,false);
                    formuli.Add(promechSkobki1);
                    break;
                case 'y':
                    Skobki promechSkobki2 = new Skobki("y", riches, 0, formulInSkobk, false);
                    formuli.Add(promechSkobki2);
                    break;
                case 'z':
                    Skobki promechSkobki3 = new Skobki("z", riches, 0, formulInSkobk, false);
                    formuli.Add(promechSkobki3);
                    break;
                case 'w':
                    Skobki promechSkobki4 = new Skobki("w", riches,0,formulInSkobk, false);
                    formuli.Add(promechSkobki4);
                    break;
                case '&':
                    Skobki promechSkobki5 = new Skobki("&", riches, 0, formulInSkobk, false);
                    formuli.Add(promechSkobki5);
                    break;
                case '^':
                    Skobki promechSkobki6 = new Skobki("^", riches, 0,formulInSkobk, false);
                    formuli.Add(promechSkobki6);
                    break;
            }
        }
    }

    public bool OR(params bool[] bools)
    {
        foreach (bool imput in bools)
        {
            if (imput)
            {
                return true;
            }
        }
        return false;
    }

    public bool and(params bool[] bools)
    {
        foreach (bool input in bools)
        {
            if (!input) return false; 
        }
        return true; 
    }

    private void TextUbdate()
    {
        UiText.text = peremenText;
    }

    public void ClearButton()
    {
        peremenText = "";
        TextUbdate();
    }

    public void ButtonAnd()
    {
        if(!PeremOrFunkc)
        {
            peremenText += "&";
            PeremOrFunkc = !PeremOrFunkc;
            TextUbdate();
        }
    }
    public void ButtonOr()
    {
        if(!PeremOrFunkc)
        {
            peremenText += "^";
            PeremOrFunkc = !PeremOrFunkc;
            TextUbdate();
        }
    }
    public void ButtonX()
    {
        if (PeremOrFunkc)
        {
            peremenText += "X";
            x = true;
            PeremOrFunkc = !PeremOrFunkc;
            TextUbdate();
        }
    }
    public void ButtonY()
    {
        if (PeremOrFunkc)
        {
            peremenText += "Y";
            y = true;
            PeremOrFunkc = !PeremOrFunkc;
            TextUbdate();
        }
    }
    public void ButtonZ()
    {
        if (PeremOrFunkc)
        {
            peremenText += "Z";
            z = true;
            PeremOrFunkc = !PeremOrFunkc;
            TextUbdate();
        }
    }
    public void ButtonW()
    {
        if (PeremOrFunkc)
        {
            peremenText += "W";
            w = true;
            PeremOrFunkc = !PeremOrFunkc;
            TextUbdate();
        }
    }
    public void ButtonOtkritSkobk()
    {
        peremenText += "(";
        TextUbdate();
    }
    public void ButtonZakritSkobk()
    {
        peremenText+= ")";
        TextUbdate();
    }
}
