# Beaver Siege

Juego 2D de supervivencia con vista cenital, desarrollado con Unity 6 y C#. Elige una dificultad y resiste las oleadas de enemigos hasta que termine el tiempo.

**[Jugar en el navegador](https://pabloromancalero.itch.io/beaver-siege)** (en itch.io, con ordenador y teclado)

## Cómo se juega

- Los enemigos aparecen por oleadas y te persiguen. A mayor dificultad, aparecen con más frecuencia.
- Empiezas con tres vidas y pierdes una con cada contacto.
- Los enemigos derrotados dejan un corazón que recupera una vida. Recógelo pronto: desaparece a los 10 segundos y otros enemigos pueden destruirlo.

| Acción | Control |
| --- | --- |
| Moverse | WASD o flechas |
| Disparar | Espacio, con el personaje quieto |

## Tecnologías

Unity 6 (6000.0.32f1), C#, Universal Render Pipeline 2D e Input System.

## Código

Los scripts están en [`Assets/Scripts`](Assets/Scripts):

| Script | Responsabilidad |
| --- | --- |
| `GameManager` | Menú, inicio y fin de la partida |
| `SpawnManager` | Aparición de enemigos según la dificultad |
| `PlayerMovement` | Movimiento, disparo y vidas |
| `EnemyMovement` | Persecución, muerte y corazones |
| `GameTimer` | Cuenta atrás |

## Puesta en marcha

1. Clona el repositorio.
2. Ábrelo desde Unity Hub con Unity 6000.0.32f1.
3. Abre `Assets/Scenes/SampleScene.unity` y pulsa **Play**.
