using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    public float velocidad = 6f;
    public float fuerzaSalto = 7f;
    public float fuerzaRebote = 7f;
    public float longitudRED = 1.66f;
    public LayerMask suelo;
    public int vida = 3;
    public bool muerto;

    public Rigidbody2D rb;
    public Animator animator;

    private bool ensuelo;
    private bool Sufrimiento;
    private bool atacando;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!muerto)
        {
            if (!atacando)
            {
                Movimiento();
                RevisarSuelo();

                if (ensuelo && Input.GetKeyDown(KeyCode.Space) && !Sufrimiento)
                {
                    Saltar();
                }
            }

            if (Input.GetKeyDown(KeyCode.J) && !atacando && ensuelo)
            {
                Atacando();
            }
        }

        Animacion();
    }

    void Movimiento()
    {
        float VelocidadX = Input.GetAxis("Horizontal") * velocidad;
        animator.SetFloat("Movement", Mathf.Abs(VelocidadX));

        if (VelocidadX < 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (VelocidadX > 0)
            transform.localScale = new Vector3(1, 1, 1);

        Vector3 posicion = transform.position;
        transform.position = new Vector3(
            posicion.x + VelocidadX * Time.deltaTime,
            posicion.y,
            posicion.z
        );
    }

    void RevisarSuelo()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            longitudRED,
            suelo
        );

        ensuelo = hit.collider != null;
    }

    void Saltar()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        rb.AddForce(new Vector2(0f, fuerzaSalto), ForceMode2D.Impulse);
    }

    void Animacion()
    {
        animator.SetBool("ensuelo", ensuelo);
        animator.SetBool("Dolor", Sufrimiento);
        animator.SetBool("Ataque", atacando);
        animator.SetBool("Muerto", muerto);
    }

    public void RecibiendoDolor(Vector2 direccion, int cantDolor)
    {
        if (!Sufrimiento && !muerto)
        {
            Sufrimiento = true;
            vida -= cantDolor;

            if (vida <= 0)
            {
                muerto = true;
                rb.linearVelocity = Vector2.zero;

                if (GameManager.instance != null)
                {
                    GameManager.instance.GameOver();
                }
            }

            rb.linearVelocity = Vector2.zero;
            Vector2 rebote = new Vector2(direccion.x, 1).normalized;
            rb.AddForce(rebote * fuerzaRebote, ForceMode2D.Impulse);

            StartCoroutine(DetenerDolor());
        }
    }

    private IEnumerator DetenerDolor()
    {
        yield return new WaitForSeconds(0.4f);
        Sufrimiento = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void Atacando()
    {
        atacando = true;
    }

    public void NOAtacando()
    {
        atacando = false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + Vector3.down * longitudRED
        );
    }
}
