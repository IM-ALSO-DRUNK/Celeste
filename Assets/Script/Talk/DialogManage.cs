using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DialogManage : MonoBehaviour
{
    public Image ImageR;//图片位置
    public Image ImageL;

    public Text Dialog;//对话内容
    public Text Name;//名字

    public TextAsset Talk;//.csv文件

    public Dictionary<string, Image> ImageDict;//存储图片的地方

    public string[] rows;//提取出每一行内容所存放的容器

    public int DialogIndex; //下一个对话的id

    public Button button;//继续的按钮

    public GameObject ChooseButton;

    public GameObject ChooseButtonList;
    public void UpdateText(string name, string dialog)
    {
        Dialog.text = dialog;
        Name.text = name;

    }

    public void UpdateImage(string name, int LR)
    {
        if (LR == 0)
        {
            ImageL = ImageDict[name].GetComponent<Image>();
        }
        else
        {
            if (LR == 1)
            {
                ImageR = ImageDict[name].GetComponent<Image>();
            }
        }
    }

    public void ReadText()//通过换行符来进行提取出一行，但是每一行末尾还有回车符。
    {
        rows = Talk.text.Split('\n');

    }
    void Awake()
    {
        ImageDict = new Dictionary<string, Image>();
        DialogIndex = 1;
    }

    public void UpdateDialog()
    {
        foreach (string row in rows)
        {
            if (string.IsNullOrEmpty(row))//防止该内容是空或者无
            {

                continue;
            }
            string[] cells = row.Split(",");
            if (cells[4].Trim()== "结束" && int.Parse(cells[0]) == DialogIndex)
            {
                gameObject.SetActive(false);
                Time.timeScale = 1;
                return;
            }
            if (cells[4].Trim()== "选择" && int.Parse(cells[0]) == DialogIndex)
            {
                button.gameObject.SetActive(false);
                CreateOption(int.Parse(cells[0]));
            }
            if (cells[4].Trim() == "对话" && int.Parse(cells[0]) == DialogIndex)
            {
                button.gameObject.SetActive(true);
                UpdateText(cells[1], cells[2]);
                DialogIndex = int.Parse(cells[3]);//将下段对话的坐标留下，用于下次的查找。
                return;
            }

        }

    }

    public void CreateOption(int index)
    {

        
        string[] cells = rows[index].Split(",");
        if (cells[4].Trim()!="选择")
        {
            return;
        }
        GameObject obj = GameObject.Instantiate(ChooseButton, ChooseButtonList.transform);
        obj.GetComponentInChildren<Text>().text = cells[2];
        obj.GetComponent<Button>().onClick.AddListener(() =>
        {

            OptionClick(int.Parse(cells[3]));
        });
        CreateOption(index + 1);

    }

    public void OptionClick(int NextDialogId)
    {

        DialogIndex = NextDialogId;
        UpdateDialog();
        foreach(Transform tran in ChooseButtonList.transform)
        {
            Destroy(tran.gameObject);
        }

    }
    void Start()
    {
        ReadText();
        UpdateDialog();
        button.GetComponent<Button>().onClick.AddListener(
            () =>
            {
                UpdateDialog();

            }

            );
    }

    // Update is called once per frame
    void Update()
    {

    }


}