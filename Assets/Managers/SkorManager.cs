using System;
using UnityEngine;

public class SkorManager : MonoBehaviour
{
    public static SkorManager Instance;
    public int skor;
    private AudioSource audioSource;
    public AudioClip skoraud;
    public static Action skorDegisti;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        Instance = this;
    }

    public void SkorGeldi()
    {
        skor++;
        skorDegisti?.Invoke();
        Debug.Log($"Skor: {skor}");
        audioSource.PlayOneShot(skoraud);
    }
}
