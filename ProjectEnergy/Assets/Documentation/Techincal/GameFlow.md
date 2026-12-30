# PROJECT: ENERGY
## Sistema 04 — Game Flow

### Objetivo
Administrar el estado general de la partida, detectar la condición de victoria y permitir reiniciar el juego.

### Componentes
- GameManager
- EnergyManager
- Canvas
- VictoryPanel
- RestartButton

### Estados del juego

**Playing:** el jugador puede interactuar con el escenario y recolectar energía.

**Victory:** se alcanzó el objetivo de recolección. Se muestra la pantalla de victoria y se pausa el tiempo del juego.

### Responsabilidades

**GameManager**
- Mantiene el estado actual de la partida.
- Gestiona la condición de victoria.
- Controla la pausa del juego.
- Gestiona el reinicio de la escena.

**EnergyManager**
- Registra las unidades recolectadas.
- Comprueba si se alcanzó el objetivo.
- Solicita la victoria al GameManager.

### Conceptos de programación
- Enumeraciones (enum).
- Variables y propiedades static.
- Patrón Singleton.
- Condiciones.
- Separación de responsabilidades.
- Time.timeScale.
- SceneManager.
- Eventos del ciclo de vida de Unity.

### Resultado esperado
Al recolectar las cinco unidades de energía, el juego muestra una pantalla de victoria. El jugador puede reiniciar la partida mediante un botón.

### Próximas mejoras
- Incorporar estado Defeat.
- Implementar zonas de peligro.
- Añadir menú principal.
- Mejorar la gestión de estados.
