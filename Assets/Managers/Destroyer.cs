using System;
using JetBrains.Annotations;
using UnityEngine;

public class Destroyer : MonoBehaviour
{
    public static Destroyer Instance;
    public int OldumCombo;
    
    public static Action GameDone;

    void Awake()
    {
        Instance = this;
        SkorManager.skorDegisti+= Skor;
    }

    public void Oldum()
    {
        OldumCombo++;
        if(OldumCombo >= 1)
        {
            Inputer.Instance.gameRunning = false;
            GameDone?.Invoke();
            Debug.Log("Oyun Bitti");
        }
    }

    void Skor()
    {
        OldumCombo = 0;
    }
}
