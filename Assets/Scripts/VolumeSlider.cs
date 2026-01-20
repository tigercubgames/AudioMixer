using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    private const float MinLinearVolume = 0.0001f;
    private const float MaxLinearVolume = 1f;
    private const float DecibelMultiplier = 20f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerParameters _parameter;

    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
        SetupSliderRange();
    }

    private void OnEnable()
    {
        _slider.onValueChanged.AddListener(OnVolumeChanged);
        OnVolumeChanged(_slider.value);
    }

    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(OnVolumeChanged);
    }

    private void OnVolumeChanged(float linearValue)
    {
        if (_audioMixer != null)
        {
            float decibels = ConvertToDecibels(linearValue);
            _audioMixer.SetFloat(_parameter.ToString(), decibels);
        }
    }

    private float ConvertToDecibels(float linearValue)
    {
        float clampedValue = Mathf.Clamp(linearValue, MinLinearVolume, MaxLinearVolume);
        return Mathf.Log10(clampedValue) * DecibelMultiplier;
    }

    private void SetupSliderRange()
    {
        _slider.minValue = MinLinearVolume;
        _slider.maxValue = MaxLinearVolume;
        
        if (_slider.value < MinLinearVolume)
        {
            _slider.value = MaxLinearVolume;
        }
    }
}
