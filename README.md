# 🚀 Rocket Boost 3D

## 📖 Descripción

**Rocket Boost 3D** es un videojuego de plataformas y habilidad en 3D desarrollado con Unity. El jugador controla un cohete que debe avanzar a través de diferentes niveles, esquivando obstáculos, evitando enemigos y utilizando sus propulsores para alcanzar las plataformas de aterrizaje.

Durante el recorrido, el jugador puede utilizar armas para eliminar enemigos, recoger munición y recuperar vida. El objetivo es superar todos los niveles y llegar sano y salvo al punto de aterrizaje.

## 🎮 Características principales

- Movimiento del cohete mediante propulsión física.
- Rotación y control de dirección.
- Sistema de disparo con munición limitada.
- Enemigos terrestres y voladores.
- Enemigos capaces de disparar al jugador.
- Obstáculos móviles, giratorios y expansibles.
- Barriles destructibles.
- Sistema de vida y daño.
- Cajas de curación y munición.
- Efectos de partículas y sonido.
- Sistema de progresión y desbloqueo de niveles.
- Menú principal, selección de niveles y pausa.

## 🕹️ Mecánicas de juego

### Movimiento del jugador

El movimiento del cohete está controlado mediante el script `PlayerMovement.cs`.

El jugador dispone de tres acciones principales:

- **Thrust:** activa los propulsores y aplica una fuerza hacia delante utilizando el componente `Rigidbody`.
- **Rotation:** permite girar el cohete hacia la izquierda y la derecha.
- **Shoot:** permite disparar proyectiles.

El movimiento utiliza físicas de Unity mediante `AddRelativeForce()`.

También incorpora:
- Partículas de propulsión.
- Partículas de rotación.
- Sonido de propulsión.

### Sistema de disparo

El sistema de disparo está implementado mediante `PlayerShooting.cs`.

Características:
- Munición inicial configurable.
- Munición máxima configurable.
- Posibilidad de activar munición infinita.
- Velocidad de proyectiles configurable.
- Tiempo mínimo entre disparos.
- Daño configurable.
- Actualización de la munición en el HUD.
- Efectos de sonido al disparar.

Los proyectiles se obtienen mediante un sistema de reutilización de objetos (*Object Pooling*).

### Sistema de proyectiles

El script `BulletController.cs` controla el comportamiento de las balas.

Cada proyectil:
1. Obtiene su componente `Rigidbody`.
2. Orienta su modelo según la dirección de movimiento.
3. Tiene un tiempo de vida limitado.
4. Se desactiva al colisionar o cuando termina su tiempo de vida.

Dependiendo del objeto impactado:
- **Barrel:** destruye el barril y reproduce sus partículas.
- **Enemy:** inflige 20 puntos de daño.
- **Player:** aplica daño al jugador.
- **Explosion:** no ejecuta ninguna acción adicional.

### Sistema de enemigos

El juego cuenta con diferentes comportamientos de enemigos.

**FlyingEnemy.cs**

Controla los enemigos voladores:
- Se mantienen flotando cuando están inactivos.
- Detectan al jugador dentro de un radio configurable.
- Persiguen al jugador cuando entra en su rango de detección.
- Regresan a su posición inicial cuando el jugador se aleja demasiado.

El movimiento se realiza mediante animaciones de DOTween.

**EnemyShoot.cs**

Controla los enemigos que disparan:
- Detectan la posición del jugador.
- Orientan su arma hacia él.
- Disparan cuando el jugador está dentro del rango establecido.
- Utilizan un intervalo configurable entre disparos.

**EnemySpawner.cs**

Gestiona la aparición de enemigos durante los niveles.

Los grupos de enemigos aparecen cuando el jugador alcanza una determinada posición en el eje X.

Cada grupo permite configurar:
- Pool de objetos.
- Punto de aparición.
- Posición X necesaria para activar el grupo.
- Número de enemigos.
- Intervalo entre apariciones.

### Sistema de obstáculos

El proyecto incorpora tres tipos de obstáculos animados mediante DOTween:

- **MovingObstacle.cs:** desplaza un objeto entre dos posiciones mediante un movimiento de ida y vuelta.
- **RotatingObstacle.cs:** realiza una rotación continua de 360 grados.
- **GrowingObstacle.cs:** modifica continuamente la escala del objeto, aumentando y reduciendo su tamaño.

Las animaciones se pueden configurar desde el Inspector de Unity.

### Sistema de vida y daño

El sistema de salud está dividido en varios componentes.

**HealthManager.cs**

Gestiona los puntos de vida de los personajes.

Funciones principales:
- Inicializa la vida del personaje.
- Permite recuperar vida.
- Aplica daño.
- Notifica los cambios de salud mediante el evento `OnHealthChanged`.
- Gestiona la muerte del jugador y de los enemigos.

Cuando un enemigo pierde toda su vida, es destruido y puede reproducir un efecto de partículas.

Cuando el jugador pierde toda su vida, se reinicia el nivel después de tres segundos.

**CollisionManager.cs**

Gestiona las colisiones del jugador con los elementos del escenario.

| Objeto | Comportamiento |
|---|---|
| LaunchPad | Registra la colisión con la plataforma de lanzamiento. |
| LandingPad | Reproduce los efectos de aterrizaje y prepara el siguiente nivel. |
| Explosion | Aplica daño al jugador. |
| Enemy | Aplica daño al jugador. |
| HealingBox | Recupera 20 puntos de vida. |
| AmmoBox | Añade 2 balas. |

Cuando el jugador recibe daño:
- Pierde 25 puntos de vida.
- Se vuelve temporalmente invulnerable durante 2 segundos si sobrevive.
- Parpadea visualmente durante el periodo de invulnerabilidad.
- Reproduce un efecto de sonido.
- Actualiza el retrato del personaje.

