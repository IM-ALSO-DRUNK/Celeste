using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public interface IState//所有状态的接口
{
    void OnEnter();
    void OnExit();
    void OnUpdate();

}
public  enum BossState
{
    idle,
    dead,
    chant,
    transmit,
    summonmoster
}

public class BossIdleState : IState
{
    public float Idle;
    public FSM fsm;
    public BlackBorad board;
    public BossIdleState(FSM F)
    {
        fsm = F;
        board = F.borad;
    }
    public void OnEnter()
    {

        Idle = 0;


    }

    public void OnExit()
    {

    }

    public void OnUpdate()
    {
        Idle += Time.deltaTime;
        if(Idle>board.IdleTime)
        {
            int RandomNum= UnityEngine.Random.Range(0, 3);
            switch (RandomNum)
            {
                case 0:
                    {
                        fsm.SwitchState(BossState.chant);

                        break;
                    }

                case 1:
                    {

                        fsm.SwitchState(BossState.summonmoster);

                        break;
                    }
                case 2:
                    {
                        fsm.SwitchState(BossState.transmit);

                        break;
                    }
                
               
            }



                


        }
    }
}
public class BossDeadState : IState
{

    public FSM fsm;
    public BlackBorad board;
    public BossDeadState(FSM F)
    {
        fsm = F;
        board = F.borad;
    }
    public void OnEnter()
    {
    }

    public void OnExit()
    {
        throw new System.NotImplementedException();
    }

    public void OnUpdate()
    {
        throw new System.NotImplementedException();
    }
}

public class BossChantState : IState
{
    public FSM fsm;
    public BlackBorad board;
    public float Chant;
    public int i;
    public BossChantState(FSM F)
    {
        fsm = F;
        board = F.borad;
    }
    public void OnEnter()
    {
        board.Boss.GetComponent<Animator>().SetBool("Attack", true);
        Chant = 0;
        i = 0;
    }

    public void OnExit()
    {
        board.Boss.GetComponent<Animator>().SetBool("Attack", false);

    }

    public void OnUpdate()
    {
        CreateBossBullet();
    }
    public void CreateBossBullet()
    {
        Chant += Time.deltaTime;
        if(Chant>board.ChantCD)
        {

            SoundManage.Instance.PlaySounds(Globa.BossAttack);
            GameObject obj = GameObject.Instantiate(board.BossBulletPrefab);
            obj.transform.position = board.Player.transform.position + (board.BossBulletHeight * Vector3.up);
            Chant = 0;
            i++;
            
            
        }
        if (i >= board.BossBulletNum)
        {
            fsm.SwitchState(BossState.idle);

        }
    }
}

public class BossTransmitState :  IState
{

    public FSM fsm;
    public BlackBorad board;
    public float TransmitTime;
    public BossTransmitState(FSM F)
    {
        fsm = F;
        board = F.borad;

    }
    public void OnEnter()
    {
        board.Boss.GetComponent<Animator>().SetBool("Transmit", true);
        TransmitTime = 0;
    }

    public void OnExit()
    {
        board.Boss.GetComponent<Animator>().SetBool("Transmit", false);

    }

    public void OnUpdate()
    {
        ChangePos();
        
    }
    public void  ChangePos()
    {

      
        TransmitTime += Time.deltaTime;
        
        if( TransmitTime > 2 )
        {
            SoundManage.Instance.PlaySounds(Globa.Transmit);
            int index = UnityEngine.Random.Range(0, board.BossBorn.childCount);
            board.Boss.transform.position = board.BossBorn.transform.GetChild(index).transform.position;
            fsm.SwitchState(BossState.idle);
        }
        
    }

}

public class BossSummonMonsterState : IState
{
    public FSM fsm;
    public BlackBorad board;
    public float SummonTime;
    public BossSummonMonsterState(FSM F)
    {
        fsm = F;
        board = F.borad;
    }
    public void OnEnter()
    {
        board.Boss.GetComponent<Animator>().SetBool("SummonMonster", true);
        SummonTime = 0;
    }

    public void OnExit()
    {
        board.Boss.GetComponent<Animator>().SetBool("SummonMonster", false);

    }

    public void OnUpdate()
    {
        CreateMonster();
    }
    public void CreateMonster()
    {

        
        SummonTime += Time.deltaTime;
        
        if(SummonTime> 2 )
        {
            GameManage.Instance.CreateMonsters(board.SummonMonsterNum);

            fsm.SwitchState(BossState.idle);
        }
        


    }
}

[Serializable]
public class BlackBorad
{
    public GameObject Boss;
    public float IdleTime;
    public GameObject BossBulletPrefab;
    public GameObject Player;
    public float ChantCD;
    public float BossBulletHeight;
    public float BossBulletNum;
    public UnityEngine.Transform BossBorn;
    public int SummonMonsterNum;
}

public class Boss : Monster
{


    private FSM fsm;

    public BlackBorad board;   

    void Start()
    {

        fsm = new FSM(board);
        board.Player = GameObject.Find("Player");
        board.BossBorn = GameObject.Find("BossBornList").transform;
        fsm.AddState(BossState.idle, new BossIdleState(fsm));
        fsm.AddState(BossState.dead,new BossDeadState(fsm));
        fsm.AddState(BossState.chant,new BossChantState(fsm));
        fsm.AddState(BossState.transmit,new BossTransmitState(fsm));
        fsm.AddState(BossState.summonmoster,new  BossSummonMonsterState(fsm));
        fsm.SwitchState(BossState.idle);
       
    }

    // Update is called once per frame
    void Update()
    {
        fsm.OnUpdate();

    }


    public override void ChangeHealth(float Damage)
    {
        Health = Mathf.Clamp(Health - Damage, 0, MaxHealth);
        if (Health <= 0)
        {
            transform.GetComponent<Animator>().SetBool("Dead", true);
        }
    }
    public void DestroyMe()
    {
        Destroy(gameObject);
    }




}