# Projeto V0: Platformer 2D (Estilo Geometry Dash)

**Disciplina:** XDES17  
**Professor:** Phyllipe  
**Equipe:** 
* Davi Rodrigues (Programação de Movimento e Física)
* Matheus de Vilas Boas (Level Design, Artes e Montagem da Fase)

## 🎮 Sobre o Projeto
Esta é a versão inicial (V0) de um jogo de plataforma 2D focado em precisão e tempo de reação, fortemente inspirado nas mecânicas de *Geometry Dash*. O objetivo desta etapa foi estabelecer uma base sólida de movimentação, detecção de chão e level design funcional.

## ⚙️ Mecânicas e Tecnologias Implementadas
O projeto foi desenvolvido na **Unity 6** utilizando as seguintes implementações técnicas:

* **Movimentação e Pulo Contínuo:** Sistema de controles atualizado utilizando o *New Input System* da Unity.
* **Física Sincronizada:** Toda a lógica de `Rigidbody2D` (gravidade customizada e aplicação de forças) foi isolada no método `FixedUpdate`, garantindo que o pulo não sofra engasgos dependendo do FPS da máquina.
* **Sistema de Armadilhas (Hazards):** Armadilhas implementadas independentes utilizando `Tilemap Collider 2D` e *Tags*. A colisão com a Tag "Hazard" recarrega a cena instantaneamente via `SceneManager`.
* **Cenário Otimizado:** Nível construído utilizando `Tilemap` com `Composite Collider 2D`, fundindo os blocos em uma única linha de colisão para evitar que o personagem agarre nas paredes (Edge cases).

## 🚀 Como abrir e testar o projeto

Como o repositório conta com um arquivo `.gitignore` padrão da Unity (o que exclui a pasta pesada `Library`), siga estes passos para abrir o projeto corretamente:

1. Faça o clone deste repositório na sua máquina:
   ```bash
   git clone https://github.com/davirodriguesp/XDES17-ProjetoV0.git
   ```
2. Abra o **Unity Hub**.
3. Clique no botão **Open** (ou Add) e selecione a pasta raiz clonada (onde estão as pastas `Assets`, `Packages` e `ProjectSettings`).
4. Selecione a versão da Unity 6. *Nota: O primeiro carregamento pode levar alguns minutos enquanto o motor reconstrói a pasta Library localmente.*
5. No painel **Project** inferior, navegue até `Assets > Scenes` e dê um duplo clique na cena principal (ex: `GameScene`).
6. Dê o Play e teste a fase!
