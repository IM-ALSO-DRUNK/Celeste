using System;
using System.Collections.Generic;
using System.Diagnostics;


[Serializable]


public class FSM//有限状态机
{
    public IState CurState;//当前所在状态
    public Dictionary<BossState, IState> StateDict;//存储状态和状态实现类的关系字典
    public  BlackBorad borad;

    public FSM(BlackBorad borad)
    {

        StateDict = new Dictionary<BossState, IState>();
        this.borad = borad;
    }

    public void AddState(BossState type, IState state)
    {
        if (StateDict.ContainsKey(type))
        {
            return;
        }
        if (state == null)
        {
            return;
        }
        StateDict.Add(type, state);
    }

    public void SwitchState(BossState type)
    {
        if (!StateDict.ContainsKey(type))
        {
            Console.WriteLine($"不存在{type}这个状态的实例");
            return;
        }
        if (CurState != null)
        {
            CurState.OnExit();
        }
        CurState = StateDict[type];
        CurState.OnEnter();


    }

    public void OnUpdate()
    {
        CurState.OnUpdate();
    }


}