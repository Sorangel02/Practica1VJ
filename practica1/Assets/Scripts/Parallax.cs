
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform camara;
    public float efectoParallax = 0.5f;

    private Vector3 posicionInicial;
    private Vector3 posicionInicialCamara;

    void Start()
    {
        posicionInicial = transform.position;
        posicionInicialCamara = camara.position;
    }

    void LateUpdate()
    {
        Vector3 desplazamiento =
            camara.position - posicionInicialCamara;

        transform.position = new Vector3(
            posicionInicial.x + desplazamiento.x * efectoParallax,
            posicionInicial.y + desplazamiento.y * efectoParallax,
            posicionInicial.z
        );
    }
}
