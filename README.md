# Códice de Runas: El Despertar Arcano

Videojuego educativo 2D de fantasía compuesto por tres niveles progresivos desarrollados en **Unity (C#)** con exportación **WebGL** para navegador.

## Enlace al Build Web
- **Jugar en navegador (itch.io / GitHub Pages):** https://monseeeeevm-wq.itch.io/codicederunas

## Narrativa y Estructura
Eres un aprendiz de mago encargado de restaurar el **Núcleo Rúnico** del bosque antiguo:

1. **Nivel 1 — Exploración (El Claro del Aprendiz):** Tutorial interactivo paso a paso (moverse, activar el Cristal Guía, recolectar reliquias de maná y cruzar el Portal Rúnico). Margen de error alto y sin penalizaciones.
2. **Nivel 2 — Zona de Fuego (La Brecha de las Sombras):** Aparecen orbes con conceptos y afirmaciones en pantalla con distintos comportamientos (patrullaje, descenso y zigzag). El jugador apunta con el mouse y dispara munición limitada de maná solo a los objetivos correctos; al fallar se activa una **Recarga Educativa** con pista.
3. **Nivel 3 — Puzzle (El Circuito Rúnico):** Tablero lógico sin presión de tiempo donde el jugador rota e intercambia piezas rúnicas para conectar el flujo de energía desde el punto **A (Fuente)** hasta el punto **B (Núcleo)**, con pistas y validación visual/sonora.

> **Justificación de diseño (Nivel 3):** Conforme al instrumento de evaluación, el Nivel 3 prioriza el razonamiento lógico y causa-efecto sin temporizador punitivo ni límite estricto de movimientos; el tiempo transcurrido se registra únicamente como dato informativo en la pantalla de Fin del Nivel.

## Controles
- **Movimiento (Niveles 1 y 2):** `WASD` o `Flechas`
- **Interactuar (Nivel 1):** `E` o `Espacio`
- **Apuntar y Disparar (Nivel 2):** `Mouse` + `Clic Izquierdo` (o `Espacio`)
- **Rotar / Intercambiar Runas (Nivel 3):** `Clic Izquierdo` para rotar 90°, `Clic Derecho` para seleccionar e intercambiar dos piezas
- **Pausa (Todos los niveles):** `Esc` o botón `II` en el HUD

## Estructura de Carpetas
```text
CodiceDeRunas/
├── Assets/
│   ├── Art/
│   │   ├── Backgrounds/   # Logotipo y fondos de los 3 niveles
│   │   └── Sprites/       # Personaje, reliquias, orbes, proyectil y runas
│   ├── Audio/             # Música de fondo (BGM) y efectos (SFX) en WAV
│   ├── Editor/            # Generador automático de escenas en Unity
│   ├── Scenes/            # Splash, MainMenu y los 3 niveles
│   └── Scripts/
│       ├── Core/          # SaveSystem, AudioManager, SceneLoader, LevelStateController
│       ├── UI/            # Splash, MainMenu, Options, Credits, HUD
│       ├── Level1/        # Exploración y tutorial interactivo
│       ├── Level2/        # Zona de fuego, proyectiles y recarga educativa
│       └── Level3/        # Circuito rúnico y validación A -> B
├── .gitignore
├── GUIA_ARMADO_UNITY.md
└── README.md
```

## Cómo abrir el proyecto en Unity
1. Abrir **Unity Hub** y seleccionar **Add > Add project from disk** apuntando a la carpeta `CodiceDeRunas/`.
2. Usar **Unity 2021.3 LTS**, **2022.3 LTS** o **Unity 6** (plantilla 2D).
3. Si aún no están generadas las escenas en `Assets/Scenes/`, ir al menú superior de Unity:
   `Codice de Runas > Generar Todas las Escenas y Build Settings`.
4. Abrir `Assets/Scenes/SplashScene.unity` y presionar **Play**.

## Créditos y Licencias de Recursos
- **Programación y Diseño:** Autor del proyecto (C# / Unity Engine).
- **Audio (BGM y SFX):** Pistas `.wav` sintetizadas originalmente para este proyecto (**Licencia CC0 / Dominio Público**).
- **Sprites 2D y Fondos:** Sprites vectoriales/pixel-art generados originalmente para el proyecto y fondos/emblema rúnico generados para uso educativo sin fines de lucro.
