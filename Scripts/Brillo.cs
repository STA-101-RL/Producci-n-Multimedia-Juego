using UnityEngine;
using UnityEngine.UI;

public class Brillo : MonoBehaviour
{
    public Slider slider;

    public Image panelBrillo;

    private float sliderValue;

    private float valorBlack;

    private float valorWhite;
    void Start()
    {
        sliderValue = PlayerPrefs.GetFloat("Brillo", 0.5f);

        if (slider != null)
        {
            slider.value = sliderValue;
            slider.onValueChanged.AddListener(ChangeSlider);
        }

        AplicarBrillo(sliderValue);
    }

    public void ChangeSlider (float valor)
    {
        sliderValue = valor;
        PlayerPrefs.SetFloat("Brillo", sliderValue);
        PlayerPrefs.Save();

        AplicarBrillo(sliderValue);
    }

    void AplicarBrillo(float valor)
    {
        valorBlack = 1f - valor - 0.5f;
        valorWhite = valor - 0.5f;

        if (valor < 0.5f)
        {
            panelBrillo.color = new Color(0f, 0f, 0f, valorBlack);
        }
        else if (valor > 0.5f)
        {
            panelBrillo.color = new Color(1f, 1f, 1f, valorWhite);
        }
        else
        {
            panelBrillo.color = new Color(0f, 0f, 0f, 0f);
        }
    }
    void Update()
    {
        
    }
}
