# PROJECT: ENERGY
## Sistema 06 — Main Menu

### Objetivo

Implementar un menú principal que permita iniciar una partida o cerrar el videojuego.

El menú funciona en una escena independiente del escenario principal.

### Escenas

**MenuScene**
- Contiene la interfaz del menú principal.
- Permite iniciar una partida.
- Permite cerrar la aplicación.

**MainScene**
- Contiene el escenario jugable.
- Inicializa los sistemas de gameplay.
- Gestiona los estados de victoria y derrota.

### Jerarquía de MenuScene

```text
MenuScene
├── Main Camera
├── Canvas
│   └── MainMenuPanel
│       ├── TitleText
│       ├── SubtitleText
│       ├── PlayButton
│       └── QuitButton
├── MainMenuController
└── EventSystem
```

### Componentes

- Canvas.
- TextMeshPro.
- Button.
- EventSystem.
- Input System UI Input Module.
- MainMenuController.

### Script: MainMenuController

Responsabilidades:

**PlayGame()**
- Carga la escena MainScene mediante SceneManager.LoadScene().

**QuitGame()**
- Solicita el cierre de la aplicación mediante Application.Quit().

### Configuración de escenas

Las escenas se incorporan a la lista de escenas del Build Profile:

| Índice | Escena |
|---|---|
| 0 | MenuScene |
| 1 | MainScene |

El nombre utilizado en SceneManager.LoadScene() debe coincidir con el nombre de la escena.

### Conceptos de programación

- Métodos públicos.
- Gestión de escenas.
- SceneManager.
- LoadScene().
- Application.Quit().
- Eventos OnClick().
- Referencias a componentes.
- Navegación entre escenas.
- Configuración de Build Profiles.

### Funcionamiento

1. El juego inicia en MenuScene.
2. El jugador selecciona NEW GAME.
3. El botón ejecuta PlayGame().
4. SceneManager carga MainScene.
5. El jugador desarrolla la partida.
6. Puede alcanzar Victory o Defeat.
7. Puede reiniciar la partida desde la escena principal.

### Resultado esperado

El videojuego presenta un menú inicial funcional, permite comenzar una partida y ofrece una opción para cerrar la aplicación.

### Pruebas realizadas

- Inicio desde MenuScene.
- Carga de MainScene.
- Funcionamiento de los botones.
- Navegación entre escenas.
- Prueba de cierre en una build ejecutable.

### Próximas mejoras

- Incorporar pantalla de pausa.
- Agregar opciones de configuración.
- Mejorar la presentación visual del menú.
- Incorporar transiciones entre escenas.
