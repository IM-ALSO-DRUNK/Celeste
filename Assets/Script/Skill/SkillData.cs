using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
[CreateAssetMenu(fileName = "NewAbility", menuName = "Game/Skill")]
public class SkillData : ScriptableObject
{
    public string SkillName; // 能力名称
    public string description; // 能力描述
   
    public SkillType type; // 能力类型
    public float value; // 数值（如攻击力提升值）
    public bool isUnique; // 是否为唯一能力（只能获取一次）
}
