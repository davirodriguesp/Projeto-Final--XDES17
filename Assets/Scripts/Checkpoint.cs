using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    // Trava booleana para garantir que o mesmo checkpoint não seja ativado múltiplas vezes
    private bool ativado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica a tag "Player" tanto no próprio Collider quanto no Rigidbody2D pai (caso seja um collider filho)
        bool isPlayer = collision.CompareTag("Player") ||
                        (collision.attachedRigidbody != null && collision.attachedRigidbody.CompareTag("Player"));

        // Executa apenas na primeira vez que o Player passa pelo checkpoint
        if (!ativado && isPlayer)
        {
            ativado = true;

            // Grava a posição deste checkpoint nas variáveis estáticas do Player
            // para persistir após o recarregamento da cena em caso de morte
            Player.lastCheckpoint = transform.position;
            Player.hasCheckpoint = true;

            // NOVO: grava também o modo (player/foguete) em que o Player estava ao passar aqui
            Player player = collision.attachedRigidbody != null
                ? collision.attachedRigidbody.GetComponent<Player>()
                : collision.GetComponent<Player>();
            Player.lastCheckpointMode = player != null ? player.CurrentMode : PlayerMode.Player;

            // Feedback visual: altera a cor do sprite do checkpoint para verde indicando ativação
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = Color.green;
            }
        }
    }
}