using UnityEngine;
using UnityEngine.UI;

public class Audioi : MonoBehaviour
{
    public Slider slider;
    public Image imagenMute;

    void Start()
    {
        float volumen = PlayerPrefs.GetFloat("volumenAudio", 0.5f);
        slider.value = volumen;
        AudioListener.volume = volumen;

        RevisarSiEstoyMute();
    }

    public void ChangeSlider(float valor)
    {
        slider.value = valor;

        PlayerPrefs.SetFloat("volumenAudio", valor);

        AudioListener.volume = valor;

        RevisarSiEstoyMute();
    }

    private void RevisarSiEstoyMute()
    {
        if (slider.value == 0)
        {
            imagenMute.enabled = true;
        }
        else
        {
            imagenMute.enabled = false;
        }
    }
}