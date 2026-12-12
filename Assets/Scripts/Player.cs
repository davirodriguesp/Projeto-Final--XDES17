using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using GameConfig;

// Formas que o Player pode assumir ao passar por um ModePortal
public enum PlayerMode { Player, Rocket }

public class Player : MonoBehaviour
{
    [Header("Configuração de Dificuldade")]
    // Grupo de obstáculos/mecânicas extras que só são ativados no modo Challenge
    [SerializeField] private GameObject HardModeBlocks;

    [Header("Movimentação e Física (Player)")]
    // Velocidade horizontal constante da corrida automática
    [SerializeField] private float speed;
    // Impulso vertical aplicado no momento do pulo
    [SerializeField] private float jumpSpeed;
    // Multiplicador de gravidade durante a queda (deixa o pulo mais ágil e menos "flutuante")
    [SerializeField] private float fallGravityMultiplier;

    [Header("Detecção de Chão (Ground Check)")]
    // Ponto posicionado na base/pés do personagem para verificar contato com o solo
    [SerializeField] private Transform playerFeet;
    // Máscara de camada (Layer) que define quais objetos contam como chão/cenário
    [SerializeField] private LayerMask groundLayer;
    // Tamanho da caixa invisível usada para detectar o chão abaixo dos pés
    [SerializeField] private Vector2 groundCheckBox = new Vector2(0.5f, 0.1f);

    [Header("Foguete")]
    // Aceleração para CIMA enquanto o botão de pulo está segurado
    [SerializeField] private float rocketThrust = 45f;
    // Aceleração para BAIXO quando o botão é solto
    [SerializeField] private float rocketFall = 35f;
    // Limite de velocidade vertical (sobe e desce), evita o foguete "disparar"
    [SerializeField] private float rocketMaxSpeed = 9f;
    // Máximo de inclinação visual (graus) e velocidade com que o sprite gira
    [SerializeField] private float rocketMaxTilt = 40f;
    [SerializeField] private float rocketTiltSpeed = 360f;

    [Header("Orbes de Pulo")]
    // Quanto tempo (s) um clique feito um pouquinho ANTES de tocar a orbe ainda vale
    [SerializeField] private float orbInputBuffer = 0.1f;
    // false = precisa de um clique novo. 
    [SerializeField] private bool orbAcceptsHeldInput = false;

    [Header("Visuais por modo (opcional)")]
    // Filhos do Player. Se deixar vazio, o visual não troca (a lógica funciona igual)
    [SerializeField] private GameObject playerVisual;
    [SerializeField] private GameObject rocketVisual;
    // Arraste aqui o filho "Sprite" do Player foguete. SÓ ele inclina; o collider fica parado
    // (se o collider girar junto, a quina entra no chão e o foguete treme)
    [SerializeField] private Transform rocketSprite;

    [Header("Player montado no foguete")]
    // true = o jogador continua visível, pequeno, em cima do foguete
    [SerializeField] private bool showPlayerInRocket = true;
    // Posição do player em relação ao foguete (em unidades do foguete). 
    [SerializeField] private Vector2 riderOffset = new Vector2(0f, 0.35f);
    // Tamanho do player enquanto está no foguete (1 = tamanho normal)
    [SerializeField] private float riderScale = 0.6f;

    [Header("Collider por modo (opcional)")]
    // Arraste aqui o filho "Collider" do player. Ele é desligado no foguete, que usa só o collider dele
    [SerializeField] private GameObject playerCollider;

    // Referências internas dos componentes do Player
    private PlayerInput _playerInput;
    private Rigidbody2D _rb;
    private Animator animator;

    // Variáveis auxiliares de controle de física e input
    private float defaultGravity;
    private bool isGrounded;
    private bool jump;
    private bool isDead;

    // Estado do modo atual e da orbe em que o Player está encostado
    private PlayerMode mode = PlayerMode.Player;
    private JumpOrb currentOrb;
    private float jumpBuffer;

    // Contato com chão/teto detectado pelas colisões (usado pelo foguete)
    private bool touchFloor;
    private bool touchCeiling;

    // Transform original do player (para restaurar ao voltar do foguete)
    private Vector3 playerBasePos;
    private Quaternion playerBaseRot;
    private Vector3 playerBaseScale = Vector3.one;

    // Variáveis estáticas (static): mantêm seus valores na memória mesmo quando a cena é recarregada,
    // permitindo que o Player renasça na posição do último checkpoint alcançado
    public static Vector2 lastCheckpoint;
    public static bool hasCheckpoint = false;
    // O modo também precisa ser lembrado, senão o Player renasce de player no meio do trecho de foguete
    public static PlayerMode lastCheckpointMode = PlayerMode.Player;

    public PlayerMode CurrentMode => mode;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        _playerInput = GetComponent<PlayerInput>();

