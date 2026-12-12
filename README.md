# Projeto Final — XDES17 (Auto-Runner 2D)

Jogo de plataforma 2D estilo *auto-runner* desenvolvido na **Unity 6** em **C#** como projeto final da disciplina **XDES17** (UNIFEI), inspirado em clássicos como *Geometry Dash* e *The Impossible Game*.

## 🎮 Mecânicas e Funcionalidades

* **Modos de Jogabilidade:**
  * **Player (Modo Padrão):** Corrida horizontal contínua com salto responsivo, suporte a pulo contínuo ao segurar a tecla e gravidade dinâmica na queda (`fallGravityMultiplier`).
  * **Foguete (`Rocket`):** Controle vertical por propulsão ao segurar e soltar o comando, com limite de velocidade vertical e inclinação dinâmica do sprite.
  * **Portais de Modo (`ModePortal`):** Alternam a forma e a física do personagem em tempo real ao longo da fase.
* **Elementos de Fase:**
  * **Orbes de Pulo (`JumpOrb`):** Permitem impulso extra no ar mediante clique sincronizado (com *input buffer* configurável).
  * **Jump Pads (`JumpPad`):** Plataformas de impulso vertical automático.
  * **Checkpoints:** Salvamento persistente da posição e do modo atual do jogador (`Player` ou `Rocket`) para retomada imediata após falhas.
  * **Obstáculos e Armadilhas:** Espinhos, lasers, colisões frontais em paredes e blocos intermitentes (`BlinkerHard`) nos desafios avançados.
* **Níveis e Dificuldades:**
  * **Tutorial:** Introdução aos comandos e mecânicas básicas.
  * **Normal:** Fase padrão equilibrada.
  * **Challenge:** Variação avançada com obstáculos adicionais e plataformas que alternam visibilidade.
* **Fluxo de Jogo:** Menu principal, seletor de dificuldade, menu de pausa e opção de reinício imediato da fase (`ReiniciarDireto`) ou tela de *Game Over*.

## 🕹️ Controles

| Ação | Comando |
| :--- | :--- |
| **Pular / Impulsionar** | `Espaço` (ou botão configurado na ação `Jump`) |
| **Pulo Contínuo (Player)** | Segurar `Espaço` |
| **Subir / Descer (Foguete)** | Segurar / Soltar `Espaço` |

## 📁 Estrutura do Projeto

```text
Assets/
├── Animations/     # Clipes e controladores de animação (personagem e foguete)
├── Prefabs/        # Obstáculos, portais, orbes, checkpoints e jump pads reutilizáveis
├── Scenes/         # MainMenu, ModeSelectScene, TutorialScene, GameScene, NormalScene, GameOverScene, GamePhaseEndScene
├── Scripts/        # Lógica de movimentação, física, checkpoints, dificuldades e controladores de UI
├── Sprites/        # Artes 2D do personagem, foguete, portais e cenários
└── Tiles/          # Tilemaps e paletas de construção das fases
```

## 🛠️ Tecnologias Utilizadas

* **Engine:** Unity 6 (`6000.0.82f1`)
* **Linguagem:** C#
* **Sistemas:** Unity Physics 2D e Unity New Input System

## 🚀 Como Executar

1. Clone este repositório:
   ```bash
   git clone [https://github.com/davirodriguesp/Projeto-Final--XDES17.git](https://github.com/davirodriguesp/Projeto-Final--XDES17.git)
   ```
2. Abra a pasta do projeto pelo **Unity Hub** utilizando a **Unity 6**.
3. No painel *Project*, abra a cena `Assets/Scenes/MainMenu.unity` e clique em **Play** (ou gere o executável em **File > Build Profiles**).

## 👥 Autores

* **Davi Rodrigues Petronilho**
* **Matheus de Vilas Boas**
