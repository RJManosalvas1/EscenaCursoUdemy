# Mini Arena 3D - Unity

Proyecto desarrollado en Unity 2022.3.62f3 como parte de la exploración autodidacta del curso:
"La guía definitiva del desarrollo de videojuegos con Unity" (Udemy)

## Descripción
Escena 3D donde el jugador debe sobrevivir el mayor tiempo posible mientras evita trampas que dejan minas en el suelo.
El sistema incluye movimiento con físicas, detección de colisiones, interfaz de usuario dinámica y persistencia de los tres mejores puntajes.

## Conceptos aplicados
- Movimiento del jugador con Rigidbody y físicas (MovePosition)
- Detección de colisiones con Triggers (OnTriggerEnter)
- UI dinámica conectada a la lógica del juego
- Persistencia de datos con PlayerPrefs (Top 3 scores)
- Comportamiento aleatorio del enemigo (Wander AI)

## Controles
- W / A / S / D → Mover jugador

## Requisitos
- Unity Hub
- Unity 2022.3.62f3 LTS

## Ejecución
1. Clonar el repositorio
2. Abrir Unity Hub
3. Add Project → seleccionar carpeta del proyecto
4. Abrir la escena `Arena.unity` en la carpeta Assets
5. Presionar Play
