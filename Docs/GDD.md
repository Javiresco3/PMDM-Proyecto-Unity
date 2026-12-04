# Nombre del juego - Documento de diseño (GDD)

## 1. Ficha del juego

| Campo | Detalle |
| ------- | --------- |
| Título | Resc |
| Autor/a | Javier Búa Martínez |
| Género | Tower Defense / Estrategia / Habilidad |
| 2D / 3D | 2D |
| Plataformas | Windows |
| Versión de Unity y pipeline | Unity 6 - URP (Universal 2D) |
| Público objetivo y PEGI | Todos los públicos, PEGI 7 |
| Duración de una partida | 10 - 15 min / 3 - 5 min por nivel |
| Repositorio | <https://github.com/Javiresco3/PMDM-Proyecto-Unity> |
| Página de itch.io | |

## 2. Concepto

### Resumen

Resc es un videojuego estilo *Tower Defense* en 2D con vista cenital donde el jugador protege un altar arcano frente a oleadas de criaturas. La generación de maná no depende solo de derrotar enemigos, sino de hacer runas bajo presión de tiempo.

### Pilares de diseño

1. **Doble foco táctico:** Coordinar el posicionamiento estratégico de las defensas en el mapa mientras se resuelven secuencias rúnicas para mantener el flujo constante de maná.
2. **Respuesta inmediata (Game Feel):** Priorizar que cada acción ofrezca una respuesta audiovisual clara y satisfactoria.
3. **Progresión escalonada:** Introducir mecánicas, torres y comportamientos de enemigos de forma gradual nivel a nivel, garantizando una curva de aprendizaje justa.
4. **Accesibilidad en los controles:** Mantener una interacción limpia e intuitiva mediante ratón o teclado para evitar frustración mecánica.

### Referencias

* **Bloons TD:** La perspectiva cenital bidimensional, el desplazamiento de enemigos a lo largo de rutas predefinidas y la colocación estratégica de defensas en nodos con áreas de alcance delimitadas.
* **Runeomicon:** La ambientación arcana y la mecánica de resolver runas bajo presión de tiempo para obtener recursos mágicos.

### Qué lo hace diferente

Elimina los tiempos muertos típicos del género *Tower Defense*. En lugar de esperar a que se acumulen recursos, el jugador participa activamente: cuantas más secuencias rúnicas complete, más maná obtendrá para desplegar nuevas torres, aplicar mejoras o desatar habilidades de control de masas.

---

## 3. Historia y ambientación

### Premisa

Tras siglos de confinamiento, un antiguo hechicero oscuro resurge en las ruinas del Valle de Resc para reclamar su dominio mediante el poder de un monolito arcano. Al advertir su despertar, los reinos humanos organizan expediciones militares inmediatas para marchar sobre el santuario y destruir el obelisco antes de que recupere su fuerza total.

### Protagonista

El jugador encarna al hechicero oscuro resurgido. Desde su altar, canaliza energía rúnica para invocar esbirros, espectros y tótems sombríos que aniquilan a las tropas humanas invasoras a lo largo del sendero.

### Cómo se cuenta la historia

A través de breves textos introductorios al inicio de cada nivel que contextualizan el avance del ejército humano, la degradación visual del entorno hacia parajes cada vez más corruptos y pantallas de victoria o derrota con mensajes narrativos.

## 4. Jugabilidad

### Objetivo

Defender el monolito arcano situado al final del sendero evitando que las tropas invasoras agoten su salud a lo largo de las distintas oleadas de cada nivel.

### Bucle de juego

1. **Analizar la ruta:** Identificar por dónde avanzarán los enemigos en la oleada actual.
2. **Canalizar maná:** Completar patrones de runas en el altar para generar maná rápidamente.
3. **Desplegar y mejorar defensas:** Invocar esbirros y estructuras en las casillas adyacentes al camino y mejorar sus atributos.
4. **Intervención directa:** Utilizar habilidades activas de control o daño cuando la línea de defensa se vea desbordada o en situaciones estratégicas.
5. **Fin de oleada:** Evaluar bajas, recoger maná residual y preparar la siguiente fase.

### Condiciones de victoria y derrota

* **Victoria:** Completar con éxito todas las oleadas del nivel manteniendo al menos 1 punto de vida en el monolito.
* **Derrota:** Si la salud del monolito llega a 0 tras filtrarse demasiados enemigos.

### Progresión

* **Nivel 1:** Sendero de pradera abierta, invasores humanos básicos (aldeanos y milicia ligera), runas simples y esbirro oscuro básico de proyectil rápido.
* **Nivel 2:** Caminos bifurcados con terreno corrupto, tropas humanas con escudos y armaduras intermedias, runas de complejidad media, invocación de ralentización y habilidad activa de área (Nova de Hielo).
* **Nivel 3:** Múltiples accesos al monolito, asalto de la caballería pesada y el Comandante Real (jefe final), runas complejas y esbirros de daño masivo en área.

---

## 5. Mecánicas

| Mecánica | Descripción | Control | Nivel en el que aparece |
| --- | --- | --- | --- |
| **Invocación de esbirros oscuros** | Invocar criaturas y tótems defensivos en nodos del mapa gastando maná. | Clic izquierdo | Nivel 1 |
| **Forja de Runas** | Resolver secuencias rúnicas temporizadas (`Q-W-E-R`) en el panel lateral para generar maná. Un fallo bloquea el panel 2 segundos y cambia la secuencia. La longitud y recompensa aumentan con el nivel. | Teclado (`Q`, `W`, `E`, `R`) | Nivel 1 |
| **Mejora de atributos** | Incrementar daño, alcance o cadencia de una criatura invocada pagando maná. | Clic sobre unidad + interfaz | Nivel 2 |
| **Habilidad activa: Nova de Hielo** | Congela y ralentiza a los enemigos en un radio determinado durante unos segundos. | Tecla 1 o Clic HUD + Clic en mapa | Nivel 2 |
| **Habilidad activa: Tormenta Ígnea** | Daño masivo de fuego en área para despejar acumulaciones críticas de tropas. | Tecla 2 o Clic HUD + Clic en mapa | Nivel 3 |
| **Mejora y venta de esbirros** | Seleccionar una torre colocada muestra su círculo de alcance, permite subirla hasta nivel 3 mejorando alcance, cadencia y daño, o venderla recuperando el 70% de los recursos invertidos. | Clic izquierdo sobre torre + HUD | Nivel 1 |

## 6. Controles

