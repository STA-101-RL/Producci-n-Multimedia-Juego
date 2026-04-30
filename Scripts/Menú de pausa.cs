using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menúdepausa : MonoBehaviour
{
    [Header("Referencias UI")]

    [Header("Referencias UI")]

    [SerializeField] private GameObject botonPausa;

    [SerializeField] private GameObject menuPausa;

    [SerializeField] private Button botonCerrarOpciones;

    [SerializeField] private Button botonCerrarMenuPausa;

    private bool juegoPausado = false;

    private void Start()
    {
        menuPausa.SetActive(false);

        if (botonCerrarOpciones != null)
            botonCerrarOpciones.onClick.AddListener(CerrarPanelOpciones);

        if (botonCerrarMenuPausa != null)
            botonCerrarMenuPausa.onClick.AddListener(Reanudar); // <-- aquí también había un error
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
                Reanudar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        juegoPausado = true;
        Time.timeScale = 0f;

        foreach (AudioSource a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            a.Pause();

        botonPausa.SetActive(false);
        menuPausa.SetActive(true);
    }

    public void Reanudar()
    {
        juegoPausado = false;
        Time.timeScale = 1f;

        foreach (AudioSource a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            a.Play();

        botonPausa.SetActive(true);
        menuPausa.SetActive(false);
    }

    public void Reiniciar()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SalirAlMenu()
    {
        juegoPausado = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Jaguar Warrior 3");
    }

    public void CerrarPanelOpciones()
    {
        menuPausa.SetActive(false);
    }
}
