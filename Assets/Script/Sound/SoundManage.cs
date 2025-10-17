using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class SoundManage : MonoBehaviour
{
    public static SoundManage _instance;//单例模式
    public Dictionary<string, AudioClip> ClipDict;//用来存储已经载入的音乐，不用二次载入。
    public AudioSource audiosource;
    public static SoundManage Instance
    {
        get
        {
            if (_instance == null)
                _instance = new SoundManage();
            return _instance;
        }
        set { _instance = value; }
    }
    private void Awake()
    {
        Instance = this;
        audiosource = GetComponent<AudioSource>();
        ClipDict = new Dictionary<string, AudioClip>();
    }
    public AudioClip LoadClip(string path)//通过路径，将Resources文件下的音乐文件载入。
    {
        return Resources.Load(path) as AudioClip;
    }

    public AudioClip GetClip(string path)
    {

        if (!ClipDict.ContainsKey(path))
        {
            ClipDict.Add(path, LoadClip(path));
        }
        return ClipDict[path];
    }
    public void PlaySound(string path, float volume = 1f)
    {
        audiosource.clip = GetClip(path);
        audiosource.volume = volume;
        audiosource.Play();

    }
    public void StopSound()
    {
        audiosource?.Stop();
    }

    public void PlaySounds(string name, float volume = 1f)
    {
        audiosource.PlayOneShot(GetClip(name), volume);
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