| Acción | Teclado | Ratón |
| --- | --- | --- |
| **Canalizar Runa (Fuego / Hielo / Naturaleza / Arcano)** | `Q`, `W`, `E`, `R` | - |
| **Seleccionar / Colocar esbirro defensor** | - | Clic izquierdo |
| **Cancelar colocación / Deseleccionar** | `Escape` | Clic derecho |
| **Activar Nova de Hielo (Nivel 2)** | `1` | Clic en icono del HUD + Clic en mapa |
| **Activar Tormenta Ígnea (Nivel 3)** | `2` | Clic en icono del HUD + Clic en mapa |
| **Pausa / Menú** | `Escape` / `P` | Clic en botón de pausa |
| **Cancelar colocación / Deseleccionar torre** | `Escape` | Clic derecho o Clic fuera |

### Aprendizaje de controles

Al iniciar cada nivel se despliega un panel introductorio modal (`Panel_LevelIntro` / `LevelIntroUI`) que pausa el inicio de la primera oleada hasta que el jugador pulsa `¡Defender!`, contextualizando la historia del nivel y resumiendo los controles clave. Durante la partida, tanto la Forja de Runas (`Forja Rúnica (Pulsa Q-W-E-R)`) como la barra de invocación (`Invocar esbirros (Clic en hierba)`) incluyen etiquetas guía permanentes para reforzar el aprendizaje pasivo sin interrumpir el ritmo.

## 7. Niveles

### Nivel 1: Sendero del Valle de Resc

* **Objetivo:** Sobrevivir a las 4 oleadas de tropas humanas evitando que la salud del Monolito arcano (10 PV) llegue a cero.
* **Elemento nuevo:** Invocación de esbirros oscuros en cuadrícula (`1x1`) y canalización activa de secuencias rúnicas (`Q-W-E-R`) para sostener la generación de recursos.
* **Escena de Unity:** `Assets/_Project/Scenes/Level_01.unity` (o el nombre exacto de tu escena principal).
* **Duración y dificultad:** 2,5 - 3 minutos / Dificultad progresiva (4 oleadas deterministas en un mapa en serpentina de `20x12` unidades, con 4 segundos de descanso entre rondas y formaciones combinadas de vanguardia blindada y pelotones rápidos).
* **Contenido opcional:** Superar el nivel manteniendo intactos los 10 puntos de vida del Monolito.

### Nivel 2: Nombre

* **Objetivo:**
* **Elemento nuevo:**
* **Escena de Unity:**
* **Duración y dificultad:**
* **Contenido opcional:**

### Nivel 3: Nombre

* **Objetivo:**
* **Elemento nuevo:**
* **Escena de Unity:**
* **Duración y dificultad:**
* **Contenido opcional:**

## 8. Personajes y enemigos

### Personaje del jugador

* **El Hechicero de Resc (Representado por el Monolito Arcano):** Núcleo defensivo situado en el extremo derecho del sendero con **10 puntos de vida**. Si los invasores alcanzan su posición, le infligen daño directo; si su salud llega a 0, se produce la derrota.
* **Esbirro Básico (`Tower_Basic`):** Unidad defensiva equilibrada con coste de **50 recursos**, radio de detección de **2.6 unidades**, cadencia de **1.0 disparo/segundo** y proyectiles mágicos de **1 punto de daño**.
* **Esbirro Cazador (`Tower_Fast`):** Unidad ágil de largo alcance (**3.3 unidades**) con coste de **80 recursos**, alta cadencia (**2.0 disparos/segundo**) y proyectiles rápidos de **1 punto de daño**, especializada en interceptar exploradores veloces.
* **Tótem / Gólem Pesado (`Tower_Heavy`):** Estructura de alto impacto con coste de **120 recursos**, corto alcance (**2.2 unidades**), cadencia lenta (**0.6 disparos/segundo**) y proyectiles pesados de **5 puntos de daño**, diseñada para derribar caballeros blindados.

### Enemigos y obstáculos

* **Soldado Humano Básico (`Enemy_Human_Basic`):** Infantería estándar que avanza siguiendo la ruta marcada por waypoints (`WaypointPath`), orientando su sprite horizontalmente (`flipX`). Posee **6 puntos de vida**, velocidad media (`2.2`), inflige **1 punto de daño** al Monolito si llega al final y otorga **5 recursos** al ser abatido.
* **Explorador Humano Rápido (`Enemy_Human_Fast`):** Unidad ligera de alta velocidad (`3.8`) y baja resistencia (**4 puntos de vida**), diseñada para avanzar en pelotones compactos y rebasar defensas ocupadas. Inflige **1 punto de daño** al Monolito y otorga **4 recursos** al ser derrotada.
* **Caballero Pesado (`Enemy_Human_Tank`):** Tropa blindada de avance lento (`1.2`) y gran resistencia (**25 puntos de vida**). Encabeza las formaciones avanzadas como escudo frente a las torres con fijación de objetivo, inflige **3 puntos de daño** al Monolito si alcanza la meta y otorga **15 recursos** al ser eliminada.

## 9. Interfaz y flujo de pantallas

### Diagrama de flujo

`Menú Principal (MainMenu)` $\rightarrow$ `Introducción de Nivel (Panel_LevelIntro)` $\rightarrow$ `Oleada en curso (Combate, Forja de Runas e Invocación)` $\leftrightarrow$ `Menú de Pausa (Escape / P)` $\rightarrow$ `Descanso entre oleadas (4s)` $\rightarrow$ `Fin de partida (Panel Victoria o Panel Derrota con texto narrativo)` $\rightarrow$ `Reinicio de nivel o vuelta a MainMenu`

### HUD

La interfaz de partida (`MainCanvas`, escalada a `1920x1080` mediante *Scale With Screen Size*) utiliza paneles oscuros tipo cartel para garantizar la legibilidad sobre el terreno:

* **Panel Superior Izquierdo (`Panel_LeftHUD`):** Muestra los puntos de vida restantes del Monolito (`Txt_BaseHealth`) y el saldo de recursos disponibles (`Txt_Gold`), acompañado del botón de acceso rápido a pausa (`Btn_HudPause`).
* **Panel Superior Derecho (`Panel_RightHUD`):** Muestra la cuenta atrás previa a cada asalto y el progreso de rondas (`Txt_Wave`).
* **Panel Superior-Medio Derecho (`Panel_RuneForge`):** Situado en el lateral derecho justo debajo del contador de oleadas (`Panel_RightHUD`) para mantener despejada la zona central derecha donde se ubica el Monolito. Muestra la secuencia activa de 4 teclas (`Q`, `W`, `E`, `R`) con códigos de color elemental, barra de tiempo restante y aviso de bloqueo de 2.5 segundos ante pulsaciones erróneas.
* **Panel Inferior Central (`Panel_BottomHUD`):** Barra de selección con botones interactivos (`TowerSelectorUI`) para elegir entre los tres tipos de defensas (`Básico`, `Cazador`, `Tótem`), mostrando su coste en recursos y resaltando en verde la selección activa.
* **Interfaz en Espacio de Mundo (*World Space*):** Cada enemigo incorpora sobre su cabeza un `Canvas` local con un `Slider` de salud bicolor (verde/rojo) que se actualiza reactivamente al recibir daño.

