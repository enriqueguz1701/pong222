using TMPro;
using UnityEngine;

public class PelotaControl : MonoBehaviour
{
    [SerializeField] float impulso;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] int puntosJugador1, puntosJugador2;
    [SerializeField] TMP_Text textoJ1, textoJ2;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] sonidos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Lanzar();
        textoJ1.text = puntosJugador1.ToString();
        textoJ2.text = puntosJugador2.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Lanzar()
    {
        transform.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        Vector2 direccionLanzamiento = new Vector2();
        int x = Random.Range(0, 2);
        if (x == 0)
        {
            direccionLanzamiento.x = 1;
        }
        else
        {
            direccionLanzamiento.x = -1;
        }
        int y = Random.Range(0, 2);
        if (y == 0)
        {
            direccionLanzamiento.y = 1;
        }
        else
        {
            direccionLanzamiento.y = -1;
        }
        rb.AddForce(direccionLanzamiento * impulso);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.clip = sonidos[0];
        audioSource.Play();
        if(collision.transform.tag == "BordeDerecha")
        {
            audioSource.clip = sonidos[1];
            audioSource.Play();
            puntosJugador1++;
            textoJ1.text = puntosJugador1.ToString();
            Lanzar();
        }
        else if(collision.transform.tag == "BordeIzquierda")
        {
            audioSource.clip = sonidos[1];
            audioSource.Play();
            puntosJugador2++;
            textoJ2.text = puntosJugador2.ToString();   
            Lanzar();
        }
    }
}