**HealthbarController.cs**

Actualiza la barra de vida de la interfaz mediante el evento `OnHealthChanged`.

El color de la barra cambia progresivamente entre verde y rojo dependiendo de la salud restante.

**CameraManager.cs**

Gestiona un efecto visual de viñeta roja mediante URP.

Cuando la salud del jugador baja al 50 % o menos, la viñeta comienza a parpadear. La intensidad y velocidad del parpadeo aumentan cuanto menor es la salud.

## 🏆 Progresión y niveles

El juego utiliza `PlayerPrefs` para guardar el último nivel desbloqueado.

**LevelSelector.cs**

Comprueba qué niveles están disponibles y habilita o deshabilita sus botones en función del valor `UnlockedLevel`.

**CollisionManager.cs**

Cuando el jugador aterriza correctamente:
1. Desactiva el control del personaje.
2. Reproduce el sonido y las partículas de aterrizaje.
3. Espera tres segundos.
4. Comprueba el nivel actual.
5. Desbloquea el siguiente nivel.
6. Carga la siguiente escena.

El juego contempla tres niveles (`Level1`, `Level2` y `Level3`). Al completar el tercero, regresa al menú principal.

## 🖥️ Menús y gestión de escenas

**MenuManager.cs**

Gestiona la navegación entre las diferentes escenas:
- Menú principal.
- Selector de niveles.
- Créditos.
- Niveles del juego.
- Salida de la aplicación.

**GameSceneManager.cs**

Gestiona la carga de escenas y el sistema de pausa.

Características:
- Utiliza un patrón Singleton.
- Persiste entre escenas mediante `DontDestroyOnLoad`.
- Permite cargar niveles.
- Permite reiniciar el nivel actual.
- Permite pausar y reanudar el juego.
- Permite alternar la pausa mediante la tecla Escape.

Durante la pausa, modifica `Time.timeScale` para detener el tiempo del juego.

## ♻️ Sistema de Object Pooling

**ObjectPool.cs**

Implementa un sistema de reutilización de objetos para evitar instanciar y destruir constantemente los mismos elementos.

El funcionamiento es el siguiente:
1. Crea una cantidad inicial de objetos.
2. Los mantiene desactivados dentro de una lista.
3. Cuando se solicita un objeto, busca uno que esté inactivo.
4. Si no encuentra ninguno, crea uno nuevo.
5. Activa el objeto y, si se solicita, lo coloca en la posición indicada.

Este sistema se utiliza para gestionar los proyectiles del jugador y la aparición de enemigos.

## 📂 Estructura de scripts

Los scripts principales del proyecto se encuentran organizados en `Assets/Scripts/`.

| Script | Responsabilidad |
|---|---|
| `BarrelController.cs` | Destrucción de barriles y efectos de partículas. |
| `BulletController.cs` | Movimiento visual, colisiones y tiempo de vida de proyectiles. |
| `CameraManager.cs` | Efectos de cámara según la salud del jugador. |
| `CollisionManager.cs` | Colisiones, daño, recogida de objetos y progresión. |
| `EnemyShoot.cs` | Detección y disparo de enemigos. |
| `EnemySpawner.cs` | Aparición de enemigos por grupos. |
| `FlyingEnemy.cs` | Movimiento, flotación y persecución de enemigos voladores. |
| `GameSceneManager.cs` | Gestión de escenas y pausa. |
| `GrowingObstacle.cs` | Obstáculos que cambian de tamaño. |
| `HealthbarController.cs` | Actualización de la barra de vida. |
| `HealthManager.cs` | Gestión de salud, daño y muerte. |
| `LevelSelector.cs` | Desbloqueo y selección de niveles. |
| `MenuManager.cs` | Navegación entre menús y escenas. |
| `MovingObstacle.cs` | Obstáculos con movimiento continuo. |
| `ObjectPool.cs` | Reutilización de objetos. |
| `PlayerMovement.cs` | Movimiento y rotación del jugador. |
| `PlayerShooting.cs` | Disparo, munición y HUD. |
| `RotatingObstacle.cs` | Rotación continua de obstáculos. |

## 🛠️ Tecnologías utilizadas

- **Unity:** motor de desarrollo del videojuego.
- **C#:** lenguaje de programación utilizado para implementar las mecánicas.
- **Rigidbody:** sistema de físicas para el movimiento.
- **Unity Input System:** gestión de las acciones del jugador.
- **DOTween:** animaciones de movimiento, rotación y escala.
- **TextMeshPro:** representación de textos e información de interfaz.
- **Universal Render Pipeline (URP):** efectos visuales de cámara.
- **Particle System:** efectos de propulsión, explosiones y aterrizaje.
- **PlayerPrefs:** almacenamiento local del progreso.

## 🚀 Instalación y ejecución

1. Clonar el repositorio:

   ```bash
   git clone https://github.com/Gilxeum/Rocket_Boost_3D.git
   ```

2. Abrir Unity Hub.

3. Seleccionar **Add Project** y elegir la carpeta del repositorio.

4. Abrir el proyecto utilizando una versión compatible de Unity.

5. Comprobar que los paquetes y dependencias estén instalados.

6. Abrir la escena del menú principal y pulsar Play.

## 🎯 Objetivo del juego

El objetivo es controlar el cohete, superar los obstáculos, enfrentarse a los enemigos y llegar a las plataformas de aterrizaje de cada nivel.

Será necesario administrar correctamente la propulsión, la munición y los puntos de vida para completar todos los niveles.

---

**Desarrollado por:** Gilxeum

**Proyecto:** Rocket Boost 3D
