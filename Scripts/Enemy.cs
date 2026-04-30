using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform jugador;
    public Transform spriteTransform;

    public float speed = 5f;
    public int danio = 1;
    public int vida = 3;

    public float radioDetection = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool muerto = false;

    private Animator animator;

    // 🔹 NUEVAS VARIABLES
    private float timer = 0f;
    private bool puedeMoverse = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (jugador == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null) jugador = obj.transform;
        }
    }

    void Update()
    {
        if (muerto || jugador == null) return;

           timer += Time.deltaTime;

        if (puedeMoverse && timer >= 10f)
        {
            puedeMoverse = false;
            timer = 0f;
        }
        else if (!puedeMoverse && timer >= 5f)
        {
            puedeMoverse = true;
            timer = 0f;
        }

        float distancia = Vector2.Distance(transform.position, jugador.position);

        if (distancia < radioDetection && puedeMoverse)
        {
            movement = (jugador.position - transform.position).normalized;
        }
        else
        {
            movement = Vector2.zero;
        }

        animator.SetBool("isRunning", movement != Vector2.zero);

        if (movement.x > 0)
        {
            spriteTransform.localScale = new Vector3(1, 1, 1);
        }
        else if (movement.x < 0)
        {
            spriteTransform.localScale = new Vector3(-1, 1, 1);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }

    public void RecibirDanio(int danio)
    {
        if (muerto) return;

        vida -= danio;

        if (vida <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        muerto = true;
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            MovementPlayer player = collision.gameObject.GetComponent<MovementPlayer>();

            if (player != null && player.vivo)
            {
                player.QuitaVida(danio);
            }
        }
    }
}