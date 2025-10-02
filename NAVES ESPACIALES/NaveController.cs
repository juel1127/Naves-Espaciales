using UnityEngine;

public class NaveController : MonoBehaviour
{
    // --- Variables de MOVIMIENTO ---
    [Header("Movimiento")]
    public float velocidadAvance = 10f; // Velocidad de propulsión hacia adelante
    public float velocidadGiro = 100f;  // Velocidad de rotación
    public float velocidadLateral = 5f; // Velocidad para moverse lateralmente (strafe)

    // --- Variables de DISPARO ---
    [Header("Disparo")]
    public GameObject prefabProyectil;    // ¡Arrastra tu Prefab de bala aquí en el Inspector!
    public Transform puntoDisparo;        // Posición desde donde saldrá el disparo
    public float cadenciaDisparo = 0.5f;  // Tiempo de espera entre disparos (segundos)
    private float tiempoSiguienteDisparo; // Control de tiempo para la cadencia

    // El método Update se llama en cada frame
    void Update()
    {
        ManejarMovimiento();
        ManejarDisparo();
    }

    // --- FUNCIÓN DE MOVIMIENTO ---
    void ManejarMovimiento()
    {
        // Obtener la entrada de las teclas de Unity (por defecto WASD o flechas)
        float giro = Input.GetAxis("Horizontal") * Time.deltaTime * velocidadGiro;
        float avance = Input.GetAxis("Vertical") * Time.deltaTime * velocidadAvance;
        
        // Movimiento lateral (strafe) con las teclas Q y E
        float lateral = 0f;
        if (Input.GetKey(KeyCode.Q))
        {
            lateral = -velocidadLateral * Time.deltaTime; // Mover a la izquierda
        }
        else if (Input.GetKey(KeyCode.E))
        {
            lateral = velocidadLateral * Time.deltaTime;  // Mover a la derecha
        }

        // 1. ROTACIÓN: Rota el objeto en su eje Y (cabeceo)
        transform.Rotate(Vector3.up, giro);

        // 2. TRASLACIÓN (Avance y Retroceso): Mueve la nave hacia su 'adelante' local (eje Z)
        transform.Translate(Vector3.forward * avance);
        
        // 3. TRASLACIÓN (Lateral): Mueve la nave hacia su 'derecha' local (eje X)
        transform.Translate(Vector3.right * lateral);
    }
    
    // --- FUNCIÓN DE DISPARO ---
    void ManejarDisparo()
    {
        // 'Fire1' es por defecto el botón izquierdo del ratón o Control izquierdo
        // Y verifica si ha pasado el tiempo de la cadencia
        if (Input.GetButton("Fire1") && Time.time > tiempoSiguienteDisparo)
        {
            // Actualiza el tiempo para el próximo disparo
            tiempoSiguienteDisparo = Time.time + cadenciaDisparo;

            // Llama a la función para crear el proyectil
            Disparar();
        }
    }

    // --- FUNCIÓN DE INSTANCIACIÓN DEL PROYECTIL ---
    void Disparar()
    {
        // 1. Instanciar (crear) el Prefab de la bala
        // Se crea en la posición y rotación del 'puntoDisparo'
        GameObject bala = Instantiate(
            prefabProyectil, 
            puntoDisparo.position, 
            puntoDisparo.rotation
        );

        // Opcional: Si la bala tiene un Rigidbody, puedes aplicarle una fuerza
        Rigidbody rb = bala.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Vector3.forward es la dirección hacia adelante de la bala instanciada
            rb.velocity = bala.transform.forward * 40f; // 40f es la velocidad de la bala
        }

        // Opcional: Destruir la bala después de un tiempo para no llenar la escena
        Destroy(bala, 5f); // Destruir la bala después de 5 segundos
    }
}