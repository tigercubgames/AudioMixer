using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class MuteToggle : MonoBehaviour
{
    private const float MinVolume = -80f;
    private const float MaxVolume = 0f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerParameters _parameter;

    private Toggle _toggle;

    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        _toggle.onValueChanged.AddListener(ToggleMute);
    }

    private void OnDisable()
    {
        _toggle.onValueChanged.RemoveListener(ToggleMute);
    }

    private void ToggleMute(bool isEnabled)
    {
        if (_audioMixer != null)
        {
            float volume = isEnabled ? MaxVolume : MinVolume;
            _audioMixer.SetFloat(_parameter.ToString(), volume);
        }
    }
}
