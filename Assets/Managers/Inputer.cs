using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inputer : MonoBehaviour
{
    public static Inputer Instance;
    public float baseCooldown;

    public bool gameRunning = true;
    private float cooldown = 0;

    public static Action Tap;

    void Awake()
    {
      Instance = this;  
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        cooldown = Math.Clamp(cooldown,0,baseCooldown);
        if(inputAl() && cooldown <= 0 && gameRunning)
        {
            cooldown = 0.3f;
            Tap.Invoke();
            Debug.Log("Tap!");
        }
    }


    public bool inputAl()
    {
        // Mouse kontrolü
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }
        
        // Touch kontrolü
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return true;
        }
        
        return false;
    }
}