### Menús

* **Menú Principal (`MainMenu.unity` / `MainMenuUI`):** Escena inicial del juego con el título de la obra, acceso directo al Nivel 1 (`Jugar`), panel informativo de controles (`Controles`) y cierre de aplicación (`Salir`).
* **Menú de Pausa (`Panel_Pause` / `PauseUI`):** Panel modal activable en cualquier momento de la partida mediante las teclas `Escape`, `P` o el botón del HUD; detiene la simulación (`Time.timeScale = 0`) y permite `Continuar`, `Reiniciar` el nivel o volver al `Menú Principal`.
* **Panel de Victoria (`Panel_Victory`):** Pantalla modal oscura superpuesta al completar todas las oleadas; detiene la simulación (`Time.timeScale = 0`) y ofrece los botones `Volver a jugar` y `Menú Principal`.
* **Panel de Derrota (`Panel_Defeat`):** Pantalla modal que se activa cuando la salud del Monolito llega a cero, bloqueando la interacción con el tablero y permitiendo reiniciar la partida o regresar al `Menú Principal`.
* **Panel Inferior Izquierdo (`Panel_TowerInspector`):** Panel contextual (`TowerActionUI`) que se despliega al hacer clic sobre una torre ya construida, mostrando su nivel, estadísticas actuales, botón de mejora (reactivo al saldo disponible) y botón de venta con reembolso.
* **Panel de Introducción de Nivel (`Panel_LevelIntro` / `LevelIntroUI`):** Ventana modal que aparece al cargar cada escena deteniendo la simulación (`Time.timeScale = 0`) hasta que el jugador pulsa `¡Defender!`; presenta el contexto narrativo del nivel y un resumen de las mecánicas disponibles.

## 10. Dirección de arte

### Estilo visual

Pixel Art 2D con perspectiva cenital (*Top-Down*) estandarizado a **16 PPU (Pixels Per Unit)**, filtrado **Point (no filter)** y sin compresión para conservar bordes nítidos sin difuminado.

### Paleta de colores

* **Entorno y camino:** Tonos naturales de pradera y tierra delimitados mediante Tilemaps para contrastar claramente la ruta transitable frente a las zonas de construcción.
* **Facciones:** Tonos cálidos y metálicos para las tropas humanas invasoras frente a tonos oscuros, púrpuras y destellos mágicos para el Monolito y los esbirros invocados.
* **Interfaz y feedback:** Rojo intenso (`#FF3B3B`) para alertas de derrota y daño, verde brillante (`#00FF20`) para salud activa y casillas construibles válidas, y amarillo dorado (`#FFD700`) para recursos y victoria.

### Tipografías

TextMeshPro (`TMP_Text`) configurado con fuente legible de alto contraste sobre fondos oscuros semitransparentes.

### Moodboard

Inspirado en juegos Pixel Art de fantasía oscura y estrategia cenital como *Kingdom Rush* (en su claridad de lectura de nodos y rutas) y *Vampire Survivors* / *Microfantasy* en la estética de sprites de 16x16.

### Justificación de la coherencia

Todos los paquetes gráficos seleccionados comparten la misma cuadrícula base de 16x16 píxeles y perspectiva cenital uniforme, evitando mezclas de resolución o ángulos de cámara incompatibles entre escenarios, personajes, proyectiles y UI.

## 11. Sonido y música

### Estilo musical

### Pistas de música

### Efectos de sonido

### Organización del audio

## 12. Efectos visuales y game feel

### Efectos visuales y partículas

* Efectos visuales procedentes de *Pixel Magic Sprite Effects* (`TimedEffect`): sello de invocación oscuro animado fotograma a fotograma (`VFX_SummonDark` mediante `Animator`) al desplegar esbirros, e impactos elementales diferenciados por tipo de ataque (`VFX_HitFire`, `VFX_HitArcane` y `VFX_HitRock`) que acompañan al enemigo golpeado a la altura del torso.
* Proyectiles diferenciados por rol (`Projectile_Magic`, `Projectile_Fast` y `Projectile_Heavy`) que persiguen dinámicamente la posición del objetivo fijado hasta impactar.
* Barras de vida flotantes por enemigo con actualización instantánea al recibir cada golpe.
* Textos flotantes en espacio de mundo (`FloatingText` / `GameFeelManager`):** Retroalimentación textual ascendente con desvanecimiento suave al abatir enemigos (`+5`, `+4`, `+15`), al canalizar secuencias rúnicas (`+8 Recursos`) sobre el Monolito y al subir de nivel una torre (`¡Nivel 2!`, `¡Nivel 3!`).

### Iluminación

Iluminación plana 2D (URP 2D) para garantizar máxima claridad visual en todo el mapa sin zonas oscuras que oculten enemigos o casillas.

### Cámara

Cámara ortográfica fija encuadrando la totalidad del sendero, las casillas construibles y el Monolito para ofrecer visión táctica completa sin necesidad de desplazamiento.

### Técnicas de game feel

* **Parpadeo reactivo de daño (`EnemyHitFlash`):** Cada impacto reduce la salud del enemigo y tiñe brevemente su sprite (`0.08s`) para confirmar visualmente el golpe sin depender exclusivamente del audio.
* **Textos flotantes en espacio de mundo (`FloatingText` / `GameFeelManager`):** Retroalimentación textual ascendente con desvanecimiento suave sobre el Monolito al canalizar secuencias rúnicas (`+8 Recursos`) y sobre las torres al subir de nivel (`¡Nivel 2!`, `¡Nivel 3!`).
* **Previsualización cromática en cuadrícula:** Al desplazar el cursor sobre el terreno (`FreeBuildController`), un indicador visual se encaja automáticamente en la baldosa (`1x1`) bajo el ratón y se tiñe de verde si la casilla está libre y hay recursos suficientes, o de rojo si está ocupada, pertenece al camino o falta saldo.
* **Feedback de Forja de Runas:** Cada pulsación correcta oscurece el nodo rúnico completado, el éxito otorga recursos inmediatos y el fallo tiñe de rojo las casillas durante los 2.5 segundos de bloqueo.
* **Fijación de objetivo (*Target Lock*) y orientación:** Las torres mantienen el foco sobre un mismo enemigo hasta abatirlo o hasta que abandona su radio de alcance, volteando su sprite horizontalmente (`flipX`) hacia el objetivo al igual que los enemigos según su sentido de marcha.

## 13. Recursos de terceros

