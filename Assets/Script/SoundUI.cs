using UnityEngine;
using UnityEngine.Audio;


public class SoundUI : MonoBehaviour
{
    public AudioMixer audioMixer;

    public void SetLevel(float value)
    {
        float dB = Mathf.Lerp(-45f, 10f, value);
        audioMixer.SetFloat("BGM", dB);
    }
}
