using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SkillManage :MonoBehaviour
{
    public GameObject Magic;
    public GameObject Player;
    public static SkillManage Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 重复实例直接销毁
        }
        else
        {
            Instance = this;
        }


        GetAllSkillFromResources();

    }
    private void Start()
    {
        Player= GameObject.Find("Player") as GameObject;
    }
    // 所有可用能力列表（可在Inspector中赋值）
    [Serialize]
    public List<SkillData> AllSkills;

    // 玩家已拥有的能力
    private List<SkillData> OwnSkills = new List<SkillData>();

    // 检查能力是否已拥有
    public bool HasSkill(SkillData skill)
    {
        return OwnSkills.Contains(skill);
    }

    // 添加能力并应用效果
    public void AddSkill(SkillData skill)
    {
        if (skill.isUnique && HasSkill(skill)) return;

        OwnSkills.Add(skill);
        ApplySkillEffect(skill);
    }

    // 应用能力效果
    private void ApplySkillEffect(SkillData skill)
    {
        switch (skill.type)
        {
            case SkillType.BulletDamageUp:
                BulletManage.Instance.CurDamage += skill.value;
                BulletManage.Instance.RefreshProPerty();
                break;
            case SkillType.PlayerSpeedUp:
                Player.GetComponent<PlayerControl>().ModifyPropertyByReflection("XSpeed", skill.value);
                break;
            case SkillType.BulletNumUp:
                Magic.GetComponent<Magic>().BulletNum += skill.value;
                break;
            case SkillType.PlayerTwoJump:
                Player.GetComponent< PlayerControl>().CanTwoJump = true;
                break;
            case SkillType.MonsterSpeedDown:
                MonsterManage.Instance.ChangeMonsterPrefab("MoveSpeed", skill.value);
                break;

            case SkillType.ChantingPosNumup:
                GameObject obj= GameObject.Instantiate(Resources.Load("Prefabs/ChantingPos/ChantingPos") as GameObject,GameObject.Find("ChantingPosList").transform);

                obj.GetComponent<ChantingPos>().ChangePos();
                break;

            case SkillType.BulletLifeTimeUp:
                BulletManage.Instance.CurLifeTime += skill.value;
                break;
            case SkillType.ChantingTimeDown:
                foreach(Transform tran in GameObject.Find("ChantingPosList").transform)
                {
                    tran.GetComponent<ChantingPos>().ChantingTime += skill.value;
                }
                Resources.Load("Prefabs/ChantingPos/ChantingPos").GetComponent<ChantingPos>().ChantingTime += skill.value;
                break;
            case SkillType.BulletCanBoom:
                BulletManage.Instance.CanBoom = true;
                break;
            case SkillType.BulletCanDivision:
                BulletManage.Instance.CanDivision = true;
                break;

            
        }
    }

    // 随机获取3个可选能力
    public List<SkillData> GetRandomAbilities(int count = 3)
    {
        List<SkillData> candidates = new List<SkillData>();

        // 筛选可选能力（排除已拥有的唯一能力）
        foreach (var skill in AllSkills)
        {
            if (!skill.isUnique || !HasSkill(skill))
            {
                candidates.Add(skill);
            }
        }

        // 随机选择3个
        List<SkillData> result = new List<SkillData>();
        for (int i = 0; i < count; i++)
        {
            if (candidates.Count == 0) break;

            int randomIndex = Random.Range(0, candidates.Count);
            result.Add(candidates[randomIndex]);
            candidates.RemoveAt(randomIndex);
        }

        return result;
    }
    public void GetAllSkillFromResources()
    {
        SkillData[] skills = Resources.LoadAll<SkillData>("Data");
        AllSkills.AddRange(skills);

    }
}
