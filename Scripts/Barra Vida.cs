using UnityEngine.UI;
using UnityEngine;

public class BarraVida : MonoBehaviour
{
    public Image rellenoBarraVida;
    private MovementPlayer playerController;
    private float vidaMax;
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<MovementPlayer>();
        vidaMax = playerController.Vida;
    }


    void Update()
    {
        rellenoBarraVida.fillAmount = playerController.Vida / vidaMax;
    }
}
