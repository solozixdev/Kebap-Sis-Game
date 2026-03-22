using System;
using TMPro;
using UnityEngine;

public class SkorText : MonoBehaviour
{
    public TextMeshProUGUI text;

    void Awake()
    {
        SkorManager.skorDegisti += skorDegistiHa;
        text = GetComponent<TextMeshProUGUI>();
        text.text = "0";
    }

    void skorDegistiHa()
    {
        text.text = SkorManager.Instance.skor.ToString();
    }
}