| Recurso | Tipo | Autor | Licencia | Enlace | Dónde se usa |
| --------- | ------ | ------- | ---------- | -------- | -------------- |
| **Free RPG Tileset 16x16** | Gráfico (Tileset 2D) | Pipoya | Gratuito (Uso libre / TOS Pipoya) | <https://pipoya.itch.io/free-rpg-tileset-16x16> | Terrenos abiertos, caminos y vegetación en los niveles |
| **16x16 Free NPC Pack** | Gráfico (Sprites 2D) | Superdark | Gratuito / CC0 | <https://superdark.itch.io/16x16-free-npc-pack> | Tropas humanas invasoras (aldeanos, soldados, caballeros) |
| **Enchanted Forest Characters** | Gráfico (Sprites 2D) | Superdark | Gratuito / CC0 | <https://superdark.itch.io/enchanted-forest-characters> | Comandante / Caballero dorado (Jefe final humano) |
| **Microfantasy** | Gráfico (Sprites 2D) | 0x72 | CC0 (Dominio Público) | <https://0x72.itch.io/microfantasy> | Esbirros oscuros invocados como defensas del jugador |
| **16x16 Dungeon Tileset II** | Gráfico (Sprites 2D) | 0x72 | CC0 (Dominio Público) | <https://0x72.itch.io/dungeontileset-ii> | Monolito arcano central y criaturas adicionales |
| **Pixel Magic Sprite Effects** | Gráfico (VFX 2D) | FoozleCC | Gratuito (Uso en juegos) | <https://foozlecc.itch.io/pixel-magic-sprite-effects> | Proyectiles elementales, magias de runas e impactos |
| **6 Tracks Music Pack** | Audio (Música) | Alkakrab | Gratuito con atribución | <https://alkakrab.itch.io/6tracksmusipack> | Música de fondo en niveles y menús |

## 14. Declaración de uso de IA

### Herramientas utilizadas

* **Gemini (Google):** Asistente utilizado como apoyo de redacción, estructuración documental, soporte técnico puntual y generación guiada de código.
* **Extensión Continue** (en VS Code) conectada a la API de Google Gemini.

### Áreas de uso

* **Redacción y formalización del GDD:** Apoyo en la estructuración de la documentación y en la redacción formal de los conceptos, mecánicas y apartados de diseño definidos por el autor.
* **Código:** Generación de estructuras base de scripts, consultas de sintaxis, refactorización y depuración bajo las restricciones de rendimiento y arquitectura fijadas en `AGENTS.md`. A continuación se detalla cada script implementado con asistencia de IA y su rol:

| Script | Rol / Funcionalidad asistida |
| --- | --- |
| `WaypointPath.cs` | Gestión del array serializado de waypoints y renderizado de líneas de ruta con Gizmos en el editor. |
| `EnemyMovement.cs` | Desplazamiento frame a frame (`Vector3.MoveTowards`), orientación de sprite horizontal (`flipX`) y daño a la base al llegar a la meta. |
| `EnemySpawner.cs` | Temporizador de spawn a intervalos fijos, instanciación tipada de prefabs e inyección de la ruta en tiempo de ejecución. |
| `BaseHealth.cs` | Singleton del Monolito, gestión del daño recibido y disparo de eventos de fin de partida (`Action`). |
| `BaseHealthUI.cs` | Suscripción a eventos de salud para actualización reactiva del texto TextMeshPro sin sobrecargar el bucle `Update`. |
| `Tower.cs` | Detección perimetral de enemigos en rango mediante `Physics2D.OverlapCircle` con `ContactFilter2D` (sin asignación de memoria) y control de cadencia de disparo. |
| `Projectile.cs` | Persecución rectilínea hacia el objetivo asignado y aplicación de daño al colisionar. |
| `EnemyHealth.cs` | Control de puntos de vida del enemigo, recepción de impactos de proyectiles y destrucción controlada con eventos. |
| `EnemyHealthBar.cs` | Vinculación reactiva del Slider de salud en espacio de mundo (*World Space*) mediante eventos desacoplados, sin llamadas en bucle `Update`. |
| `EconomyManager.cs` | Gestión centralizada de recursos (oro), validación de transacciones y disparo de eventos de saldo. |
| `EconomyUI.cs` | Refresco reactivo del contador de oro en la interfaz mediante eventos C#, sin sobrecarga de polling. |
| `WaveManager.cs` | Control de flujo de rondas, lanzamiento concurrente de grupos mixtos por corrutinas, estados de oleada y balance de enemigos activos. |
| `WaveUI.cs` | Actualización basada en eventos del estado de oleadas, cuenta atrás y victoria en TextMeshPro. |
| `BuildManager.cs` | Singleton gestor del catálogo de torres, selección por índice, validación de saldo económico e instanciación sobre el mapa. |
| `TowerSlot.cs` | Prototipo inicial de casillas fijas construibles mediante eventos de ratón y retroalimentación visual de coste. |
| `FreeBuildController.cs` | Controlador global de construcción con ajuste automático a cuadrícula (`SnapToGrid`), validación física sin asignación de memoria (`OverlapCircle`) e indicador visual de baldosa bajo el cursor. |
| `TowerSelectorUI.cs` | Gestión reactiva de la barra inferior de selección de torres, actualización de etiquetas de coste y resaltado visual del botón activo. |
| `GameManager.cs` | Singleton de flujo de partida (`Playing`, `Victory`, `Defeat`), suscripción a condiciones de victoria/derrota, pausa y reinicio de escena. |
| `GameEndUI.cs` | Activación reactiva de los paneles de Victoria y Derrota y vinculación limpia de botones de reinicio. |
| `RuneForgeManager.cs` | Gestor de la mecánica diferencial de Forja de Runas (`Q-W-E-R`), temporizador de secuencia, bloqueo por fallo y recompensa de recursos. |
| `RuneForgeUI.cs` | Interfaz reactiva del panel lateral de runas con colores elementales, progreso de secuencia y barra de temporizador sin consultas en `Update`. |
| `PauseUI.cs` | Gestión reactiva del menú de pausa en partida (`Escape` / `P` / HUD) y botones de reanudación, reinicio y retorno al menú principal. |
| `MainMenuUI.cs` | Controlador de la escena de Menú Principal (`MainMenu`) para carga de nivel, panel de controles y salida limpia de la aplicación. |
| `TowerRangeIndicator.cs` | Renderizado del perímetro de alcance de la torre seleccionada mediante `LineRenderer` con buffer preasignado sin recolección de basura. |
| `TowerSelectionManager.cs` | Gestor Singleton de selección de torres colocadas, coordinación del indicador de rango y ejecución de mejoras y ventas. |
| `TowerActionUI.cs` | Panel contextual reactivo para mostrar estadísticas, mejorar atributos y vender esbirros colocados sin uso de `Update`. |
| `TimedEffect.cs` | Autodestrucción temporizada de efectos visuales mágicos instanciados sin consumo en `Update`. |
| `EnemyHitFlash.cs` | Parpadeo reactivo del sprite enemigo al recibir daño mediante corrutina con `WaitForSeconds` cacheado. |
| `FloatingText.cs` | Animación ascendente y desvanecimiento progresivo de textos informativos en espacio de mundo (*World Space*). |
| `GameFeelManager.cs` | Orquestador desacoplado de partículas de invocación y textos flotantes suscrito a eventos de construcción, mejora y runas. |
| `LevelIntroUI.cs` | Controlador del panel modal de introducción por nivel con pausa inicial, textos narrativos configurables por escena y resumen de controles. |

