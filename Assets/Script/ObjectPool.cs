using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool :MonoBehaviour
{
    [SerializeField]
    public Queue<GameObject> Pool=new Queue<GameObject>();
    public int MaxCount;
    public string PrefabsPath;
    public  GameObject Prefabs;

   


    public void ReturnObject(GameObject obj)
    {
        if(Pool.Count >= MaxCount)
        {
            GameObject.Destroy(obj);
        }
        else
        {
            Pool.Enqueue(obj);

        }

    }

    public virtual GameObject GetObject()
    {
        
        if(Pool.Count >0)
        {

            return Pool.Dequeue();
        }
        else
        {
            if(Prefabs==null)
            {
                Prefabs=Resources.Load(PrefabsPath) as GameObject;
            }

            return GameObject.Instantiate(Prefabs);
        }
    }
   
}
