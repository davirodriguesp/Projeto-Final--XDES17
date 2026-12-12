using UnityEngine;

// Portal que transforma o Player. Coloque um para entrar no foguete (targetMode = Rocket)
// e outro no fim do trecho para voltar (targetMode = Player).
[RequireComponent(typeof(Collider2D))]
public class ModePortal : MonoBehaviour
{
    [SerializeField] private PlayerMode targetMode = PlayerMode.Rocket;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Rigidbody2D rb = collision.attachedRigidbody;
        if (rb == null || !rb.CompareTag("Player")) return;

        Player player = rb.GetComponent<Player>();
        if (player != null)
        {
            // SetMode ignora se já estiver nesse modo, então os 2 colliders do Player não causam problema
            player.SetMode(targetMode);
        }
    }
}