        // Guarda a escala de gravidade original configurada no Rigidbody2D
        defaultGravity = _rb.gravityScale;

        // Guarda o transform original do player para restaurar quando sair do foguete
        if (playerVisual != null)
        {
            Transform c = playerVisual.transform;
            playerBasePos = c.localPosition;
            playerBaseRot = c.localRotation;
            playerBaseScale = c.localScale;
        }
    }

    private void Start()
    {
        // Se o jogador já ativou algum checkpoint nesta fase, reposiciona o Player nele ao reiniciar
        if (hasCheckpoint)
        {
            transform.position = lastCheckpoint;
            mode = lastCheckpointMode;
        }
        ApplyMode();

        // Lê a dificuldade escolhida no menu (GameConfig) e ajusta os elementos da fase
        switch (GameMode.difMode)
        {
            case Dificuldade.Challenge:
                if (HardModeBlocks != null) HardModeBlocks.SetActive(true);
                break;

            case Dificuldade.Normal:
                break;

            case Dificuldade.Tutorial:
                break;
        }
    }

    void Update()
    {
        // Lê continuamente no Update se o botão de pulo está pressionado (IsPressed).
        // Isso permite o "pulo contínuo" ao segurar a tecla
        InputAction jumpAction = _playerInput.actions["Jump"];
        jump = jumpAction.IsPressed();

        // Guarda o clique "novo" (só no frame em que apertou) para as orbes
        if (jumpAction.WasPressedThisFrame())
        {
            jumpBuffer = orbInputBuffer;
        }

        UpdateRocketTilt();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        // 1. Verificação de Chão
        isGrounded = Physics2D.OverlapBox(playerFeet.position, groundCheckBox, 0f, groundLayer);
        SetGroundedAnim(isGrounded && mode == PlayerMode.Player);

        // 2. Orbe: se está encostado numa e deu um clique novo (ou recente), pula no ar
        if (currentOrb != null && (jumpBuffer > 0f || (orbAcceptsHeldInput && jump)))
        {
            UseOrb();
        }

        // 3. Física específica de cada modo
        if (mode == PlayerMode.Player) PlayerStep();
        else RocketStep();

        // As colisões do próximo passo vão preencher de novo
        touchFloor = false;
        touchCeiling = false;

        // 4. Movimento Horizontal: mantém a velocidade para frente constante a cada ciclo de física
        _rb.linearVelocity = new Vector2(speed, _rb.linearVelocity.y);

        // O buffer do clique vai "esvaziando" a cada passo de física
        if (jumpBuffer > 0f) jumpBuffer -= Time.fixedDeltaTime;
    }

    // ---------- MODO PLAYER ----------
    private void PlayerStep()
    {
        // Só pula se o botão estiver pressionado, estiver no chão
        // e não estiver já subindo (linearVelocity.y <= 0.1f evita pulos duplos acidentais)
        if (jump && isGrounded && _rb.linearVelocity.y <= 0.1f)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpSpeed);
        }

        // Gravidade Dinâmica: caindo => gravidade maior
        _rb.gravityScale = _rb.linearVelocity.y < 0
            ? defaultGravity * fallGravityMultiplier
            : defaultGravity;
    }

    // ---------- MODO FOGUETE ----------
    private void RocketStep()
    {
        // Gravidade do Rigidbody fica em 0 neste modo: controlamos a aceleração na mão
        // (assim é fácil de ajustar no Inspector sem mexer na gravidade do player)
        float accel = jump ? rocketThrust : -rocketFall;
        float vy = Mathf.Clamp(_rb.linearVelocity.y + accel * Time.fixedDeltaTime,
                               -rocketMaxSpeed, rocketMaxSpeed);

        // Encostado no chão: não deixa acumular velocidade para baixo (senão o foguete fica
        // "esfregando" e inclinado). Mesma ideia no teto. Soltar/segurar o botão sai normalmente.
        if (touchFloor && vy < 0f) vy = 0f;
        if (touchCeiling && vy > 0f) vy = 0f;

        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, vy);
    }

    // Chamado pelo ModePortal
    public void SetMode(PlayerMode newMode)
    {
        if (newMode == mode) return;
        mode = newMode;
        ApplyMode();
    }

    private void ApplyMode()
    {
        bool isPlayer = mode == PlayerMode.Player;

        _rb.gravityScale = isPlayer ? defaultGravity : 0f;

        if (playerVisual != null)
        {
            // No foguete o player continua visível se showPlayerInRocket estiver ligado
            playerVisual.SetActive(isPlayer || showPlayerInRocket);

            if (isPlayer)
            {
                // Volta ao tamanho/posição normais
                Transform c = playerVisual.transform;
                c.localPosition = playerBasePos;
                c.localRotation = playerBaseRot;
                c.localScale = playerBaseScale;
            }
        }
        // O player só tem collider no modo player; no foguete vale o collider do foguete
        if (playerCollider != null) playerCollider.SetActive(isPlayer);

        if (rocketVisual != null)
        {
            rocketVisual.SetActive(!isPlayer);
            rocketVisual.transform.localRotation = Quaternion.identity;
            if (rocketSprite != null) rocketSprite.localRotation = Quaternion.identity;
        }

        // Ao entrar no foguete, limita a velocidade vertical que veio do pulo
        if (!isPlayer)
        {
            float vy = Mathf.Clamp(_rb.linearVelocity.y, -rocketMaxSpeed, rocketMaxSpeed);
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, vy);
        }
    }

    // Inclina o sprite do foguete conforme sobe/desce (só visual)
    private void UpdateRocketTilt()
    {
        if (mode != PlayerMode.Rocket || rocketVisual == null) return;

        float target = Mathf.Clamp(
            Mathf.Atan2(_rb.linearVelocity.y, Mathf.Max(speed, 0.01f)) * Mathf.Rad2Deg,
            -rocketMaxTilt, rocketMaxTilt);

        // Se rocketSprite estiver vazio, cai no comportamento antigo (gira o objeto todo)
        Transform tilt = rocketSprite != null ? rocketSprite : rocketVisual.transform;

        float current = tilt.localEulerAngles.z;
        float next = Mathf.MoveTowardsAngle(current, target, rocketTiltSpeed * Time.deltaTime);
        tilt.localRotation = Quaternion.Euler(0f, 0f, next);
    }

    // Roda depois de animações e do Update: prende o player em cima do foguete e o inclina junto
    private void LateUpdate()
    {
        if (mode != PlayerMode.Rocket || !showPlayerInRocket || playerVisual == null || rocketVisual == null) return;

        Transform c = playerVisual.transform;
        Transform r = rocketVisual.transform;

        if (rocketSprite == null)
        {
            // Comportamento antigo: o objeto todo gira, o player vai junto.
            c.position = r.TransformPoint(riderOffset);
            c.rotation = r.rotation;
        }
        else
        {
            // O objeto não gira; só o sprite. O player fica na mesma posição de antes (sem inclinação)
            // e é girado em volta do centro do sprite do foguete, acompanhando a inclinação dele
            Vector3 pivot = rocketSprite.position;
            Vector3 flatPos = r.TransformPoint(riderOffset);
            Quaternion tilt = rocketSprite.rotation * Quaternion.Inverse(r.rotation);

            c.position = pivot + tilt * (flatPos - pivot);
            c.rotation = rocketSprite.rotation;
        }
        c.localScale = playerBaseScale * riderScale;
    }

    // ---------- ORBES ----------
    public void EnterOrb(JumpOrb orb) { currentOrb = orb; }

    public void ExitOrb(JumpOrb orb)
    {
        // Só limpa se for a mesma orbe (evita apagar uma orbe nova ao sair de uma antiga)
        if (currentOrb == orb) currentOrb = null;
    }

    private void UseOrb()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, currentOrb.BoostSpeed);
        currentOrb.Activate();

        // Cada orbe dá UM pulo por toque; consome o clique também
        currentOrb = null;
        jumpBuffer = 0f;
    }

    private void SetGroundedAnim(bool value)
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetBool("isGrounded", value);
    }

    // Método estático utilitário para limpar o progresso de checkpoint ao iniciar uma nova partida
    public static void ResetarCheckpoint()
    {
        hasCheckpoint = false;
        lastCheckpoint = Vector2.zero;
        lastCheckpointMode = PlayerMode.Player;
    }

    // Ponto único de morte: a trava isDead evita LoadScene chamado várias vezes
    // (o OnCollisionStay2D roda a cada passo de física e por cada ponto de contato)
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (Opcoes.ReiniciarDireto)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadScene("GameOverScene");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // Se encostar em qualquer obstáculo mortal (espinhos, lasers, armadilhas)
        if (collision.gameObject.CompareTag("Hazard"))
        {
            Die();
            return;
        }

        // Se cruzar o portal/objeto de fim de fase
        if (collision.gameObject.CompareTag("PhaseEnd"))
        {
            isDead = true; // reaproveita a trava para não disparar duas vezes
            hasCheckpoint = false;
            SceneManager.LoadScene("GamePhaseEndScene");
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;

        // Confirma que o objeto pertence à Layer de cenário (groundLayer)
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // normal.x < -0.7f => batida frontal numa parede.
                // Chão e teto (normal.y) não matam, então o foguete pode "raspar" neles como no GD.
                if (contact.normal.x < -0.7f)
                {
                    Die();
                    return;
                }

                // normal.y > 0 => estamos em cima de algo (chão); normal.y < 0 => batendo no teto
                if (contact.normal.y > 0.7f) touchFloor = true;
                else if (contact.normal.y < -0.7f) touchCeiling = true;
            }
        }
    }
}