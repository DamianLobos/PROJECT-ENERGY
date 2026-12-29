# PROJECT: ENERGY
## Sistema 01 — Player Controller

### Objetivo
Implementar un controlador en primera persona que permita desplazarse por el escenario, mirar con el mouse y saltar.

### Configuración técnica
- Unity 6.7 LTS
- Universal Render Pipeline
- C#
- New Input System
- CharacterController

### Arquitectura

**PlayerMovement**
- Lee las entradas de movimiento.
- Calcula la dirección y velocidad.
- Controla el salto.
- Aplica gravedad.
- Ejecuta el movimiento mediante CharacterController.

**PlayerLook**
- Lee el movimiento del mouse.
- Rota horizontalmente al jugador.
- Rota verticalmente la cámara.
- Limita el ángulo vertical de visión.

### Conceptos de programación
- Variables y tipos de datos.
- Métodos.
- Condicionales.
- Vectores y rotaciones.
- Componentes y referencias.
- Time.deltaTime.
- GetComponent().
- Mathf.Clamp() y Mathf.Sqrt().

### Resultado esperado
Un personaje FPS funcional, capaz de desplazarse por el escenario y observarlo mediante el mouse.

### Pendientes
- Probar colisiones con paredes.
- Verificar el comportamiento del salto.
- Evaluar sensibilidad del mouse.
- Implementar controles mediante Input Actions en una futura evolución.

### Aplicación pedagógica
El alumno deberá comprender cómo se traducen las entradas del usuario en movimientos dentro del espacio 3D y cómo Unity procesa el desplazamiento mediante un componente.
