using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireAoe : MonoBehaviour
{
    public float Damage;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Monster")&&collision)
        {
            SoundManage.Instance.PlaySounds(Globa.Fire,0.5f);

            StartCoroutine(AoeDamage(collision));
        }

    }
    IEnumerator AoeDamage(Collider2D collision)
    {

        for(int i = 0; i <10000; i++)
        {
            if (collision == null)
                break;
            collision.GetComponent<Monster>().ChangeHealth(Damage);
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    public void  DestroyFireAoe()
    {
        Destroy(gameObject);
    }
   
}
