using UnityEngine;

public class ZombiesSounds : MonoBehaviour
{
    [SerializeField] private float _firstRange;
    [SerializeField] private float _secondRange;
     private GameObject _sourceObj;
    private AudioSource _audioSource;
    private float maxTime;
    private float Timer;

    private void Awake()
    {
        _sourceObj = GameObject.FindWithTag("SFX");
        _audioSource = _sourceObj.GetComponent<AudioSource>();
    }
    void Start()
    {
        maxTime = Random.Range(_firstRange, _secondRange);
        Timer = maxTime;
    }

    void Update()
    {
        if (SoundManager.Instance == null) return;

        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            PlaySound();
        }

    }
    void PlaySound()
    {
        if (_sourceObj != null && Timer <= 0 && !_audioSource.isPlaying)
        {
            SoundManager.Instance.RandomPlay(7, 9);
            maxTime = Random.Range(_firstRange, _secondRange);
            Timer = maxTime;
        }
    }
}
