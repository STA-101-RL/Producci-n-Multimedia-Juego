using UnityEngine.UI;
using UnityEngine;

public class MovementPlayer : MonoBehaviour
{
    public float speed = 5f;
    public Image puntosPersonaje;
    public int Vida = 7;
    public bool vivo = true;
    public int danio = 1;
    public GameObject HitBox;
    public Transform spriteTransform;
    public float puntosActuales = 0;
    public float puntosMaximos = 100;

    private bool atacando = false;
    private Rigidbody2D rb;
    private Vector2 movement;
    private MovementPlayer playerController;
    private BoxCollider2D hitboxCollider;
    private SpriteRenderer hitboxSprite;
    private float puntosMax;

    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        hitboxCollider = HitBox.GetComponent<BoxCollider2D>();
        hitboxSprite = HitBox.GetComponent<SpriteRenderer>();


        hitboxCollider.enabled = false;
        hitboxSprite.enabled = false;

        puntosPersonaje.fillAmount = 0f;
    }

    public void QuitaVida(int menosVida)
    {
        if (!vivo) return;

        Vida -= menosVida;

        if (Vida <= 0)
        {
            vivo = false;
            Debug.Log("Jugador pierde");
            gameObject.SetActive(false);
        }
    }

    void Atacar()
    {
        atacando = true;

        hitboxCollider.enabled = true;
        hitboxSprite.enabled = true;

        Invoke(nameof(DesactivarAtaque), 0.2f);
    }

    void DesactivarAtaque()
    {
        hitboxCollider.enabled = false;
        hitboxSprite.enabled = false;

        atacando = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Punto"))
        {
            SumarPuntos(1f);
            Destroy(other.gameObject);
        }
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement != Vector2.zero)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        if (movement.x > 0)
        {
            spriteTransform.localScale = new Vector3(1, 1, 1);
        }
        else if (movement.x < 0)
        {
            spriteTransform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKeyDown(KeyCode.P) && !atacando)
        {
            Atacar();
        }

    }

    public void SumarPuntos(float puntos)
    {
        puntosActuales += puntos;

        puntosPersonaje.fillAmount = puntosActuales / puntosMaximos;
    }
    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * speed;
    }
}