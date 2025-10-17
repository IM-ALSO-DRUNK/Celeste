using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBullet : MonoBehaviour
{
    public float Damage;
    public  GameObject Explode;
    public float Speed;
    void Start()
    {

    }
    public void move()
    {
        transform.position += Vector3.down * Speed*Time.deltaTime;
    }
    
    // Update is called once per frame
    void Update()
    {
        move();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            SoundManage.Instance.PlaySounds(Globa.BossBullet);
            Explode.SetActive(true);
            Explode.transform.SetParent(null);
            Destroy(gameObject);
        }
        if(collision.CompareTag("Player"))
        {
            SoundManage.Instance.PlaySounds(Globa.BossBullet);

            collision.GetComponent<PlayerControl>().ChangeHealth(Damage);
            Destroy(gameObject);
        }
    }
}
