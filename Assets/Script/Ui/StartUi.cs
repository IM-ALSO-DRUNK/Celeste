using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartUi : MonoBehaviour
{


    public  Image[] images;

    public void Onclick()
    {

        StartCoroutine(BgDisplay());

    }

    IEnumerator BgDisplay()
    {
        for(int i=0; i<images.Length; i++)
        {
            images[i].gameObject.SetActive(true);
        }
        Camera.main.DOShakePosition(0.5f, 0.25f, 10, 90, true);

        yield return new WaitForSecondsRealtime(1);
        SceneLoader.instance.LoadScene("MoveScenes");

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
