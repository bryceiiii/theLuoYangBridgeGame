using UnityEngine;

public class ObjectController : MonoBehaviour
{
    public int score;//加分情况
    public int health;//加血情况
    public float lifeTime = 0;//存活时间
    public AudioSource audioSource;//音效组件

    // 可在 Inspector 指定要播放的音频（优先使用此项）
    public AudioClip hitClip;
    [Range(0f, 1f)]
    public float hitVolume = 1f;

    // 防止重复触发
    private bool played = false;

    private void Start()
    {
        lifeTime = 0;
        // 音频组件初始化（若未挂载则自动添加）
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (played) return; // 已播放过则忽略
            played = true;

            // 1. 取消碰撞功能与物理影响，防止乱动
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false; // 关闭物理模拟（如果有刚体的话）

            // 2. 绑定在被碰撞物体（Player）上
            transform.SetParent(other.transform);

            float destroyDelay = 0f;

            if (audioSource != null)
            {
                if (hitClip != null)
                {
                    audioSource.PlayOneShot(hitClip, hitVolume);
                    destroyDelay = hitClip.length;
                }
                else if (audioSource.clip != null)
                {
                    audioSource.Play();
                    destroyDelay = audioSource.clip.length;
                }
            }

            // 如果没有可播放音频，立即或短延迟销毁
            if (destroyDelay <= 0f) destroyDelay = 0.01f;

            // 在音频播放完后销毁物体
            Destroy(gameObject, destroyDelay);
        }
    }

    private void Update()
    {
        lifeTime += Time.deltaTime;
        //时间大于2销毁（如果还没被触发）
        if (lifeTime > 2 && !played)
        {
            Destroy(gameObject);
        }
    }
}