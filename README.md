# VideoGames 2D & 3D — Ingeniería del Software IV

Proyecto académico en **Unity (C#)**. Incluye prácticas 2D/3D (físicas, animaciones, disparos) y un **juego final 2D**: un auto esquiva obstáculos (balas/vehículos) a través de **3 niveles** con **menú de selección de nivel** y **dificultad progresiva**.

## Objetivo
- Practicar **programación de físicas** (velocidad, gravedad, saltos, disparos), **detección de colisiones**, **UI de menú** y **diseño de niveles** en Unity.

## Principales funcionalidades
- Lógica de juego en **C#** separada por componentes.
- **Menú principal** con selección directa de niveles.
- **3 niveles** con aumento de dificultad.
- Control del vehículo, spawneo de obstáculos y sistema de vidas.
- Mecánicas de disparo y tiempos de recarga (donde aplica).
- Colisiones, físicas y feedback visual/sonoro básicos.

## Stack
- **Motor:** Unity
- **Lenguaje:** C#
- **Arte/Entornos:** propios en 3D; sprites 2D de estilo pixel para prototipos.

## Estructura sugerida
- `Assets/` — Scripts C#, escenas (Menu, Level1, Level2, Level3), prefabs y sprites.
- `ProjectSettings/` — Configuración del proyecto.
- *(Las carpetas de `Library/`, `Temp/`, etc. se excluyen con .gitignore.)*

## Cómo ejecutar
1. **Clonar** el repo.
2. Abrir con **Unity Hub** → *Open* → seleccionar la carpeta del proyecto.
3. Abrir la escena **`Menu`** y pulsar **Play**.
4. Para compilar: *File → Build Settings* → añadir **Menu**, **Level1**, **Level2**, **Level3** en *Scenes In Build* → **Build**.

## Controles (ajústalos si difieren)
- Movimiento: **← / →** o **A / D**
- Salto: **Space**
- Disparo: **Ctrl** o **Mouse0**

> Los bindings pueden variar según el Input Manager del proyecto.

## Lo que aprendí
- Implementar **físicas y colisiones** en 2D/3D con scripts modulares.
- Diseñar **progresión de dificultad** y **gestión de niveles** con menú.

## Créditos
Desarrollado como parte de **Ingeniería del Software IV**. Programación principalmente en **C#** y ensamblaje visual en **Unity**.
