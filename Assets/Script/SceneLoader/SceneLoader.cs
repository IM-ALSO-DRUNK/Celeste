using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance;
    public Image loadingBar; // 加载进度条
    private string sceneToLoad; // 目标场景名称
    public bool Really;
    public GameObject Player;

    [Tooltip("在加载场景下所需的等待时间")]
    public float WaitTime;



    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }



    // 开始加载流程
    public void LoadScene(string sceneName)
    {
        sceneToLoad = sceneName;
        // 先切换到加载场景
        SceneManager.LoadScene("LoadingScene");

    }
    public void  Init()
    {
        Player = GameObject.Find("Player");
        if(Player!=null)
        {
            Player.SetActive(false);

        }
    }

    // 在加载场景中开始异步加载目标场景
    void OnEnable()
    {

        SceneManager.sceneLoaded += OnSceneLoaded;



    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "LoadingScene" && !string.IsNullOrEmpty(sceneToLoad))
        {
            Init(); 
            loadingBar = GameObject.Find("Canvas/Loading").GetComponent<Image>();
            if (loadingBar == null)
            {
                Debug.LogError("在LoadingScene中找不到名为'Loading'的进度条！");
            }
            if (Really)
            {
                StartCoroutine(LoadTargetSceneAsync());

            }
            else
            {
                StartCoroutine(LoadTargetSceneWithFixedDelay());
            }
        }
        else
        {
            if(scene.name == "BossScenes")
            {
                Player.SetActive (true);
                Player.transform.GetComponentInChildren<CinemachineVirtualCamera>().m_Lens.OrthographicSize = 10;
                Player.transform.GetComponentInChildren<CinemachineConfiner2D>().m_BoundingShape2D = GameObject.Find("MapBound").GetComponent<PolygonCollider2D>();

            }
            loadingBar = null;
        }
    }

    // 异步加载目标场景
    IEnumerator LoadTargetSceneAsync()
    {
        yield return new WaitForSeconds(0.1f);

        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneToLoad);
        asyncOperation.allowSceneActivation = false;


        while (!asyncOperation.isDone)
        {
            loadingBar.fillAmount = asyncOperation.progress;

            if (asyncOperation.progress >= 0.9f)
            {

                loadingBar.fillAmount = 1f;
                asyncOperation.allowSceneActivation = true;
            }

            yield return null;
        }




        // 重置加载信息，准备下一次加载
        sceneToLoad = "";
        loadingBar = null;
    }

    IEnumerator LoadTargetSceneWithFixedDelay()
    {


        yield return new WaitForSeconds(0.1f);
        // 开始异步加载目标场景（后台加载）
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneToLoad,LoadSceneMode.Single);
        asyncOperation.allowSceneActivation = false; // 先不激活场景

        float elapsedTime = 0f; 

        // 记录开始时间（用真实时间，不受游戏暂停影响）
        float startTime = Time.realtimeSinceStartup;
  
        // 在3秒内更新进度条
        while (elapsedTime < WaitTime)  
        {
           

            // 计算已过去的时间（使用真实时间）
            elapsedTime = Time.realtimeSinceStartup - startTime;

            // 进度条从0到1随时间变化
            float progress = Mathf.Lerp(0f, 1f, elapsedTime / WaitTime);
            loadingBar.fillAmount = progress;


            yield return null; // 等待一帧
        }

        // 确保进度条完全充满
        loadingBar.fillAmount = 1f;

        // 3秒时间到，激活场景
        asyncOperation.allowSceneActivation = true;

        // 重置加载信息
        sceneToLoad = "";
        loadingBar = null;
    }
}
