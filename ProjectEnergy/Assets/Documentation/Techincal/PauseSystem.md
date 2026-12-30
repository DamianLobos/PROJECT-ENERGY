# Pause System

## 1. Objetivo

Implementar un sistema de pausa que permita detener temporalmente la partida y acceder a opciones para reanudar, reiniciar o regresar al menú principal.

El sistema debe integrarse con los estados globales del juego y evitar que el jugador pueda controlar el personaje o la cámara mientras la partida está pausada, ganada o perdida.

## 2. Componentes involucrados

### GameManager

Responsable de controlar los estados generales del juego y administrar las transiciones entre ellos.

Estados disponibles:

- `Playing`: partida en curso.
- `Paused`: partida pausada.
- `Victory`: objetivo completado.
- `Defeat`: jugador derrotado.

### PlayerLook

Responsable de controlar la rotación de la cámara mediante el mouse.

Consulta el estado del `GameManager` antes de procesar el input. Solamente permite mirar cuando el estado es `Playing`.

### MainMenuController

Controla las acciones del menú principal. El sistema de pausa utiliza el `GameManager` para regresar a `MenuScene`.

### UI

El sistema incorpora un panel de pausa con tres acciones:

- Reanudar.
- Reiniciar.
- Volver al menú principal.

## 3. Configuración de la interfaz

Dentro del Canvas de `MainScene` se organiza la interfaz de la siguiente manera:

```text
Canvas
├── EnergyCounter
├── VictoryPanel
├── DefeatPanel
└── PausePanel
    ├── PauseTitle
    ├── ResumeButton
    ├── RestartButton
    └── MainMenuButton
```

El objeto `PausePanel` debe permanecer desactivado inicialmente.

El campo `pausePanel` del `GameManager` debe tener asignada la referencia correspondiente.

### Configuración de botones

| Botón | Método | Función |
|---|---|---|
| ResumeButton | `ResumeGame()` | Reanuda la partida. |
| RestartButton | `RestartGame()` | Recarga MainScene. |
| MainMenuButton | `ReturnToMenu()` | Carga MenuScene. |

## 4. Funcionamiento técnico

### Detección de pausa

El sistema utiliza el New Input System para detectar la tecla Escape.

Cuando se presiona:

- Si el estado es `Playing`, ejecuta `PauseGame()`.
- Si el estado es `Paused`, ejecuta `ResumeGame()`.
- Si el estado es `Victory` o `Defeat`, no realiza ninguna acción.

### Pausar la partida

El método `PauseGame()`:

1. Comprueba que el juego esté en estado `Playing`.
2. Cambia el estado a `Paused`.
3. Activa el panel de pausa.
4. Establece `Time.timeScale = 0`.
5. Desbloquea y muestra el cursor.

### Reanudar la partida

El método `ResumeGame()`:

1. Comprueba que el estado sea `Paused`.
2. Cambia el estado a `Playing`.
3. Desactiva el panel de pausa.
4. Restablece `Time.timeScale = 1`.
5. Bloquea y oculta el cursor.

### Reiniciar

El método `RestartGame()` restablece el tiempo y recarga la escena activa mediante `SceneManager`.

### Regresar al menú

El método `ReturnToMenu()` restablece `Time.timeScale` y carga `MenuScene`.

## 5. Control de cámara durante estados no jugables

Detener el tiempo con `Time.timeScale = 0` no detiene la ejecución de `Update()` ni la lectura del New Input System.

Por ese motivo, el sistema incorpora una comprobación adicional en `PlayerLook`.

Antes de procesar el movimiento del mouse, consulta:

```csharp
if (GameManager.Instance == null)
    return;

if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
    return;
```

Esto garantiza que la cámara solamente responda durante el estado `Playing`.

La misma lógica evita movimientos involuntarios de cámara sobre los paneles de pausa, victoria y derrota.

## 6. Conceptos de programación aplicados

- Enumeraciones (`enum`) para representar estados.
- Condicionales para controlar transiciones.
- Métodos públicos para conectar acciones de interfaz.
- New Input System para detectar teclado.
- `Time.timeScale` para controlar el tiempo global.
- `Cursor.lockState` y `Cursor.visible` para administrar el cursor.
- `SceneManager` para cambiar y recargar escenas.
- Comunicación entre componentes mediante referencias y Singleton.
- Separación de responsabilidades entre GameManager y PlayerLook.

## 7. Resultado esperado

El jugador puede pausar la partida mediante Escape y acceder a las opciones del panel.

Mientras la partida está pausada, no puede mover al personaje ni rotar la cámara.

El mismo comportamiento se mantiene en los estados de victoria y derrota.

Al reanudar, el juego recupera su funcionamiento normal.

## 8. Pruebas realizadas

| Prueba | Resultado esperado |
|---|---|
| Presionar Escape durante Playing | Abre PausePanel. |
| Presionar Escape durante Paused | Reanuda la partida. |
| Presionar ResumeButton | Reanuda la partida. |
| Presionar RestartButton | Recarga MainScene. |
| Presionar MainMenuButton | Carga MenuScene. |
| Mover el mouse durante Paused | La cámara no rota. |
| Mover el mouse durante Victory | La cámara no rota. |
| Mover el mouse durante Defeat | La cámara no rota. |
| Presionar Escape durante Victory | No modifica el estado. |
| Presionar Escape durante Defeat | No modifica el estado. |

## 9. Posibles mejoras futuras

- Incorporar opciones de configuración.
- Agregar control de volumen.
- Implementar resolución y calidad gráfica.
- Incorporar confirmación antes de regresar al menú.
- Mejorar la navegación de la interfaz mediante teclado y joystick.

Estas mejoras quedan fuera del alcance de la versión actual.

---

**Estado del sistema:** Implementado y probado.