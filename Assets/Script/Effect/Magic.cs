using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Magic : MonoBehaviour
{
    public float BulletNum;
    private void Awake()
    {
        
    }
    public void CreateBullet()
    {
        for (int i = 360/(int)BulletNum; i <=360; i += 360 / (int)BulletNum)
        {
            GameObject ball = BulletManage.Instance.GetBullet();
            ball.transform.position=transform.position;
            ball.transform.eulerAngles = new Vector3(0, 0, i);
        }
        SoundManage.Instance.PlaySounds(Globa.Fire);

        GameObject.Destroy(this.gameObject);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
