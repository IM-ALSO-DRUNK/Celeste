using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class UiManage : MonoBehaviour
{
    public static UiManage Instance;

    public float CoinNum;

    public float ChangeCoinNum;

    public GameObject CoinNumText;

    public void ChangeHealthUi(float CurHealth)
    {
        
        
        foreach (Transform transform in Instance.transform)
        {
            if (CurHealth >= 100)
            {
                return;
            }
            transform.gameObject.SetActive(false);
            CurHealth += 25;
            
        }
    }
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




    }
    void Start()
    {
        LoadCoinNum();
        CoinNumText.GetComponent<Text>().text = CoinNum.ToString();
        EventCenter.Instance.AddEventListener<float>(EventName.EventChangeHealth, ChangeHealthUi);
        EventCenter.Instance.AddEventListener(EventName.SaveCoin, SaveCoinNum);
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SaveCoinNum()
    {
        string json=JsonConvert.SerializeObject(CoinNum);
        string path=Application.persistentDataPath + "/User/CoinNum.json" ;
        if(!Directory.Exists(Application.persistentDataPath+ "/User"))
        {
            Directory.CreateDirectory(Application.persistentDataPath + "/User");
        }
        File.WriteAllText(path, json);
    }

    public void LoadCoinNum()
    {
        string path = Application.persistentDataPath +"/User/CoinNum.json";
        string json=File.ReadAllText(path);
        float coin=JsonConvert.DeserializeObject<float>(json);
        CoinNum = coin;
        CoinNumText.GetComponent<Text>().text = CoinNum.ToString();

    }
    
}
