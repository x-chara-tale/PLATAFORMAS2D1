using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    
    public Transform player;
    public Animator animator;

    
    public int vida = 3;
    public float speed = 2f;
    public float radioDeteccion = 5f;
    public float fuerzaRebote = 5f;

    private Rigidbody2D rb;
    private bool sufriendo;
    private bool muerto;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (muerto || player == null) return;

        
        Player playerScript = player.GetComponent<Player>();
        if (playerScript != null && playerScript.muerto) 
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("enMovimiento", false);
            return; 
        }

        if (sufriendo) return; 

        float distancia = Vector2.Distance(transform.position, player.position);

        if (distancia < radioDeteccion)
        {
            
            float direccionX = player.position.x - transform.position.x;

            rb.linearVelocity = new Vector2(direccionX > 0 ? speed : -speed, rb.linearVelocity.y);
            transform.localScale = new Vector3(direccionX > 0 ? 1 : -1, 1, 1);

            animator.SetBool("enMovimiento", true);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("enMovimiento", false);
        }
    }


    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (muerto) return;

        
        if (collision.CompareTag("Player"))
        {
            Player playerScript = collision.GetComponent<Player>();
            if (playerScript != null)
            {
                Vector2 direccion = new Vector2(collision.transform.position.x - transform.position.x, 0);
                playerScript.RecibiendoDolor(direccion, 1); 
            }
        }

        
        if (collision.CompareTag("Espada"))
        {
            float direccionX = transform.position.x - collision.transform.position.x;
            direccionX = Mathf.Sign(direccionX);

            Vector2 direccion = new Vector2(direccionX, 0); 
            RecibiendoDolor(direccion, 1); 
        }
    }

    
    public void RecibiendoDolor(Vector2 direccion, int cantDolor)
    {
        if (sufriendo || muerto) return;

        sufriendo = true;
        vida -= cantDolor;

        if (vida <= 0)
        {
            Morir();
            return;
        }

        
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direccion.normalized * fuerzaRebote, ForceMode2D.Impulse);

        StartCoroutine(Invulnerabilidad());
    }

    IEnumerator Invulnerabilidad()
    {
        yield return new WaitForSeconds(0.4f); 
        sufriendo = false;
        rb.linearVelocity = Vector2.zero;
    }

    
    void Morir()
    {
        muerto = true;
        sufriendo = true;
        rb.linearVelocity = Vector2.zero;

        animator.SetBool("enMovimiento", false);
        animator.SetBool("Muerto", true);

        
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }

        
        StartCoroutine(DestruirDespuesAnimacion());
    }

    IEnumerator DestruirDespuesAnimacion()
    {
        
        AnimatorStateInfo estado = animator.GetCurrentAnimatorStateInfo(0);
        float duracion = estado.length;

        yield return new WaitForSeconds(duracion);
        Destroy(gameObject);
    }
}



