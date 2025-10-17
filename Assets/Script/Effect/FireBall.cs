using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FireBall : MonoBehaviour
{

    public float speed;
    public float LifeTime;
    public float Damage;
    public float DivisionNum;
    public BoxCollider2D BoundBox;
    public Transform TargetTran;
    public GameObject FieAoePrefab;

    public bool CanBoom;
    public bool CanDivision;

    public bool hasTriggered;
    private void Awake()
    {
        CanBoom = false;
        CanDivision = false;
        FieAoePrefab = Resources.Load("Prefabs/Effect/FireAoe") as GameObject;
    }
    void Start()
    {
        BoundBox = transform.Find("Bound").GetComponent<BoxCollider2D>();
        hasTriggered = false;
    }
    public void StartLifeTime()
    {
                StartCoroutine(ReturnPool());

    }
    // Update is called once per frame
    //手动调整移动方向，注意子弹头的初始方向要指向x轴正方向
    void Update()
    {

        float radian;
        if (HaveMonster())
        {
            Vector2 TargetDirection = TargetTran.transform.position - transform.position;
            radian =  Mathf.Atan2(TargetDirection.y, TargetDirection.x);
            transform.eulerAngles = new Vector3 (0f, 0f, Mathf.LerpAngle(transform.eulerAngles.z, radian * Mathf.Rad2Deg,0.01f));
            

        }
        else
        {
            radian = Mathf.Deg2Rad * transform.rotation.eulerAngles.z;
        }

        Vector2 bulletForward = new Vector2(Mathf.Cos(radian), Mathf.Sin(radian));

        transform.GetComponent<Rigidbody2D>().velocity = bulletForward * speed;

        
    }
    public void BulletReset()
    {
        this.gameObject.SetActive(false);
        StopCoroutine("ReturnPool");
        hasTriggered = false;
        transform.rotation = Quaternion.Euler(Vector3.zero);
     
    }

    IEnumerator ReturnPool()
    {

        yield return new WaitForSecondsRealtime(LifeTime);
        BulletManage.Instance.ReturnBullet(this.gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Monster"))
        {
            if(hasTriggered)
            {
                return;
            }
            collision.GetComponent<Monster>().ChangeHealth(Damage);
            if(CanBoom)
            {
                Instantiate(FieAoePrefab, transform.position, Quaternion.identity);
            }
            if(CanDivision&&Random.Range(0,10)>4)
            {
                for (int i = 360 / (int)DivisionNum; i <= 360; i += 360 / (int)DivisionNum)
                {
                    GameObject ball = BulletManage.Instance.GetBullet();
                    ball.transform.position = transform.position;
                    ball.transform.eulerAngles = new Vector3(0, 0, i);
                }
            }
            hasTriggered = true;
            BulletManage.Instance.ReturnBullet(this.gameObject);


        }
    }

    public bool HaveMonster()
    {
        if(TargetTran==null)
        {
            return false;
        }
        return true;

    }
}
