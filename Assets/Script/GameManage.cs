using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManage : MonoBehaviour
{
    public SkillChooseUi ChooseUi;
    public static GameManage _instance;
    public Transform playerTran;
    public MonsterManage monsterControl;
    public int MonsterNum;
    public GameObject BossPrefab;
    public Transform BossFirstBorn;
    public GameObject DialogManage;

    public bool HaveBoss;

    public bool HaveMonster;
    public bool Wait;

    public int wave;
    public int BossWave;

    public static GameManage Instance
    {
        get
        {
            if(_instance == null)
                _instance = new GameManage();
            return _instance;
        }
        set { _instance = value; }

    }

   
   
   
    public void SlowTime(float time)
    {
        StartCoroutine(SlowTimeTask(time));
    }
    IEnumerator  SlowTimeTask(float time)
    {
        Time.timeScale = 0.2f;
        yield return new WaitForSecondsRealtime(time);
        Time.timeScale = 1f;
    }
    private void Awake()
    {
        Instance = this;
        HaveMonster = false;
        Wait = false;
        wave = 1;
        HaveBoss = false;
    }

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {




        if(HaveBoss)
        {
            return;
        }

        if(wave >BossWave )
        {
            DialogManage.SetActive(true);
            Time.timeScale = 0;
            HaveBoss=true;
            GameObject obj= GameObject.Instantiate(BossPrefab);
            obj.transform.position=BossFirstBorn.transform.position;

        }

        
        if (MonsterManage.Instance.Monsters.Count<=0&&!HaveMonster&&!Wait)
        {
            ChooseUi.ShowSelection();

            Wait = true;
            
        }
        if(HaveMonster)
        {
            CreateMonsters(wave*Random.Range(1, 10));
            HaveMonster = false;
            Wait = false;
            wave += 1;
            UiManage.Instance.CoinNum += 5;
            EventCenter.Instance.EventTrigger(EventName.SaveCoin);
            UiManage.Instance.LoadCoinNum();

        }




    }

    public void CreateMonsters(int num)
    {
        for (int i = 0; i < num; i++)
        {
            Vector2 pos = Camera.main.ViewportToWorldPoint(new Vector2(Random.Range(10f,14f)/10f, Random.Range(10, 14)/10f));
            Collider2D collider= Physics2D.OverlapCircle(pos,3,LayerMask.GetMask("Ground","Monster"));
            if(collider != null)
            {
                i -= 1;
                continue;
            }
            GameObject obj = MonsterManage.Instance.CreateMonster();
            obj.transform.position = pos;
            
        }
        
    }
}
