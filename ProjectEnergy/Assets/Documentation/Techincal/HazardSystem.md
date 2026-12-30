# PROJECT: ENERGY
## Sistema 05 — Hazard System

### Objetivo

Implementar zonas de peligro que detecten el contacto del jugador y provoquen la derrota de la partida.

### Componentes de Unity

- Cube (representación inicial de la zona).
- Box Collider.
- Rigidbody.
- HazardZone (Script).
- GameManager.

### Configuración del objeto

**Box Collider**
- Is Trigger: activado.
- Configurar dimensiones para cubrir el área peligrosa.

**Rigidbody**
- Use Gravity: desactivado.
- Is Kinematic: activado.

**Tag del jugador**
- Player.

### Script: HazardZone

Responsabilidades:
- Detectar la entrada de otros colliders mediante OnTriggerEnter().
- Comprobar si el objeto que ingresó corresponde al jugador.
- Obtener acceso al GameManager.
- Solicitar la derrota de la partida.

### Funcionamiento

1. El jugador ingresa en el área del trigger.
2. Unity ejecuta OnTriggerEnter().
3. El script verifica el Tag del objeto que ingresó.
4. Si corresponde al jugador, comprueba que exista una instancia del GameManager.
5. Se invoca LoseGame().
6. GameManager cambia el estado a Defeat.
7. Se muestra la pantalla de derrota.
8. Se pausa el tiempo y se libera el cursor.

### Conceptos de programación

- Eventos de física: OnTriggerEnter().
- Parámetros y referencias.
- Condicionales.
- Retorno anticipado (early return).
- CompareTag().
- Comunicación entre componentes.
- Acceso a una instancia mediante Singleton.
- Enumeraciones (enum).
- Gestión de estados.

### Estados de juego

El GameManager administra tres estados:

- Playing: partida activa.
- Victory: objetivo de energía completado.
- Defeat: jugador ingresó en una zona peligrosa.

Las transiciones a Victory y Defeat solamente se permiten desde Playing.

### Resultado esperado

El jugador pierde al ingresar en una zona peligrosa. Se muestra la pantalla de derrota y puede reiniciar la partida.

### Pruebas realizadas

- Detección de entrada del jugador.
- Activación de la pantalla de derrota.
- Pausa del juego.
- Liberación del cursor.
- Reinicio de escena.
- Exclusividad entre victoria y derrota.

### Próximas mejoras

- Incorporar más tipos de peligros.
- Diferenciar visualmente las zonas seguras y peligrosas.
- Incorporar un menú principal.
- Ampliar el flujo de juego con una pantalla de pausa.
