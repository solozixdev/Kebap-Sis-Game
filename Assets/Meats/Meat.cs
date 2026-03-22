using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

public class Meat : MonoBehaviour
{
    private Collider2D AptalCollider;
    private Collider2D destroyer;
    
    private bool yakalandim= false;
    private Collider2D myCO;
    private float speed = 0;
    private float zRotaSpeed;

    void Awake()
    {
        myCO = GetComponent<Collider2D>();

        GameObject aptalCollider = GameObject.FindGameObjectWithTag("AptalCollider");
        AptalCollider = aptalCollider.GetComponent<Collider2D>();

        destroyer = GameObject.FindGameObjectWithTag("Destroyer").GetComponent<Collider2D>();

        Inputer.Tap += Taplendi;
        Destroyer.GameDone += GameDone;

        zRotaSpeed = UnityEngine.Random.Range(-100,100);
    }

    public void FixedUpdate()
    {
        if(yakalandim)  transform.position += new Vector3(speed * Time.deltaTime,0,0);
        else {transform.position += new Vector3(0,(-10 - SkorManager.Instance.skor/10f)  * Time.deltaTime,0);}
    }

    void Update()
    {
        if (destroyer.IsTouching(myCO))
        {
            Destroyer.Instance.Oldum();
            Destroy(gameObject);
            Inputer.Tap-= Taplendi;
            Destroyer.GameDone-= GameDone;
        }

        transform.Rotate(0,0,zRotaSpeed * Time.deltaTime);
    }

    void Taplendi()
    {
        if (AptalCollider.IsTouching(myCO))
        {
            Yakalandim();
        }
    }

    void Yakalandim()
    {
        transform.position = new Vector2(transform.position.x,0);
        yakalandim = true;
        SkorManager.Instance.SkorGeldi();
        StartCoroutine(SisHareketi());
    }

    IEnumerator SisHareketi()
    {
        float geriDonus = 0.2f;
        speed = 10/geriDonus;
        yield return new WaitForSeconds(geriDonus +5f);
        Destroy(gameObject);
        Inputer.Tap-= Taplendi;
        Destroyer.GameDone-= GameDone;
    }

    void GameDone()
    {
        Destroy(gameObject);
        Inputer.Tap-= Taplendi;
        Destroyer.GameDone-= GameDone;
    }
}
