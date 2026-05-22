using UnityEngine;
using System.Collections;
public class DialogAudioPlayer : MonoBehaviour
{
    public static DialogAudioPlayer Instance;
    private AudioSource _audioSource;

    void Awake()
    {
        // 强制单例+自动添加AudioSource
        if (Instance == null)
        {
            Instance = this;
            _audioSource = GetComponent<AudioSource>();
            if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();
        }
        else Destroy(gameObject);
    }

    // 播放音频（加固空判断）
    public void PlayAudios(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
        {
            Debug.Log("当前对话无配置音频");
            return;
        }
        StopAudios();

        // 直接播放第一段，兼容多句（逐句播放）
        _audioSource.clip = clips[0];
        _audioSource.Play();

        // 多句音频自动播放下一句
        if (clips.Length > 1)
        {
            StartCoroutine(PlayNextClips(clips, 1));
        }
    }

    // 协程播放多段音频
    IEnumerator PlayNextClips(AudioClip[] clips, int index)
    {
        yield return new WaitForSeconds(_audioSource.clip.length);
        if (index < clips.Length)
        {
            _audioSource.clip = clips[index];
            _audioSource.Play();
            StartCoroutine(PlayNextClips(clips, index + 1));
        }
    }

    // 停止音频
    public void StopAudios()
    {
        StopAllCoroutines();
        if (_audioSource != null) _audioSource.Stop();
    }
}