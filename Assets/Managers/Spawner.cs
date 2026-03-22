using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<GameObject> meats;

    void Start()
    {
       StartCoroutine(spawnDongusu());
    }
    

    IEnumerator spawnDongusu()
    {
        if(Inputer.Instance.gameRunning){
        float ChanceRoll = UnityEngine.Random.Range(0, 10f-SkorManager.Instance.skor/10f);
        if(ChanceRoll<= 2)
        {
            Spawnla();
            yield return new WaitForSeconds(1f);
            StartCoroutine(spawnDongusu());
        }
        else
        {
            yield return new WaitForSeconds(0.3f - SkorManager.Instance.skor/75f);
            StartCoroutine(spawnDongusu());
        }
       
     }
    }

    public GameObject randomMeatSec() => meats[UnityEngine.Random.Range(0,meats.Count)];
    void Spawnla()
    {
        Instantiate(
        randomMeatSec(),
        new Vector3 (UnityEngine.Random.Range(-2.4f ,1.8f),6,-1),
        Quaternion.identity
        );
    }
    
}
