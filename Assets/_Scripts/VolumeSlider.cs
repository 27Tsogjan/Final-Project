using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    private const string Key = "masterVolume";
    private Slider slider;

    private void Awake() {
        slider = GetComponent<Slider>();
    }

    // OnEnable matters: the pause panel starts hidden, so the slider
    // syncs to the saved volume each time the panel opens
    private void OnEnable() {
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(Key, 1f));
        slider.onValueChanged.AddListener(OnChanged);
    }

    private void OnDisable() {
        slider.onValueChanged.RemoveListener(OnChanged);
    }

    private void OnChanged(float value) {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(Key, value);
    }
}