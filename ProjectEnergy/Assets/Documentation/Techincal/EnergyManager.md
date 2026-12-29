# PROJECT: ENERGY
## Sistema 03 — Energy Manager y HUD

### Objetivo
Implementar un administrador central que registre las unidades de energía recolectadas y actualice la interfaz visual del juego.

### Componentes
- EnergyManager
- EnergyCollectible
- Canvas
- TextMeshPro

### Responsabilidades

**EnergyManager**
- Almacena la cantidad recolectada.
- Define el objetivo total.
- Expone el método CollectEnergy().
- Actualiza el contador visual.

**EnergyCollectible**
- Detecta el contacto con el jugador.
- Obtiene una referencia al administrador.
- Notifica la recolección.
- Se destruye después de ser recogido.

### Conceptos de programación
- Encapsulamiento.
- Variables públicas y privadas.
- Métodos públicos y privados.
- Referencias entre componentes.
- FindFirstObjectByType().
- Separación de responsabilidades.
- Interfaz de usuario con TextMeshPro.

### Resultado esperado
El jugador puede recoger cinco unidades de energía y visualizar su progreso mediante un contador HUD.

### Pendientes
- Impedir que la energía supere el objetivo.
- Implementar la condición de victoria.
- Crear una pantalla de finalización.
