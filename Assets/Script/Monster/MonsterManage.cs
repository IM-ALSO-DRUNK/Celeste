
using System;

using System.Collections.Generic;
using System.Reflection;

using UnityEngine;

public class MonsterManage : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject MonsterPrefab;
    public Monster MonsterPrefabScript;
    public List<GameObject> Monsters;
    public static MonsterManage Instance;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 重复实例直接销毁
        }
        else
        {
            Instance = this;
        }
        MonsterPrefab = Resources.Load("Prefabs/Monster/FlyMonster") as GameObject;
        Monsters = new List<GameObject>();
        MonsterPrefabScript=MonsterPrefab.GetComponent<Monster>();

    }
    private void Start()
    {
        
           
    }
    
    public void AddMonster(GameObject obj)
    {
        if(obj!=null && !Monsters.Contains(obj))
        {
            Monsters.Add(obj);
            
        }
           
    }
    public void RemoveMonster(GameObject obj)
    {
        if(obj!=null&& Monsters.Contains(obj))
        {
            Monsters.Remove(obj);
        }
    }

    public GameObject CreateMonster()
    {
        if(MonsterPrefab != null)
        {
            GameObject obj= GameObject.Instantiate(MonsterPrefab);
            AddMonster(obj);
            return obj;
        }
        Debug.Log("没有获取怪物的预制体");
        return null;
    }
    public void ChangeMonsterPrefab(string Property,float num)
    {
        try
        {

            FieldInfo info = MonsterPrefabScript.GetType().GetField(Property);
            if (info == null)
            {
                Debug.Log($"没有找到{Property}属性");
                return;
            }
           
            if(info.FieldType==typeof(int))
            {
                num += (int)(info.GetValue(MonsterPrefabScript));
                int convertedNum = (int)num;
                info.SetValue(MonsterPrefabScript, convertedNum);

            }
            else
            {
                num += (float)(info.GetValue(MonsterPrefabScript));
                info.SetValue(MonsterPrefabScript, num);

            }

        }
        catch(Exception e)
        {
            Debug.LogError(e);
        }
        
    }

    public void RefreshProPerty()
    {
       

    }
}
