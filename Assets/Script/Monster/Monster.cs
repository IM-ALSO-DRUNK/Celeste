using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

 public  class  Monster : MonoBehaviour
{

    public float Health;
    public float MaxHealth;
    [SerializeField]
    public int MoveSpeed;
    public float Damage;
    

    public virtual void ChangeHealth(float Damage)
    {
        Health=Mathf.Clamp(Health-Damage, 0, MaxHealth);
        if(Health <= 0 )
        {
            
            MonsterManage.Instance.RemoveMonster(this.gameObject);
        }
    }

    public void DestroyThis()
    {
        Destroy(gameObject);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
                collision.GetComponent<PlayerControl>().ChangeHealth(Damage);
             

        }
    }
   

}
