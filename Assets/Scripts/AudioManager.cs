using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource attackSource;
    [SerializeField] AudioSource destroySource;
    [SerializeField] AudioSource buttonSource;
    [SerializeField] AudioSource failSource;
    [SerializeField] AudioSource selectSource;
    private bool isInDanger;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void UpdateBGM(bool danger)
    {
        if (isInDanger == danger) return;
        isInDanger = danger;
        bgmSource.pitch = isInDanger ? 1.5f : 1f;
    }

    public void ResetBGM()
    {
        bgmSource.pitch = 1f;
        bgmSource.Play();
    }

    public void PlayFailAudio()
    {
        bgmSource.Stop();
        failSource.Play();
    }

    public void PlayAttackAudio()
    {
        attackSource.Play();
    }

    public void PlayButtonAudio()
    {
        buttonSource.Play();
    }

    public void PlayDestroyAudio()
    {
        destroySource.Play();
    }

    public void PlaySelectAudio()
    {
        selectSource.Play();
    }
}
