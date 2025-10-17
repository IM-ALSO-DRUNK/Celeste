using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BulletManage : ObjectPool
{
    //可以修改的数据的最终值。
    public float Curspeed;
    public float CurLifeTime;
    public float CurDamage;
    public FireBall FireBallScript;
    public bool CanBoom;
    public bool CanDivision;
    public float DivisionNum;

    public override GameObject GetObject()
    {
        GameObject  obj= base.GetObject();
        FireBallScript = obj.GetComponent<FireBall>();

        FireBallScript.speed = Curspeed;
        FireBallScript.LifeTime = CurLifeTime;
        FireBallScript.Damage = CurDamage;
        FireBallScript.CanBoom = CanBoom;
        FireBallScript.CanDivision = CanDivision;
        FireBallScript.DivisionNum = DivisionNum;
        return obj;
    }

    public static BulletManage Instance { get; private set; }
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

        PrefabsPath = "Prefabs/Bullet/FireBullet";

    }

    private void Start()
    {
        Prefabs = Resources.Load(PrefabsPath) as GameObject;
        FireBallScript= Prefabs.GetComponent<FireBall>();
        CurDamage = FireBallScript.Damage;
        CurLifeTime = FireBallScript.LifeTime;
        Curspeed = FireBallScript.speed;
        CanBoom = FireBallScript.CanBoom;
        CanDivision = FireBallScript.CanDivision;
        DivisionNum = FireBallScript.DivisionNum;
         
}
    public GameObject GetBullet()
    {
        GameObject obj = GetObject();
        obj.GetComponent<FireBall>().BulletReset();

        obj.SetActive(true);
        obj.GetComponent<FireBall>().StartLifeTime();
        return obj;

    }

    public void ReturnBullet(GameObject obj)
    {
        obj.SetActive(false);
        ReturnObject(obj);

    }
    public void RefreshProPerty()
    {
        foreach(GameObject ball in Pool)
        {
            FireBallScript = ball.GetComponent<FireBall>();

            FireBallScript.speed= Curspeed;
            FireBallScript.LifeTime = CurLifeTime;
            FireBallScript.Damage = CurDamage;
            FireBallScript.CanBoom = CanBoom;
            FireBallScript.CanDivision = CanDivision;
            FireBallScript.DivisionNum = DivisionNum;
        }
    }
   
   
    

}
