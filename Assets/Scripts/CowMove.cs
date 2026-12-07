using UnityEngine;


public class CowMove : MonoBehaviour
{
    public Transform jugador;
    public Transform puntoInicio;
    
    public float velocidad = 4f;
    public float rangoDeteccion = 12f;
    public float distanciaMinima = 2f;

    void LateUpdate()
    {
        Vector3 direccionJugador = jugador.position - transform.position;
        direccionJugador.y = 0; 
        float distancia = direccionJugador.magnitude;

        // Si el jugador entra en el rango de detección, lo persigue
        if (distancia < rangoDeteccion)
        {
            transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));

            if (distancia > distanciaMinima)
            {
                Vector3 movimiento = direccionJugador.normalized * (velocidad * Time.deltaTime);
                transform.position += movimiento;
            }
        }
        // Si el jugador se aleja, el NPC vuelve a su puesto de guardia
        else if (puntoInicio)
        {
            Vector3 direccionCasa = puntoInicio.position - transform.position;
            direccionCasa.y = 0;

            if (direccionCasa.magnitude > 0.5f)
            {
                transform.LookAt(new Vector3(puntoInicio.position.x, transform.position.y, puntoInicio.position.z));
                transform.position += direccionCasa.normalized * (velocidad * 0.6f * Time.deltaTime);
            }
        }
    }
}
