using UnityEngine;

public class JumpPad : MonoBehaviour
{
    // Força vertical do impulso automático (configurável no Inspector para criar pads mais fracos ou mais altos)
    [SerializeField] private float jumpForce = 12f;

    // Disparado automaticamente quando um objeto entra na área do Trigger do JumpPad
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Usa attachedRigidbody para garantir que pegamos o Rigidbody2D principal do Player,
        // mesmo que a colisão tenha ocorrido com um Collider filho (como o hitbox dos pés)
        Rigidbody2D rb = collision.attachedRigidbody;

        // Confirma que o objeto possui Rigidbody2D e pertence ao Player
        if (rb != null && rb.CompareTag("Player"))
        {
            // Preserva a velocidade horizontal atual da corrida (rb.linearVelocity.x)
            // e substitui apenas a velocidade vertical pelo impulso do JumpPad
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}