### Modificaciones y adaptaciones

* Todas las propuestas de redacción y estructuración han sido revisadas, filtradas y validadas por el autor para asegurar que reflejan fielmente el diseño previsto.
* Todo el código generado con asistencia de IA ha sido revisado, depurado y validado bajo la lista de comprobaciones de rendimiento de Unity (sin `GetComponent` en bucles, sin operadores de nulidad conflictivos y con gestión de memoria limpia), garantizando la capacidad de defenderlo y modificarlo en clase.

### Confirmación de recursos no generados por IA

* Se confirma que **ningún recurso gráfico, sprite, modelo 3D, textura, música, efecto de sonido ni efecto visual** ha sido generado mediante herramientas de inteligencia artificial generativa.
* Todos los assets de terceros empleados provienen de repositorios y autores que garantizan no usar IA en su creación, y cuentan con sus licencias correspondientes declaradas en la sección 13.

## 15. Aspectos técnicos

### Estructura del proyecto

Todo el contenido propio del desarrollo se centraliza bajo `Assets/_Project/` organizado por responsabilidades (`Scenes`, `Scripts/Core`, `Scripts/Combat`, `Scripts/Enemies`, `Scripts/UI`, `Prefabs/Combat`, `Prefabs/Enemies`, `Prefabs/UI`). Se establece un estándar de formato unificado mediante `.editorconfig`, y las directrices de arquitectura y restricciones para el desarrollo asistido quedan fijadas en `AGENTS.md`.

### Arquitectura del código

* **Patrón Singleton desacoplado:** Los gestores centrales (`GameManager`, `WaveManager`, `EconomyManager`, `BuildManager`, `BaseHealth` y `RuneForgeManager`) exponen una instancia estática controlada con limpieza en `OnDestroy()`.
* **Programación reactiva basada en eventos (`Action`):** Toda la interfaz (`BaseHealthUI`, `EconomyUI`, `WaveUI`, `GameEndUI`, `TowerSelectorUI`, `RuneForgeUI` y `EnemyHealthBar`) se suscribe a eventos C# en `Start` y se desuscribe estrictamente en `OnDestroy`, eliminando consultas repetitivas en `Update`.
* **Optimización de memoria y CPU:** Uso de `Physics2D.OverlapCircle` con `ContactFilter2D` y buffers preasignados (`Collider2D[]`) tanto en detección de enemigos (`Tower`) como en validación de cuadrícula de construcción (`FreeBuildController`) para garantizar cero recolección de basura (*zero GC Alloc*), prohibición de `GetComponent` o `Find` en bucles, y comprobaciones explícitas de nulidad sobre objetos de Unity.

### Paquetes de Unity

* **Universal Render Pipeline (URP 2D):** Renderizado 2D optimizado con ordenación por *Sorting Layers* (`Default`, `Gameplay`, `UI_World`).
* **Input System / Input Manager (Both):** Compatibilidad de lectura simultánea de teclado (`Q-W-E-R`) y puntero de ratón.
* **TextMeshPro (TMP):** Renderizado nítido de textos en pantalla.
* **Unity UI (uGUI):** Gestión de Canvas, Horizontal Layout Groups, Sliders y paneles modales.

### Guardado de datos

No se requiere persistencia en disco entre sesiones para el prototipo actual; el estado de la partida se reinicia limpiamente mediante `SceneManager.LoadScene`.

### Problemas técnicos y soluciones

* **Oclusión bidireccional entre torres y enemigos (Y-Sorting):** Al usar una capa fija superior para las torres, los enemigos que pasaban por debajo quedaban ocultos tras la base de la torre. Se solucionó configurando `Transparency Sort Mode: Custom Axis (0, 1, 0)` en el asset `Renderer2D` de URP e igualando el `Order in Layer` (`2`) en la capa `Gameplay` para torres, enemigos y el Monolito.

* **Superposición de renderizado entre escenario y personajes:** Los enemigos quedaban ocultos bajo las baldosas del camino; se resolvió definiendo las capas de ordenación `Default` (terreno) y `Gameplay` (entidades dinámicas) y forzando `Z = 0` en el punto de aparición.
* **Deformación del componente Slider en barras de vida y temporizadores:** Unity aplica por defecto una textura redondeada (`UISprite`) y márgenes internos pensados para un tirador (*Handle*); se resolvió eliminando el tirador, reseteando los márgenes de `Fill Area` a `0` y trabajando con rangos directos.
* **Obsolescencia de `OverlapCircleNonAlloc`:** En Unity 6 el método emite advertencia de obsolescencia; se migró a `Physics2D.OverlapCircle` con `ContactFilter2D` manteniendo cero asignaciones de memoria.
* **Bloqueo de lectura de ratón y alineación de cuadrícula:** En Unity 6 el nuevo paquete de entrada bloqueaba `Input.mousePosition`; se habilitó `Active Input Handling: Both` y se implementó redondeo por coordenadas (`SnapToGrid`) alineado con las baldosas del mapa (`Edit -> Snap All Axes`).

### Errores conocidos

Ningún error bloqueante conocido en la versión actual.

## 16. Diario de desarrollo

### 2026-10-09

* **Qué se ha hecho:** Creación del repositorio unido a Unity y de la ficha de juego.
* **Problemas surgidos:** Me costó unir Unity con GitHub en un repositorio.
* **Decisiones de diseño:** Ninguna.

### 2026-10-12

* **Qué se ha hecho:** Se hacen los puntos: concepto, historia y ambientación, jugabilidad y mecánicas.
* **Problemas surgidos:** Ninguno.
* **Decisiones de diseño:** Se adopta un modelo de Tower Defense 2D cenital (estilo Bloons) con un sistema de resolución de secuencias rúnicas para acelerar la generación de maná.

### 2026-10-22

* **Qué se ha hecho:** Selección y auditoría definitiva de los assets visuales y de audio. Actualización del GDD para alinear historia, enemigos humanos y defensas oscuras con los paquetes elegidos.
* **Problemas surgidos:** Se detectaron incongruencias de perspectiva (mezcla de vista lateral con cenital) en los borradores iniciales de assets; se resolvió unificando todo bajo estándar Top-Down de 16x16 libre de IA.
* **Decisiones de diseño:** Los mapas serán abiertos mediante el tileset de Pipoya y las defensas serán esbirros oscuros invocados estáticos para reforzar la temática del hechicero frente a los invasores humanos.

