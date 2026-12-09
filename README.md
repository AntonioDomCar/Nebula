# NEBULA
**Nebula** es un matamarcianos al estilo *Space Invaders* hecho con **Unity 6**. Una flota invasora se acerca a la Tierra y tú eres el único piloto que puede detenerla. Esquiva sus disparos, aprovecha los barriles explosivos y recoge los power-ups que caen del cielo.

> 📸 *Añade aquí una captura o un GIF del juego: `docs/screenshot.png`*

## Características

- **Nave del jugador** con movimiento lateral, disparo con munición limitada y 3 vidas.
- **Invasores que entran en coreografía** (desde los lados, desde arriba o en espiral) y se quedan en su posición disparando.
- **Disparo desde la primera línea:** solo dispara el invasor que no tiene a nadie delante en su columna. Si matas a uno, el de detrás ocupa su sitio.
- **Invulnerabilidad de 1 segundo** tras recibir un golpe, con parpadeo.
- **Barriles explosivos** que dañan en área y provocan reacciones en cadena.
- **Power-ups que caen cada cierto tiempo:** azul (recarga munición) y verde (recupera vida).
- **Tutorial con diálogo** estilo novela visual (caja de texto, nombre y retrato de la comandante Eri).
- **Menús completos:** pantalla de inicio, menú principal, selección de niveles, pausa, Game Over y pantalla de victoria.
- **Progresión por niveles:** el nivel 2 se desbloquea al superar el 1, y el 3 al superar el 2.
- **HUD** con puntos, munición y vidas, y fondo animado de estrellas.

## Controles

Los controles por defecto están definidos con el **Input System** y se pueden cambiar en el Inspector.

| Acción | Tecla |
|---|---|
| Mover la nave | `A` / `D` o flechas izquierda y derecha |
| Disparar | `Espacio` |
| Pausa | `Esc` |
| Avanzar diálogo | `Espacio`, `Enter` o clic |
| Reiniciar (fin de partida) | `R` o botón en pantalla |
| Entrar desde la pantalla de inicio | Cualquier tecla |

## Cómo jugar

1. Mata a todos los invasores para ganar el nivel.
2. Esquiva sus disparos: si pierdes las 3 vidas, se acaba la partida.
3. Vigila la munición: es limitada. Los power-ups azules la recargan.
4. Los verdes te devuelven una vida. Si ya tienes todo al máximo, no se recogen.
5. Dispara a los barriles rojos cuando estén cerca de los invasores.

## Flujo de escenas

```
PressAnyKey → MainMenu ─┬─ Jugar → LevelSelect → Level 1 → Level 2 → Level 3
                        ├─ Nave  → CharacterSelect
                        └─ Salir
```

Los niveles se abren en orden. El progreso se guarda con `PlayerPrefs`.

## Requisitos

- **Unity 6** (`6000.6.3f1` o compatible) con **Universal Render Pipeline**.
- Paquetes: **Input System**, **TextMeshPro**.
- **[DOTween](http://dotween.demigiant.com/)** (de Demigiant), para las animaciones.
- Al abrir el proyecto por primera vez, importa los *TMP Essentials* si Unity lo pide.

## Cómo ejecutarlo

1. Clona el repositorio:
   ```bash
   git clone https://github.com/<tu-usuario>/<tu-repositorio>.git
   ```
2. Abre la carpeta desde **Unity Hub** con la versión de Unity indicada.
3. Abre la escena `Assets/Scenes/PressAnyKey` y pulsa **Play**.
4. Para compilar, añade todas las escenas en **File → Build Profiles** y respeta este orden: `PressAnyKey`, `MainMenu`, `LevelSelect`, `CharacterSelect`, `Level 1`, `Level 2`, `Level 3`.

## Estructura del proyecto

```
Assets/
├── Scripts/        Código del juego
├── Scenes/         PressAnyKey, MainMenu, LevelSelect, CharacterSelect, Level 1...
├── Prefabs/        Invasor, balas, barriles, power-ups, pausa
├── Audio/  Fonts/  Images/  Materials/  Sprites/
├── StarSparrow/    Modelos de naves (asset de terceros)
└── Plugins/        DOTween
```

### Scripts principales

| Script | Qué hace |
|---|---|
| `PlayerMovement` | Movimiento lateral limitado a la pantalla |
| `PlayerShooting` | Disparo, cadencia y munición |
| `PlayerHealth` | Vidas, curación e invulnerabilidad (corrutina) |
| `CollisionManager` | Daño al jugador y fin de partida al morir |
| `Bullet` / `EnemyBullet` | Balas del jugador y de los invasores |
| `InvaderFormation` | Cuadrícula de invasores, entrada y disparo desde la primera línea |
| `Enemy` | Vidas, explosión y puntos del invasor |
| `IDamageable` | Interfaz común de todo lo que puede recibir daño |
| `ExplosiveObject` | Barril con daño en área y reacción en cadena |
| `PowerUp` / `PowerUpSpawner` | Objetos que caen y su generador |
| `GameManager` | Puntuación, victoria, Game Over y botones de fin de partida |
| `LevelProgress` / `LevelSelectMenu` | Progreso guardado y niveles bloqueados |
| `DialogueManager` / `DialogueLine` | Diálogos con efecto de máquina de escribir |
| `PauseMenu` | Pausa, continuar y volver al menú |
| `PlayerHUD` | Muestra munición y vidas |
| `MainMenu` / `PressAnyKey` | Navegación entre escenas |

### Ejemplo: quién dispara

```csharp
// Solo el invasor más bajo de cada columna puede disparar
int col = Mathf.RoundToInt(inv.localPosition.x / spacingX);

if (!front.TryGetValue(col, out var cur) ||
    inv.localPosition.y < cur.localPosition.y)
    front[col] = inv;
```

## Configuración y dificultad

Casi todo se ajusta desde el Inspector sin tocar código:

- **`InvaderFormation`:** filas, columnas, separación, patrón de entrada, intervalo de disparo y probabilidad de disparar hacia el jugador.
- **`EnemyBullet`:** velocidad de la bala enemiga.
- **`PlayerHealth` / `PlayerShooting`:** vidas y munición máxima.
- **`PowerUpSpawner`:** cada cuántos segundos cae cada power-up.
- **`GameManager`:** número de nivel y escena siguiente.

## Estado del proyecto

- [x] Movimiento, disparo, munición y vidas
- [x] Invasores con entrada en coreografía y disparo desde la primera línea
- [x] Barriles explosivos y power-ups
- [x] Menús, pausa, Game Over y victoria
- [x] Tutorial con diálogo
- [x] Niveles bloqueados por progreso
- [ ] Niveles 2 y 3 con dificultad creciente
- [ ] Selección de nave
- [ ] Música y efectos de sonido

## Créditos

- Proyecto base de clase **RocketBoost3D**, adaptado a un matamarcianos.
- Modelos de naves: pack **StarSparrow**.
- Animaciones: **DOTween** by Demigiant.
- Retrato de la comandante y resto de arte: *indica aquí la autoría y la licencia*.

## Autor

**[Tu nombre]** · [GitHub](https://github.com/<tu-usuario>)

## Licencia

Indica aquí la licencia del proyecto (por ejemplo, MIT). Los assets de terceros mantienen sus propias licencias.
