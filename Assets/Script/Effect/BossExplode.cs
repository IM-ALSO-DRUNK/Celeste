using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossExplode : MonoBehaviour
{
    public float Damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerControl>().ChangeHealth(Damage);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DestroyOjb()
    {
        Destroy(gameObject);
    }
}