### 2026-10-23

* **Qué se ha hecho:** Configuración del entorno de desarrollo en Visual Studio Code. Creación de `AGENTS.md` para establecer las directrices de arquitectura y reglas para asistentes de IA, e integración de `.editorconfig` para estandarizar el formato de C#. Configuración de la extensión Continue conectada con la API de Gemini.
* **Problemas surgidos:** Comprender la gestión de claves de API en entornos de usuario del aula y la delimitación de permisos de la IA en scripts de Unity.
* **Decisiones de diseño:** Se adopta un flujo de trabajo con asistencia en editor sujeto a revisión estricta de código, prohibición de modificar archivos `.meta` externamente y commits previos de respaldo en Git.

### 2026-11-09

* **Qué se ha hecho:**
  * Limpieza estructural del repositorio, consolidación de subcarpetas en `Assets/_Project/` y configuración masiva de assets Pixel Art (PPU 16, Point Filter, sin compresión).
  * Implementación de `WaypointPath.cs` para serializar puntos de ruta y visualizarlos mediante Gizmos en el editor.
  * Implementación de `EnemyMovement.cs` con movimiento rectilíneo (`Vector3.MoveTowards`), orientación de sprite dinámica mediante `flipX` y daño al Monolito al finalizar el camino.
  * Generación del prefab `Enemy_Human_Basic` en `Assets/_Project/Prefabs/Enemies/`.
  * Creación de `EnemySpawner.cs` con instanciación periódica tipada e inyección de dependencias de la ruta sin búsquedas en ejecución.
  * Desarrollo de `BaseHealth.cs` con patrón de instancia y eventos desacoplados (`Action<int, int>`), junto a `BaseHealthUI.cs` para refresco reactivo de TextMeshPro.
  * Construcción del sistema de defensa básico: `Tower.cs` (detección mediante `Physics2D.OverlapCircleNonAlloc` sin recolección de basura) y `Projectile.cs` (persecución guiada y colisión).
* **Problemas surgidos:** Ninguno
* **Decisiones de diseño:** Ninguna

### 2026-11-10

* **Qué se ha hecho:**
  * Implementación de `EnemyHealthBar.cs` para el control reactivo del estado de salud sobre los enemigos mediante eventos (`OnHealthChanged`), desacoplado de ciclos `Update`.
  * Creación y configuración de un `Canvas` en modo World Space dentro del prefab `Enemy_Human_Basic`, eliminando componentes no requeridos (`GraphicRaycaster`) para optimizar el rendimiento.
  * Configuración y depuración visual de un `Slider` para representar la salud: supresión de la textura redondeada por defecto (`UISprite`), corrección de márgenes y desfases (*offsets*) en `Fill Area`, y ajuste de la jerarquía visual del fondo rojo (`Background`) y relleno verde (`Fill`).
  * Implementación de autoenlace defensivo de componentes y asignación de rangos enteros directos (`minValue = 0`, `maxValue = maxHealth`) para evitar problemas de precisión en decimales.
  * Implementación de `EconomyManager.cs` bajo patrón Singleton para la gestión de recursos (oro), control de transacciones (`CanAfford`, `SpendGold`) y disparo del evento reactivo `OnGoldChanged`.
  * Modificación de `EnemyHealth.cs` con el campo `goldReward` y llamada a `AddGold` al morir en combate, diferenciando la baja por defensas de la llegada al final del trayecto.
  * Implementación de `EconomyUI.cs` vinculado a TextMeshPro en el Canvas para la actualización reactiva del contador de oro en base a eventos, sin sobrecarga en `Update`.
* **Problemas surgidos:** Dificultad con la barra de vida para que apareciese como quería.
* **Decisiones de diseño:** Los enemigos no otorgan oro al alcanzar el Monolito, únicamente al ser destruidos por las defensas.

### 2026-11-13

* **Qué se ha hecho:**
  * Implementación de `WaveManager.cs` bajo patrón Singleton para el control secuencial de oleadas, gestión de intervalos de descanso (`timeBetweenWaves`) y máquina de estados (`WaveState`).
  * Definición de la clase serializable `Wave` para configurar individualmente tipo de enemigo, volumen por oleada y cadencia de spawn desde el Inspector.
  * Modificación de `EnemyHealth.cs` y `EnemyMovement.cs` para notificar al `WaveManager` la baja de enemigos activos tanto por combate como por llegada a la meta.
  * Implementación de `WaveUI.cs` para el refresco reactivo en TextMeshPro del número de oleada, cuenta atrás de descanso y fin de partida sin uso de `Update`.
  * Implementación de `BuildManager.cs` bajo patrón Singleton para gestionar el plano de torre seleccionada (`TowerBlueprint`), validar costes con `EconomyManager` e instanciar defensas en el mapa.
  * Implementación de `TowerSlot.cs` para casillas de invocación interactivas mediante eventos de ratón (`OnMouseEnter`, `OnMouseExit`, `OnMouseDown`), con feedback visual dinámico según disponibilidad de oro y bloqueo de casillas ocupadas.
  * Conversión de `Tower_Basic` y `TowerSlot` en prefabs reutilizables dentro de `Assets/_Project/Prefabs/Combat/`.
  * Implementación de `GameManager.cs` bajo patrón Singleton con máquina de estados (`Playing`, `Victory`, `Defeat`), conectado por eventos a `BaseHealth` y `WaveManager` para detectar el fin de partida y gestionar el reinicio limpio de la escena.
  * Implementación de `GameEndUI.cs` para mostrar de forma reactiva los paneles de Victoria y Derrota y enlazar los botones de reinicio sin consultas en `Update`.
  * Creación y configuración en `MainCanvas` de los paneles `Panel_Victory` y `Panel_Defeat` con bloqueo de raycast sobre el tablero de juego.
* **Problemas surgidos:** Me ocurría un error por intentar entrar a una propiedad privada.
* **Decisiones de diseño:**
  * Se establece una fase de preparación temporal fija entre rondas para dar margen al jugador a recuperarse y planificar defensas antes de la siguiente oleada.
  * Se ha implementado feedback cromático al pasar el cursor sobre cada casilla (verde si hay oro suficiente, rojo si falta oro) y bloqueo contra clics atravesando la interfaz de usuario (`IsPointerOverGameObject`).
  * Al alcanzarse la victoria o la derrota se pausa la simulación (`Time.timeScale = 0f`) y se bloquean los clics sobre las casillas del mapa, restableciendo la escala de tiempo de forma segura al reiniciar la escena.

### 2026-11-16

