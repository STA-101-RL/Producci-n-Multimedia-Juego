using UnityEngine;
using UnityEngine.UI;

public class Buttons : MonoBehaviour
{
    public SceneTransition transition;

    public void IniciarJuego()
    {
        transition.CambiarEscena("Fungi Knight 8 Final");
    }
}