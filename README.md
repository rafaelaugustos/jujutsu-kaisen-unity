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
2. **Importar o asset de terreno** (ver seção abaixo)
3. Menu **JJK → Configurar Gojo** (importa FBX como Humanoid + cria AnimatorController)
4. Abrir `Assets/Scenes/SampleScene.unity`
5. Criar um **GameObject vazio** → renomear para "GameManager"
6. Adicionar o componente **GameSetup**
7. No Inspector, arrastar `Assets/Models/Gojo/Gojo.fbx` no campo **Character Model**
8. **Play**

### Assets obrigatórios da Unity Asset Store

Estes assets não estão incluídos no repositório por serem muito pesados. Você precisa importá-los manualmente:

| Asset | Link | Pasta esperada |
|-------|------|----------------|
| **Terrain Demo Scene (URP)** | [Unity Asset Store](https://assetstore.unity.com/packages/3d/environments/landscapes/terrain-demo-scene-urp-284640) | `Assets/TerrainDemoScene_URP/` |

**Como importar:**
1. Abrir a **Unity Asset Store** no navegador ou pela aba **Package Manager** no Unity
2. Buscar por **"Terrain Demo Scene URP"**
3. Adicionar ao seu projeto e clicar em **Import**
4. Confirmar que a pasta `Assets/TerrainDemoScene_URP/` foi criada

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
