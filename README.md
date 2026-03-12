# Jujutsu Kaisen — Jogo 3D de Terceira Pessoa

Jogo action-adventure em terceira pessoa inspirado no universo de **Jujutsu Kaisen**.
O jogador controla um feiticeiro num mundo 3D — anda, corre, pula, explora e (futuramente) luta contra maldições.

![Screenshot do jogo](screenshot.png)

## Tecnologias

- **Engine:** Unity 6 LTS (6000.3.10f1)
- **Render Pipeline:** URP (Universal Render Pipeline)
- **Input:** Unity Input System (novo, baseado em eventos)
- **Linguagem:** C#
- **Modelos/Animações:** Mixamo

## Funcionalidades

- Terreno procedural (vegetação, caminho de terra, névoa atmosférica)
- Modelo 3D do Gojo Satoru com animações (Idle, Walk, Run)
- Movimento third-person: andar, correr, pular
- Câmera orbital com colisão e zoom
- HUD com nome e barras de status do personagem
- Torii gate e elementos decorativos (árvores, pedras)
- Cena inteira criada via código (bootstrap no `GameSetup`)

## Controles

| Tecla | Ação |
|-------|------|
| WASD | Mover |
| Mouse | Olhar ao redor |
| Shift | Correr |
| Espaço | Pular |
| Scroll | Zoom da câmera |

## Como Rodar

1. Abrir o projeto no **Unity 6 LTS**
2. Menu **JJK → Configurar Gojo** (importa FBX como Humanoid + cria AnimatorController)
3. Abrir `Assets/Scenes/SampleScene.unity`
4. Criar um **GameObject vazio** → renomear para "GameManager"
5. Adicionar o componente **GameSetup**
6. No Inspector, arrastar `Assets/Models/Gojo/Gojo.fbx` no campo **Character Model**
7. **Play**

## Estrutura do Projeto

```
Assets/
├── Scripts/
│   ├── Player/          # Movimento e animação do personagem
│   ├── Camera/          # Câmera third-person orbital
│   ├── Setup/           # Bootstrap da cena
│   ├── Editor/          # Ferramentas do editor (importação de FBX)
│   └── UI/              # Interface do jogador
├── Models/              # Modelos 3D (Mixamo)
├── Animations/          # Animator Controllers
├── Scenes/              # Cena principal
└── Settings/            # Configurações URP
```

## Roadmap

- [ ] Sistema de combate (ataques, skills)
- [ ] Inimigos com IA básica
- [ ] Mais cenários e ambientes
- [ ] Sistema de energia cursed
- [ ] Mais personagens jogáveis

## Licença

Projeto pessoal para fins de estudo. Jujutsu Kaisen pertence a Gege Akutami / Shueisha.
