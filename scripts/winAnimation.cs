using UnityEngine;

public class PulseAndRotateImage : MonoBehaviour
{
    public RectTransform imageTransform; // La imagen que deseas animar
    public float growDuration = 1f; // Duración para que la imagen crezca desde escala pequeña
    public float pulseSpeed = 2f; // Velocidad de la animación de agrandar y achicar
    public float scaleAmount = 0.2f; // Cantidad de escalado adicional para la animación de pulsación
    public float rotationSpeed = 50f; // Velocidad de rotación (grados por segundo)

    private Vector3 targetScale; // Escala objetivo (escala inicial del objeto)
    private float growTimer = 0f; // Temporizador para el crecimiento inicial
    private bool isGrowing = true; // Indica si está en el proceso de crecimiento inicial

    private void Start()
    {
        if (imageTransform == null)
        {
            Debug.LogError("La referencia a la imagen no está asignada.");
            return;
        }

        // Guardar la escala inicial como la escala objetivo
        targetScale = imageTransform.localScale;

        // Inicialmente, poner la escala en un tamaño pequeño (por ejemplo, 0.1 veces la original)
        imageTransform.localScale = targetScale * 0.1f;
    }

    private void Update()
    {
        if (isGrowing)
        {
            // Incrementar el temporizador
            growTimer += Time.deltaTime;

            // Interpolar la escala desde pequeña hasta la escala objetivo
            imageTransform.localScale = Vector3.Lerp(targetScale * 0.1f, targetScale, growTimer / growDuration);

            // Verificar si ha terminado el crecimiento
            if (growTimer >= growDuration)
            {
                isGrowing = false; // Detener el crecimiento inicial
            }
        }
        else
        {
            // Animación de pulsación (agrandar y achicar)
            float scale = 1 + Mathf.Sin(Time.time * pulseSpeed) * scaleAmount;
            imageTransform.localScale = targetScale * scale;

            // Animación de rotación
            imageTransform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }
}
