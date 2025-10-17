using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventCenter
{
    public static EventCenter _Instance;
    public static EventCenter Instance
    {
        get
        {
            if (_Instance == null)
            {
                _Instance = new EventCenter();
            }
            return _Instance;
        }
    }


    //事件集合的查阅字典
    private Dictionary<string, IeventInfo> EventDict = new Dictionary<string, IeventInfo>();



    public void AddEventListener(string name, UnityAction action)
    {
        if (EventDict.ContainsKey(name))
        {
            (EventDict[name] as EventInfo).action += action;
        }
        else
        {
            EventDict.Add(name, new EventInfo(action));
        }
    }

    public void EventTrigger(string name)
    {
        if (EventDict.ContainsKey(name))
        {
            if ((EventDict[name] as EventInfo).action != null)
            {
                (EventDict[name] as EventInfo).action.Invoke();
            }
        }
    }

    public void AddEventListener<T>(string name, UnityAction<T> action)
    {
        if (EventDict.ContainsKey(name))
        {
            (EventDict[name] as EventInfo<T>).action += action;
        }
        else
        {
            EventDict.Add(name, new EventInfo<T>(action));
        }
    }

    public void EventTrigger<T>(string name, T info)
    {
        if (EventDict.ContainsKey(name))
        {
            if ((EventDict[name] as EventInfo<T>).action != null)
            {
                (EventDict[name] as EventInfo<T>).action.Invoke(info);
            }
        }
    }
    public void RemoveEventListener(string name, UnityAction action)
    {
        if (EventDict.ContainsKey(name))
        {
            (EventDict[name] as EventInfo).action -= action;
        }
    }

    public void RemoveEventListener<T>(string name, UnityAction<T> action)
    {
        if (EventDict.ContainsKey(name))
        {
            (EventDict[name] as EventInfo<T>).action -= action;
        }
    }
    public void DictClear()
    {
        EventDict.Clear();
    }


}

public interface IeventInfo
{

}

public class EventInfo : IeventInfo
{
    public UnityAction action;

    public EventInfo(UnityAction action)
    {
        this.action += action;
    }
}

public class EventInfo<T> : IeventInfo
{
    public UnityAction<T> action;

    public EventInfo(UnityAction<T> action)
    {
        this.action += action;
    }
}
public class EventName
{
    public const string EventChangeHealth = "EventChangeHealth";
    public const string SaveCoin = "SaveCoin";
    public const string ChangeCard = "ChangeCard";



}