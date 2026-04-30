using UnityEngine;
using UnityEngine.UI;

public class MPlayer_PM : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;
    public float rotationSpeed = 10f;

    [Header("Límites de Movimiento")]
    public bool usarLimites = true;
    public float limiteXMin = -10f;
    public float limiteXMax = 10f;
    public float limiteZMin = -10f;
    public float limiteZMax = 10f;

    [Header("Vida")]
    public int Vida = 7;
    public bool vivo = true;

    [Header("Ataque")]
    public int danio = 1;
    public GameObject HitBox;

    [Header("UI")]
    public Image puntosPersonaje;
    public float puntosActuales = 0f;
    public float puntosMaximos = 100f;

    [Header("Referencias")]
    public Transform spriteTransform;

    [Header("Cámara")]
    public Transform cameraTransform;
    public Vector3 cameraOffset = new Vector3(0f, 10f, -6f);
    public float cameraSmoothSpeed = 5f;
    public bool cameraLookAtPlayer = false;

    private bool atacando = false;
    private Rigidbody rb;
    private Vector3 movement;
    private Animator animator;
    private Collider hitboxCollider;
    private Renderer hitboxRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (HitBox != null)
        {
            hitboxCollider = HitBox.GetComponent<Collider>();
            hitboxRenderer = HitBox.GetComponent<Renderer>();
            hitboxCollider.enabled = false;
            hitboxRenderer.enabled = false;
        }

        if (puntosPersonaje != null)
            puntosPersonaje.fillAmount = 0f;

        // ── Búsqueda de cámara ──
        if (cameraTransform == null)
        {
            UnityEngine.Camera cam = UnityEngine.Object.FindFirstObjectByType<UnityEngine.Camera>();
            if (cam != null) cameraTransform = cam.transform;
        }
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movement = new Vector3(horizontal, 0f, vertical).normalized;

        if (animator != null)
            animator.SetBool("isRunning", movement != Vector3.zero);

        if (movement != Vector3.zero && spriteTransform != null)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            spriteTransform.rotation = Quaternion.Slerp(
                spriteTransform.rotation,
                targetRotation,
                Time.deltaTime * rotationSpeed
            );
        }

        if (Input.GetKeyDown(KeyCode.P) && !atacando)
            Atacar();
    }

    void FixedUpdate()
    {
        Vector3 newVelocity = movement * speed;
        newVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = newVelocity;

        // ── Límites ──
        if (usarLimites)
        {
            Vector3 pos = rb.position;
            pos.x = Mathf.Clamp(pos.x, limiteXMin, limiteXMax);
            pos.z = Mathf.Clamp(pos.z, limiteZMin, limiteZMax);
            rb.MovePosition(pos);
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 desiredPosition = transform.position + cameraOffset;

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPosition,
            Time.deltaTime * cameraSmoothSpeed
        );

        if (cameraLookAtPlayer)
            cameraTransform.LookAt(transform);
    }

    // ──────────────────────────────────────────
    //  ATAQUE
    // ──────────────────────────────────────────

    void Atacar()
    {
        atacando = true;
        if (hitboxCollider != null) hitboxCollider.enabled = true;
        if (hitboxRenderer != null) hitboxRenderer.enabled = true;
        Invoke(nameof(DesactivarAtaque), 0.2f);
    }

    void DesactivarAtaque()
    {
        if (hitboxCollider != null) hitboxCollider.enabled = false;
        if (hitboxRenderer != null) hitboxRenderer.enabled = false;
        atacando = false;
    }

    // ──────────────────────────────────────────
    //  VIDA Y PUNTOS
    // ──────────────────────────────────────────

    public void QuitaVida(int menosVida)
    {
        if (!vivo) return;
        Vida -= menosVida;
        if (Vida <= 0)
        {
            vivo = false;
            Debug.Log("Jugador muere");
            gameObject.SetActive(false);
        }
    }

    public void SumarPuntos(float puntos)
    {
        puntosActuales += puntos;
        if (puntosPersonaje != null)
            puntosPersonaje.fillAmount = puntosActuales / puntosMaximos;
    }

    // ──────────────────────────────────────────
    //  TRIGGERS
    // ──────────────────────────────────────────

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Punto"))
        {
            SumarPuntos(1f);
            Destroy(other.gameObject);
        }
    }
}