using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Orbe amarela: enquanto o Player estiver DENTRO do trigger, um clique novo faz um pulo no ar.
// Se o clique não vier, a orbe passa batida (não faz nada sozinha, diferente do JumpPad).
[RequireComponent(typeof(Collider2D))]
public class JumpOrb : MonoBehaviour
{
    [Header("Pulo")]
    // Velocidade vertical aplicada ao ativar. Use o mesmo valor do jumpSpeed do Player para um pulo "igual"
    [SerializeField] private float boostSpeed = 13f;

    [Header("Feedback visual")]
    [SerializeField] private float pulseScale = 1.4f;
    [SerializeField] private float pulseTime = 0.15f;

    public float BoostSpeed => boostSpeed;

    // O Player tem mais de um collider (corpo + pés), então contamos quantos estão dentro:
    // só avisamos "entrou" no primeiro e "saiu" quando o último sair.
    private readonly HashSet<Collider2D> touching = new HashSet<Collider2D>();
    private Player player;
    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null || !rb.CompareTag("Player")) return;

        if (touching.Count == 0)
        {
            player = rb.GetComponent<Player>();
            if (player != null) player.EnterOrb(this);
        }
        touching.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!touching.Remove(other)) return;

        if (touching.Count == 0 && player != null)
        {
            player.ExitOrb(this);
            player = null;
        }
    }

    private void OnDisable()
    {
        if (player != null) player.ExitOrb(this);
        touching.Clear();
        player = null;
        transform.localScale = baseScale;
    }

    // Chamado pelo Player quando a orbe é usada
    public void Activate()
    {
        StopAllCoroutines();
        StartCoroutine(Pulse());
    }

    private IEnumerator Pulse()
    {
        float t = 0f;
        while (t < pulseTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Sin(Mathf.Clamp01(t / pulseTime) * Mathf.PI); // sobe e volta
            transform.localScale = baseScale * Mathf.Lerp(1f, pulseScale, k);
            yield return null;
        }
        transform.localScale = baseScale;
    }
}