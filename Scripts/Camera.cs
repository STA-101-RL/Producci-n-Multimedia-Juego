using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform Jugador;

    public float suavidad = 0.1f;

    public Vector3 distancia;
    private void LateUpdate()
    {
        Vector3 posicionObjetivo = Jugador.position + distancia;
        Vector3 nuevaPosicion = Vector3.Lerp(transform.position, posicionObjetivo, suavidad);
        transform.position = nuevaPosicion;
    }
}
