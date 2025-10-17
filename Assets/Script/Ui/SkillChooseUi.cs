using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillChooseUi : MonoBehaviour
{
    public GameObject SkillCardPrefab;
    public Transform cardContainer;
    public GameObject panel;

    private List<SkillData> currentOptions;

    public void Awake()
    {

        EventCenter.Instance.AddEventListener<GameObject>(EventName.ChangeCard, ChangeCard);
    }
    private void Start()
    {
       
        // 初始隐藏面板
        panel.SetActive(false);
    }

    // 显示选择面板
    public void ShowSelection()
    {
        SoundManage.Instance.PlaySounds(Globa.OpenPanel, 2.5f);

        // 清空现有卡片
        foreach (Transform child in cardContainer)
        {
            Destroy(child.gameObject);
        }

        // 获取随机能力选项
        currentOptions = SkillManage.Instance.GetRandomAbilities();

        // 创建卡片
        foreach (var Skill in currentOptions)
        {
            CreateSkillCard(Skill);
        }

        // 显示面板并暂停游戏
        panel.SetActive(true);
        Time.timeScale = 0;
    }

    // 创建能力卡片
    private void CreateSkillCard(SkillData skill)
    {
        GameObject card = Instantiate(SkillCardPrefab, cardContainer);
        card.GetComponent<ChooseCard>().Initialize(skill, OnAbilitySelected);
    }

    // 选择能力后的回调
    private void OnAbilitySelected(SkillData skill)
    {
        SoundManage.Instance.PlaySounds(Globa.ComfirmItem, 2.5f);

        SkillManage.Instance.AddSkill(skill);
        // 隐藏面板并恢复游戏
        panel.SetActive(false);
        GameManage.Instance.HaveMonster = true;

        Time.timeScale = 1;
    }


    //删除卡牌的回调函数
    public void ChangeCard(GameObject card)
    {

        float num = UiManage.Instance.CoinNum;
        num = Mathf.Clamp(num - UiManage.Instance.ChangeCoinNum, 0, 10000);
        UiManage.Instance.CoinNum = num;
        EventCenter.Instance.EventTrigger(EventName.SaveCoin);

        //获取随机能力的数据
        currentOptions = SkillManage.Instance.GetRandomAbilities();

        UiManage.Instance.LoadCoinNum();
        //通过能力来创建卡片
        //CreateSkillCard(currentOptions[0]);
        card.GetComponent<ChooseCard>().Initialize(currentOptions[0], OnAbilitySelected);

        //刷新所有刷新按钮
        CheckCardRandomButton();

    }


    //当金币发生变化后，刷新所有的刷新按钮
    public void CheckCardRandomButton()
    {
        foreach(Transform obj in cardContainer)
        {
            obj.GetComponent<ChooseCard>().CheckRandomButton();
        }
    }

}
