using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SingleSoundButton : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _clip;
    [SerializeField][Range(0f, 1f)] private float _volume = 1f;
    
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(PlaySound);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(PlaySound);
    }

    private void PlaySound()
    {
        if (_audioSource != null && _clip != null)
        {
            _audioSource.PlayOneShot(_clip, _volume);
        }
    }
}