* **Qué se ha hecho:**
  * Reconstrucción de `MainCanvas` tras una eliminación accidental en la escena y conversión a Prefab de respaldo en `Assets/_Project/Prefabs/UI/MainCanvas.prefab` para evitar futuras pérdidas de configuración.
  * Creación de los paneles contenedores `Panel_LeftHUD` y `Panel_RightHUD` con estilo oscuro tipo cartel para mejorar el contraste y legibilidad de los contadores de vida, oro y oleadas sobre el terreno.
  * Actualización integral de las secciones técnicas y de diseño del GDD (secciones 7, 8, 9, 10, 12 y 15) reflejando la arquitectura actual del proyecto.
  * Corrección de capas de renderizado (`Sorting Layers`: `Default`, `Gameplay`, `UI_World`) y coordenada `Z = 0` para evitar que las tropas queden ocultas bajo las baldosas del terreno o el camino.
  * Refactorización de `WaveManager.cs` incorporando grupos serializados (`EnemyGroup`) ejecutados mediante corrutinas concurrentes (`activeSpawnRoutines`) para intercalar distintos tipos de enemigos simultáneamente dentro de una misma oleada.
  * Creación de las variantes de enemigos `Enemy_Human_Fast` (explorador rápido de baja salud) y `Enemy_Human_Tank` (caballero blindado lento de alta resistencia y recompensa).
  * Ampliación de `BuildManager.cs` para soportar un catálogo serializado de torres (`availableTowers`), selección por índice (`SelectTowerByIndex`) y notificación mediante el evento `OnSelectedTowerChanged`.
  * Implementación de `TowerSelectorUI.cs` para gestionar de forma reactiva la barra inferior de selección de esbirros en `MainCanvas`, actualizando costes y resaltado visual sin consultas en `Update`.
  * Creación de dos nuevas variantes de torres y proyectiles en `Assets/_Project/Prefabs/Combat/`: `Tower_Fast` (largo alcance y alta cadencia) y `Tower_Heavy` (alto daño de impacto contra blindados).
  * Ajuste de recorte y pivote de sprites compuestos en el Sprite Editor (gólem pesado y lobo rápido) para corregir cortes laterales y descentrados.
  * Implementación de `FreeBuildController.cs` con ajuste automático a cuadrícula (`SnapToGrid`) y ampliación de `BuildManager.cs` (`BuildTowerAtPosition`) para permitir la colocación de torres encajadas en cualquier baldosa válida del terreno (`1x1` unidades) mediante validación física (`Physics2D.OverlapCircle`) sobre capas bloqueadas (`BlockedZone` y `Towers`).
  * Alineación de todas las baldosas del mapa a coordenadas enteras (`Edit -> Snap All Axes`) e incorporación de indicador visual dinámico bajo el cursor que ilumina la casilla en verde o rojo según validez y saldo disponible.
* **Problemas surgidos:**
  * Eliminación accidental del `MainCanvas` durante ajustes de escena, solucionado estandarizando su guardado como Prefab.
  * Las tropas quedaban renderizadas por debajo del suelo y del camino; se solucionó separando las capas `Default` y `Gameplay` y forzando `Z = 0` en el punto de aparición.
  * Los sprites de mayor tamaño (`32x32` o `48x32`) aparecían cortados o descentrados al haberse recortado en cuadrícula fija de `16x16`; se resolvió ajustando sus rectángulos y pivotes en el Sprite Editor.
  * El nuevo sistema de entrada de Unity 6 bloqueaba `Input.mousePosition` inicialmente, y las baldosas del mapa presentaban desfases decimales; se resolvió activando `Active Input Handling: Both`, encajando el mapa a la cuadrícula (`Snap All Axes`) e integrando `SnapToGrid` en `FreeBuildController.cs`.
* **Decisiones de diseño:**
  * Se añaden fondos tipo estandarte/cartel bajo los textos del HUD superior para garantizar su lectura independientemente del color del terreno subyacente.
  * Se adopta un sistema de oleadas mixtas 100% prefijadas y deterministas con grupos concurrentes para permitir al jugador aprender los patrones de ataque y planificar sus defensas de forma estratégica.
  * Se establece un triángulo táctico entre defensas (equilibrada, rápida de largo alcance y pesada de alto daño) para responder a los tres arquetipos de enemigos en las oleadas mixtas.
  * Se sustituyen los pedestales fijos (`TowerSlot`) por construcción libre con ajuste a cuadrícula (*Grid Snapping*) en todo el terreno adyacente al camino, combinando la libertad táctica de *Bloons TD* con la precisión visual de casillas.

### 2026-11-17

* **Qué se ha hecho:**
  * Implementación de `RuneForgeManager.cs` bajo patrón Singleton para generar secuencias rúnicas aleatorias (`Q`, `W`, `E`, `R`) temporizadas (`5.5s`), otorgar recursos extra al completarlas en `EconomyManager` (`8` recursos) y aplicar penalización de bloqueo (`2.5s`) ante pulsaciones erróneas.
  * Implementación de `RuneForgeUI.cs` para renderizar de forma reactiva (sin uso de `Update`) el panel lateral de runas, colores elementales, barra de tiempo y estados de bloqueo.
  * Montaje de `Panel_RuneForge` en la zona superior-media derecha de `MainCanvas` (debajo de `Panel_RightHUD`) para no ocultar el Monolito situado en el centro-derecha del escenario, y guardado en el Prefab de interfaz.
  * Nivelación integral del Nivel 1 adaptada al mapa en serpentina (`20x12`): reducción de salud del Monolito a `10 PV`, ajuste del oro inicial a `85`, calibración de estadísticas de las 3 torres y los 3 enemigos, reducción de recompensas por baja (`5`, `4` y `15` recursos) y reestructuración de las 4 oleadas en `WaveManager` con tanques en vanguardia seguidos de pelotones rápidos.
* **Problemas surgidos:**
  * Desajuste inicial de centrado en las etiquetas `Text (TMP)` dentro de los contenedores de runas con `Horizontal Layout Group`, corregido estirando sus anclas al contenedor padre y centrando la alineación en TextMeshPro.
  * El panel de runas colocado inicialmente en el centro-derecha tapaba el Monolito; se reubicó debajo del panel de oleadas.
  * En las pruebas de nivelación, los tanques quedaban rezagados al salir detrás de los enemigos rápidos y el exceso de oro por baja restaba protagonismo a las runas; se resolvió invirtiendo el orden de salida en las oleadas 3 y 4 y recortando las recompensas por enemigo.
* **Decisiones de diseño:**
  * Si el temporizador de una secuencia rúnica expira sin completarse, se genera una nueva secuencia sin bloquear el panel, reservando el bloqueo de 2.5 segundos exclusivamente para fallos de pulsación activa (`Q-W-E-R`).
  * En las oleadas avanzadas, los caballeros pesados salen en primer lugar (`Delay 0`) para absorber el fuego de las torres con *Target Lock* mientras los exploradores rápidos los alcanzan y adelantan en la zona central del recorrido.
  * Se reducen las recompensas económicas por baja (`5`, `4` y `15`) para que la resolución activa de runas sea indispensable para financiar las defensas de la oleada final.

