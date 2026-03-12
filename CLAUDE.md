# JJK — Jogo 3D de Terceira Pessoa (Unity)

## Sobre o Projeto

Jogo action-adventure em terceira pessoa inspirado em Jujutsu Kaisen.
O jogador controla um feiticeiro num mundo 3D — anda, corre, pula, explora e (futuramente) luta contra maldições.

- **Engine**: Unity (URP — Universal Render Pipeline)
- **Input**: Unity Input System (novo, baseado em eventos via SendMessages)
- **Versão**: 0.1.0 — protótipo inicial
- **Linguagem**: C#
- **UI**: Português brasileiro

---

## Estado Atual

**Funcionando:**
- Terreno procedural (chão verde, caminho de terra, névoa)
- 12 árvores, 6 pedras, 1 torii gate (portal japonês) — tudo primitivas
- Personagem procedural (capsule/sphere/cylinder) inspirado no Megumi: uniforme escuro, pele, cabelo espetado, olhos verdes emissivos
- Movimento third-person: andar (WASD), correr (Shift), pular (Espaço)
- Câmera orbital com colisão, zoom por scroll
- Animação procedural de caminhada (balanço de braços/pernas, bob, respiração idle)
- Tudo criado via código pelo `GameSetup.cs` — a cena não precisa de nada pré-configurado

**Próximos passos (planejado):**
- Substituir personagem procedural por modelo FBX com animações do Mixamo
- Criar Animator Controller (Idle → Walk → Run → Jump → Attack)
- Sistema de combate (ataques, skills, inimigos)
- HUD (HP, energia, skills)
- Inimigos com IA básica
- Mais cenários/ambientes

---

## Estrutura de Arquivos

```
Assets/
├── Scripts/
│   ├── Player/
│   │   ├── PlayerController.cs          # Movimento (CharacterController + Input System)
│   │   └── ProceduralWalkAnimation.cs   # Animação procedural de braços/pernas (sem Animator)
│   ├── Camera/
│   │   └── ThirdPersonCamera.cs         # Câmera third-person orbital com colisão
│   └── Setup/
│       └── GameSetup.cs                 # Bootstrap: cria TUDO na cena proceduralmente
├── Scenes/
│   └── SampleScene.unity                # Cena principal
├── Models/                              # (futuro: FBX do personagem e animações)
├── Materials/                           # (futuro)
├── Prefabs/                             # (futuro)
└── Settings/                            # URP pipeline configs (Mobile + PC)
```

---

## Como cada script funciona

### `GameSetup.cs` (attach num GameObject vazio)
Bootstrap que cria toda a cena no `Awake()`:
- `CreateTerrain()` — plano verde + caminho de terra
- `CreateEnvironmentObjects()` — árvores (cilindro+esfera), pedras (esferas achatadas), torii gate
- `CreatePlayer()` — humanóide de primitivas + CharacterController + PlayerInput + PlayerController + ProceduralWalkAnimation
- `CreateCamera()` — configura Main Camera com ThirdPersonCamera
- `CreateLighting()` — sol direcional + ambient roxo/azul
- `CreateAtmosphere()` — névoa linear

### `PlayerController.cs` (auto-adicionado pelo GameSetup)
- Usa `CharacterController.Move()` (não Rigidbody)
- Input via **callbacks SendMessages**: `OnMove(InputValue)`, `OnSprint(InputValue)`, `OnJump(InputValue)`
- Direção de movimento é relativa à câmera
- Ground check com `Physics.CheckSphere`
- Suporta Animator (hashes `Speed`, `Grounded`, `Jump`) mas funciona sem

### `ProceduralWalkAnimation.cs` (auto-adicionado pelo GameSetup)
- Busca limbs por nome: `LeftUpperArm`, `RightUpperLeg`, etc. dentro de `transform.Find("Body")`
- Calcula swing senoidal baseado na velocidade do CharacterController
- Respiração sutil no idle
- **Será substituído** quando tivermos modelo FBX + Animator

### `ThirdPersonCamera.cs` (auto-adicionado pelo GameSetup)
- Input via `OnLook(InputValue)`, `OnScrollWheel(InputValue)`
- Yaw/pitch orbital ao redor do target
- Raycast para colisão com objetos (câmera não atravessa paredes)
- `SmoothDamp` para follow suave
- Shoulder offset configurável

---

## Setup para rodar

1. Abrir o projeto no Unity
2. Abrir `Assets/Scenes/SampleScene.unity`
3. Criar um **GameObject vazio** na hierarquia → renomear para "GameManager"
4. Adicionar o componente **GameSetup** nele
5. **Play** — tudo é criado automaticamente

### Controles
| Tecla | Ação |
|-------|------|
| WASD | Mover |
| Mouse | Olhar ao redor |
| Shift | Correr |
| Espaço | Pular |
| Scroll | Zoom da câmera |

---

## Regras ao Editar

### Sempre
- UI e textos em **português brasileiro**
- Testar no Play Mode após mudanças
- Manter scripts organizados por pasta (Player/, Camera/, Setup/, etc.)
- Comentar decisões não óbvias

### Nunca
- Não deletar `InputSystem_Actions.inputactions` — é o asset de input do projeto
- Não usar Input Manager antigo (`Input.GetAxis`) — usar Input System novo
- Não colocar lógica de jogo no `GameSetup` — ele é só bootstrap

### Quando adicionar modelo FBX
- Colocar em `Assets/Models/NomePersonagem/`
- Animações do Mixamo em `Assets/Models/NomePersonagem/Animations/`
- Baixar animações do Mixamo como **FBX for Unity**, **Without Skin**, **In Place** (locomoção)
- O modelo base baixar **With Skin**
- Criar Animator Controller em `Assets/Animations/`
- Adaptar `PlayerController.cs` para usar Animator em vez de ProceduralWalkAnimation

### Arquivos que mudam juntos
- **Novo input/ação**: `InputSystem_Actions.inputactions` + script que recebe o callback
- **Novo tipo de personagem**: `GameSetup.CreatePlayer()` + possivelmente `PlayerController`
- **Novo sistema (combate, UI, etc)**: criar nova pasta em `Scripts/` + integrar no `GameSetup` ou cena

---

## Dependências

- Unity Input System (pacote já instalado)
- Universal Render Pipeline (URP) — já configurado
- Nenhum asset externo — tudo procedural por enquanto
