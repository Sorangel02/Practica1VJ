
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Metafinal : MonoBehaviour
{
    public GameObject mensajeFinal;
    public GameObject mensajeGemasFaltantes;

    public bool cambiarNivel = false;
    public string siguienteEscena = "ReinoDeLasSombras";

    public float tiempoEspera = 3f;
    private bool nivelCompletado = false;

    private void Start()
    {
        mensajeFinal.SetActive(false);

        if (mensajeGemasFaltantes != null)
        {
            mensajeGemasFaltantes.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Jugador")
        {
            if (nivelCompletado)
                return;

            PlayerController jugador =
                collision.GetComponent<PlayerController>();

            if (jugador == null)
                return;

            if (jugador.GemaLegendariaRecogida)
            {
                nivelCompletado = true;

                if (mensajeGemasFaltantes != null)
                {
                    mensajeGemasFaltantes.SetActive(false);
                }

                mensajeFinal.SetActive(true);

                if (cambiarNivel)
                {
                    StartCoroutine(CambiarEscena());
                }
                else
                {
                    Debug.Log("¡Juego completado!");
                }
            }
            else
            {
                if (mensajeGemasFaltantes != null)
                {
                    mensajeGemasFaltantes.SetActive(true);
                }
            }
        }
    }

    private IEnumerator CambiarEscena()
    {
        yield return new WaitForSeconds(tiempoEspera);

        SceneManager.LoadScene(siguienteEscena);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Jugador")
        {
            if (mensajeGemasFaltantes != null)
            {
                mensajeGemasFaltantes.SetActive(false);
            }
        }
    }
}
