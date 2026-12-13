# PulseDeck

Una utilidad minimalista de escritorio para Windows diseñada para detectar aplicaciones activas, automatizar tareas repetitivas mediante macros y ejecutar acciones rápidas integradas por módulos.

![License](https://img.shields.io/badge/license-MIT-black?style=flat-square)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-black?style=flat-square)
![Build](https://img.shields.io/badge/build-GitHub%20Actions-black?style=flat-square)

## Características principales

- **Detección inteligente de procesos:** Escanea en segundo plano las aplicaciones abiertas y activa automáticamente el perfil correspondiente.
- **Grabador y reproductor de macros:** Captura secuencias de teclado y ratón con intervalos precisos para reproducirlas con un solo atajo.
- **Interfaz minimalista:** Diseño limpio de bajo consumo centrado en la rapidez y la accesibilidad.

## Módulos integrados

### `[ROBLOX]`
Funciones de utilidad y consulta basadas en atajos de sistema y APIs públicas:

- **QuickExit (Salir):** Cierra el proceso del cliente de forma inmediata mediante combinación de teclas o botón rápido sin navegar por menús.
- **PlayerInspector (`GetValuesOfPlayer`):** Consulta información pública de cualquier usuario mediante su `@username` usando la API web oficial (avatar, ID de usuario y valor estimado del inventario/avatar público).
- **ServerMonitor (`ServerStatus`):** Muestra el estado en tiempo real de los servidores y servicios de la plataforma junto con la latencia de red.
- **MacroProfiles:** Permite asignar macros personalizados para acciones repetitivas dentro del juego.

## Compilación (GitHub Actions)

Este proyecto está configurado para compilarse directamente en la nube sin necesidad de instalar entornos pesados localmente:

1. Haz un **Fork** de este repositorio o crea uno nuevo con estos archivos.
2. Ve a la pestaña **Actions** en GitHub.
3. Ejecuta el flujo de trabajo `Build Windows Release`.
4. Descarga el archivo `.exe` compilado desde la sección **Artifacts** o **Releases**.

## Licencia

Distribuido bajo la licencia MIT. Consulta `LICENSE` para más información.
