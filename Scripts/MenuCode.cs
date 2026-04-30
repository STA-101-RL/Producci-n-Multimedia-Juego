using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuCode : MonoBehaviour
{
    [Header("Botones del Menú Principal")]
    public Button[] buttons;
    private int selectedIndex = 0;

    [Header("Paneles")]
    public GameObject panelOpciones;
    public GameObject panelCreditos;

    [Header("Botones de Cierre de Paneles")]
    public Button botonCerrarOpciones;
    public Button botonCerrarCreditos;

    void Start()
    {
        buttons[0].onClick.AddListener(OnStartClicked);
        buttons[1].onClick.AddListener(OnOptionsClicked);
        buttons[2].onClick.AddListener(OnCreditosClicked);
        buttons[3].onClick.AddListener(OnExitClicked);

        botonCerrarOpciones.onClick.AddListener(CerrarOpciones);
        botonCerrarCreditos.onClick.AddListener(CerrarCreditos);

        panelOpciones.SetActive(false);
        panelCreditos.SetActive(false);

        buttons[selectedIndex].Select();
    }

    void Update()
    {
        if (!panelOpciones.activeSelf && !panelCreditos.activeSelf)
            Navigation();
    }

    void Navigation()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex = (selectedIndex - 1 + buttons.Length) % buttons.Length;
            buttons[selectedIndex].Select();
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedIndex = (selectedIndex + 1) % buttons.Length;
            buttons[selectedIndex].Select();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            buttons[selectedIndex].onClick.Invoke();
        }
    }

    void OnStartClicked()
    {
        SceneManager.LoadScene("juego");
    }

    void OnCreditosClicked()
    {
        panelCreditos.SetActive(true);
        botonCerrarCreditos.Select();
    }

    void OnOptionsClicked()
    {
        panelOpciones.SetActive(true);
        botonCerrarOpciones.Select();
    }

    void OnExitClicked()
    {
        Debug.Log("Salir");
        Application.Quit();
    }

    void CerrarOpciones()
    {
        panelOpciones.SetActive(false);
        buttons[selectedIndex].Select();
    }

    void CerrarCreditos()
    {
        panelCreditos.SetActive(false);
        buttons[selectedIndex].Select();
    }
}