# Guía de Armado en Unity, Publicación WebGL y Avances

## 1. Abrir y generar todo en 1 clic
1. Abre **Unity Hub** -> **New Project** -> plantilla **2D (Built-in Render Pipeline)**, o agrega directamente la carpeta `CodiceDeRunas` desde **Add project from disk**.
   - Si creaste un proyecto nuevo en otra ubicación, copia dentro de su carpeta raíz las carpetas `Assets/`, `.gitignore`, `README.md` y este archivo.
2. Espera a que Unity compile los scripts (no debería aparecer ningún error en la **Console**).
3. En la barra superior de Unity haz clic en:
   **`Codice de Runas > Generar Todas las Escenas y Build Settings`**
4. Se crearán automáticamente las 5 escenas en `Assets/Scenes/`:
   - `SplashScene`
   - `MainMenuScene`
   - `Level1_Exploracion`
   - `Level2_ZonaDeFuego`
   - `Level3_Puzzle`
5. Presiona **Play** desde `SplashScene` para probar todo el flujo completo.

---

## 2. Exportar el Build WebGL (HTML5)
1. Ve a **File > Build Settings...**
2. Selecciona **WebGL** y haz clic en **Switch Platform**.
3. En **Player Settings > Publishing Settings**, cambia **Compression Format** a **Disabled** (o marca **Decompression Fallback**) para evitar errores al subirlo a GitHub Pages o itch.io.
4. Haz clic en **Build** y guarda la salida en una carpeta fuera de `Assets` (por ejemplo `WebBuild/`, que está ignorada por `.gitignore` si la nombras `Build/` o `Builds/`).
5. **Publicar en itch.io (recomendado):**
   - Comprime el contenido de la carpeta del build (donde está `index.html`, `Build/`, `TemplateData/`) en un `.zip`.
   - En itch.io crea un proyecto nuevo tipo **HTML**, sube el `.zip`, marca *"This file will be played in the browser"* y publica.
6. **Publicar en GitHub Pages:**
   - Sube el contenido del build a la rama `gh-pages` (o carpeta `/docs` en `main`) y activa Pages en **Settings > Pages**.

---

## 3. Plan de Commits y Avances Graduales (Lista de Cotejo)
La rúbrica evalúa **commits frecuentes y distribuidos en el tiempo** (no un solo commit final) y **3 avances con video**:

- **Avance 1 (0.30 pts):**
  - Haz commits iniciales: `.gitignore`, `README.md`, `Core/` y `Level1/`.
  - Graba video corto (1–2 min) mostrando el repositorio, el tutorial interactivo del Nivel 1, recolección de reliquias, portal y los 4 estados (`Jugar`, `Pausado`, `Fin del Nivel`, `Game Over`).
- **Avance 2 (0.35 pts):**
  - Haz commits agregando `UI/` (Splash, Menú Principal, Opciones, Créditos) y `Level2/` (objetivos con movimiento, munición en HUD, recarga educativa).
  - Graba video mostrando el Menú Principal, opciones de audio y jugando el Nivel 2.
- **Avance 3 (0.35 pts):**
  - Haz commits agregando `Level3/` (puzzle de circuito A -> B con pistas), `SaveSystem` funcionando y el enlace al Build WebGL publicado en `README.md`.
  - Graba video final probando el juego directamente en el navegador web.
