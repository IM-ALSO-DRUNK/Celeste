using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChantingPos : MonoBehaviour
{
    public GameObject Magic;
    [Tooltip("吟唱所需的时间")]

    public float _ChantingTime;
    public float ChantingTime
    {
        get
        {
            return _ChantingTime;
        }
        set
        {
            if(_ChantingTime <= 0)
            {
                _ChantingTime = 1;
            }
        }
    }
    public float time;
    public Image MagicPic;
    public GameObject BornList;
    public  void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            time += Time.deltaTime;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            time = 0;
        }
        
    }
    private void Awake()
    {
        time = 0;
        BornList= GameObject.Find("BornList");
    }
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(time>=ChantingTime)
        {
            GameObject.Instantiate(Magic, transform.position, Quaternion.identity);
            time = 0;
            ChangePos();
        }
        UpdateMagicPic();
    }
    public void UpdateMagicPic()
    {
        MagicPic.fillAmount = Mathf.Clamp(time / ChantingTime, 0, 1);
    }
    public void ChangePos()
    {
        int index= Random.Range(0, BornList.transform.childCount);
        transform.position= BornList.transform.GetChild(index).transform.position;
    }
}
