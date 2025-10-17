using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBound : MonoBehaviour
{
    public GameObject Bullet;
    void Start()
    {
        Bullet = transform.parent.gameObject;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Monster"))
        {
            Bullet.GetComponent<FireBall>().TargetTran=collision.transform;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Monster"))
        {
            Bullet.GetComponent<FireBall>().TargetTran = collision.transform;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Monster"))
        {
            Bullet.GetComponent<FireBall>().TargetTran = null;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
