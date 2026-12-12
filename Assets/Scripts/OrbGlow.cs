using UnityEngine;

// Faz o brilho (halo) da orbe pulsar: a transparência e o tamanho sobem e descem suavemente.
public class OrbGlow : MonoBehaviour
{
    [Header("Referência")]
    [SerializeField] private SpriteRenderer halo;

    [Header("Pulso")]
    // Quão rápido pisca (maior = mais rápido)
    [SerializeField] private float speed = 3f;
    [Range(0f, 1f)] [SerializeField] private float minAlpha = 0.35f;
    [Range(0f, 1f)] [SerializeField] private float maxAlpha = 1f;
    [SerializeField] private float minScale = 0.9f;
    [SerializeField] private float maxScale = 1.15f;

    [Header("Variação")]
    // Cada orbe começa numa fase diferente, para várias orbes não piscarem todas juntas
    [SerializeField] private bool randomPhase = true;

    private Vector3 haloBaseScale = Vector3.one;
    private float phase;

    private void Awake()
    {
        if (halo == null) return;
        haloBaseScale = halo.transform.localScale;
        if (randomPhase) phase = Random.value * Mathf.PI * 2f;
    }

    private void Update()
    {
        if (halo == null) return;

        // t vai de 0 a 1 e volta, suavemente
        float t = (Mathf.Sin(Time.time * speed + phase) + 1f) * 0.5f;

        Color c = halo.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        halo.color = c;

        halo.transform.localScale = haloBaseScale * Mathf.Lerp(minScale, maxScale, t);
    }
}