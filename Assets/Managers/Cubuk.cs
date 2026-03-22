using System.Collections;
using UnityEngine;

public class Cubuk : MonoBehaviour
{
    Vector3 readyPos = new Vector3(6,0,0);
    Vector3 closedPos = new Vector3(1,0,0);
    float speed;

    private AudioSource audioSource;
    public AudioClip myclip;

    void Awake()
    {
        
        transform.position = readyPos;
        audioSource = GetComponent<AudioSource>();
    }
    void OnEnable()
{
    Inputer.Tap += Tap;
}

void OnDisable()
{
    Inputer.Tap -= Tap;
}

    void FixedUpdate()
    {
        transform.position += new Vector3(speed*Time.deltaTime,0,0);
    }

    void Tap()
    {
        StartCoroutine(geriDon());
        audioSource.PlayOneShot(myclip);
    }

    IEnumerator geriDon()
    {
        speed = 5/0.3f;
        transform.position = closedPos;
        yield return new WaitForSeconds(0.3f);
        transform.position = readyPos;
        speed = 0;
    }
}
