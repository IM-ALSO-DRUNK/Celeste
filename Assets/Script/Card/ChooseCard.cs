using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseCard : MonoBehaviour
{


    [SerializeField] private Text nameText;
    [SerializeField] private Text descText;
    public Button ButtonRandom;

    private SkillData skill;
    private System.Action<SkillData> onSelect;

    // 初始化卡片
    public void Initialize(SkillData data, System.Action<SkillData> selectCallback)
    {
        skill = data;
        onSelect = selectCallback;


        nameText.text = data.SkillName;
        descText.text = data.description;
    }

    public void Start()
    {
        CheckRandomButton();
    }

    // 按钮点击事件
    public void OnClick()
    {
        onSelect?.Invoke(skill);
    }


    //事件广播, 也是卡片刷新按钮的回调函数
    public void ChangeCard()
    {
        EventCenter.Instance.EventTrigger<GameObject>(EventName.ChangeCard,this.gameObject);
        
    }
    public void CheckRandomButton()
    {
        if (UiManage.Instance.CoinNum < UiManage.Instance.ChangeCoinNum)
        {
            ButtonRandom.gameObject.SetActive(false);
        }
    }
}