### 2026-11-30

* **Qué se ha hecho:**
  * Ampliación de `GameManager.cs` incorporando el estado `Paused`, lectura de teclas `Escape` y `P` mediante `UnityEngine.InputSystem.Keyboard`, evento `OnPauseChanged` y carga segura de la escena `MainMenu` restableciendo `Time.timeScale`.
  * Actualización de `GameEndUI.cs` para integrar botones de retorno al `Menú Principal` tanto en `Panel_Victory` como en `Panel_Defeat`.
  * Implementación de `PauseUI.cs` para controlar de forma reactiva el panel de pausa en partida (`Panel_Pause`) y su botón de acceso en el HUD (`Btn_HudPause`).
  * Implementación de `MainMenuUI.cs` y creación de la escena `MainMenu.unity` con botones de jugar, panel de controles y salida, registrando ambas escenas en `Build Profiles`.
  * Revisión y depuración de `Docs/GDD.md` eliminando duplicados en la sección de HUD y actualizando el diagrama de flujo de pantallas.
  * Ampliación de `Tower.cs` y `Projectile.cs` para soportar progresión de niveles (hasta nivel 3), escalado de alcance, cadencia y daño extra, cálculo de coste incremental de mejora y reembolso del 70% al vender.
  * Implementación de `TowerRangeIndicator.cs` (`LineRenderer` con array preasignado) y `TowerSelectionManager.cs` para inspeccionar torres colocadas en el tablero.
  * Migración de `FreeBuildController.cs` al nuevo `UnityEngine.InputSystem` (`Mouse.current`) e integración de selección de torres con clic izquierdo y cancelación con clic derecho o `Escape` (coordinado con `GameManager.cs`).
  * Implementación de `TowerActionUI.cs` y montaje de `Panel_TowerInspector` en `MainCanvas` para gestionar mejoras y ventas de forma reactiva.
* **Problemas surgidos:** Posible conflicto entre la tecla `Escape` para cerrar la inspección de una torre y `Escape` para abrir el menú de pausa; se resolvió dando prioridad a `TowerSelectionManager.DeselectTower()` en `GameManager.Update()`.
* **Decisiones de diseño:**
* Se centraliza el control de pausa en `GameManager` mediante máquina de estados para impedir que el menú de pausa se superponga a las pantallas de Victoria o Derrota y para bloquear automáticamente la interacción con el tablero y las runas mientras el juego está pausado.
* Se adelanta la mecánica de mejora y venta de torres al Nivel 1 para enriquecer las decisiones tácticas del jugador con la economía ajustada por runas, devolviendo el 70% de la inversión total (coste base más mejoras) al vender una unidad.

### 2026-12-01

* **Qué se ha hecho:**
  * Implementación de `TimedEffect.cs` y ampliación de `Projectile.cs` para instanciar destellos mágicos de impacto (`VFX_HitMagic`) procedentes de *Pixel Magic Sprite Effects*.
  * Implementación de `EnemyHitFlash.cs` en los prefabs de enemigos para generar parpadeo visual al recibir daño reutilizando un `WaitForSeconds` cacheado.
  * Implementación de `FloatingText.cs` y `GameFeelManager.cs`, junto al prefab en espacio de mundo `FloatingTextPopup` y el efecto de invocación `VFX_SummonDark`, para proporcionar feedback visual al construir, mejorar torres y completar secuencias rúnicas.
  * Ampliación de `TimedEffect.cs` y `Projectile.cs` para que los efectos de impacto sigan el desplazamiento del enemigo golpeado (`followTarget`) centrados en el torso (`followOffset`), y creación de animación fotograma a fotograma (`Animator` sin bucle) para el efecto de invocación `VFX_SummonDark`.
  * Actualización de `Tower.cs` para orientar horizontalmente (`flipX`) a los esbirros hacia su objetivo activo y soporte preparado para animaciones de ataque.
  * Actualización de las secciones 12, 14 y 16 de `Docs/GDD.md`.
* **Problemas surgidos:** Oclusión bidireccional entre torres y enemigos (Y-Sorting):** Al usar una capa fija superior para las torres, los enemigos que pasaban por debajo quedaban ocultos tras la base de la torre. Se solucionó configurando `Transparency Sort Mode: Custom Axis (0, 1, 0)` en el asset `Renderer2D` de URP e igualando el `Order in Layer` (`2`) en la capa `Gameplay` para torres, enemigos y el Monolito.
* **Decisiones de diseño:** Se completan todos los sistemas transversales de *game feel* en la escena y prefabs del Nivel 1 antes de duplicar la estructura base hacia los Niveles 2 y 3, evitando duplicar configuración manual en múltiples escenas.

### 2026-12-04

* **Qué se ha hecho:**
  * Ajuste del encuadre de `Main Camera` (`Orthographic Size` y desplazamiento vertical en Y) y ampliación de márgenes de terreno para evitar que `Panel_BottomHUD` cubra los tramos inferiores del sendero sin alterar las coordenadas del tablero ni la interfaz.
  * Incorporación de etiquetas descriptivas en `Panel_RuneForge` y `Panel_BottomHUD` para clarificar los controles de teclado y ratón durante el combate.
  * Ampliación de `GameManager.cs` con el estado `GameState.Intro` (`BeginIntro` / `EndIntro`) e implementación de `LevelIntroUI.cs` y `Panel_LevelIntro` en `MainCanvas` para mostrar la historia y mecánicas al inicio de cada nivel.
  * Incorporación de textos narrativos de desenlace en `Panel_Victory` y `Panel_Defeat` y actualización del Prefab `MainCanvas`.
* **Problemas surgidos:** Los tramos inferiores del camino quedaban parcialmente tapados por la barra inferior de selección de torres; se resolvió alejando ligeramente el zoom ortográfico de la cámara y desplazando su eje Y sin necesidad de modificar el mapa ni los waypoints.
* **Decisiones de diseño:** Se unifica la introducción narrativa y la guía rápida de controles en un único panel modal previo a la primera oleada configurable por escena, evitando tutoriales intrusivos paso a paso.

### AAAA-MM-DD

* **Qué se ha hecho:**
* **Problemas surgidos:**
* **Decisiones de diseño:**

## 17. Pruebas con jugadores

### Prueba 1

* **Tester y versión:**
* **Observaciones:**
* **Cambios realizados:**

### Prueba 2

* **Tester y versión:**
* **Observaciones:**
* **Cambios realizados:**

### Prueba 3

* **Tester y versión:**
* **Observaciones:**
* **Cambios realizados:**

## 18. Postmortem

### Aspectos positivos

### Dificultades y recortes

### Diferencias con la idea original

### Aprendizajes

### Conclusiones
