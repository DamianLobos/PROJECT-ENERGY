# PROJECT: ENERGY
## Sistema 02 — Energy Collectible

### Objetivo
Implementar un objeto recolectable que detecte la presencia del jugador y desaparezca al entrar en contacto con él.

### Componentes de Unity
- Sphere
- Sphere Collider
- Rigidbody
- EnergyCollectible (Script)

### Configuración
- Collider: Is Trigger = true.
- Rigidbody: Is Kinematic = true.
- Rigidbody: Use Gravity = false.
- Player: Tag = Player.

### Conceptos de programación
- Métodos.
- Condicionales.
- Parámetros.
- Eventos de colisión y triggers.
- CompareTag().
- Destroy().
- Debug.Log().

### Funcionamiento
1. El jugador entra en el área del coleccionable.
2. Unity ejecuta OnTriggerEnter().
3. El script verifica si el objeto que ingresó tiene el Tag Player.
4. Si coincide, ejecuta Collect().
5. Collect() muestra un mensaje y destruye el objeto.

### Resultado esperado
La unidad de energía desaparece cuando el jugador la recoge.

### Próxima evolución
- Crear un sistema de puntuación.
- Contabilizar unidades recolectadas.
- Mostrar el contador en pantalla.
- Establecer cinco unidades como objetivo de victoria.
