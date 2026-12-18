# BOX 24 · F1 Manager 2024

**Windows x64 · Español · v1.1.0 · GPL v3**

Calcula los reglajes para la siguiente tanda a partir de las valoraciones de tus pilotos. Puedes alternar entre los 24 circuitos y los dos pilotos sin perder el progreso.

![BOX 24 con la segunda tanda del piloto 2 en Mónaco](docs/preview.png)

## Empezar a jugar

1. Abre **Releases** en GitHub y descarga **Box24-Setup.exe** para instalar o **Box24.exe** para uso portátil. Necesitas Windows de 64 bits, .NET Framework 4.6.2 o posterior y [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).
2. Abre el ejecutable. La versión 1.1.0 se distribuye sin firma digital.
3. Configura los nombres en **Editar equipo** y selecciona circuito y piloto. Copia los cinco valores en el juego o mueve los controles para reflejar el reglaje que ya probaste.
4. Al terminar la tanda, anota la confianza del juego (opcional) e introduce las valoraciones. Para «Malo», elige la flecha que va desde tu marca hacia la zona azul. Si no conoces la dirección, deja «Sin datos».
5. Pulsa **Calcular siguiente tanda**. Los valores en blanco son los nuevos ajustes. Los números en verde indican los valores anteriores que cambiaron.

Puedes deshacer la última tanda o reiniciar el piloto del circuito activo. Las recomendaciones son estimaciones. El programa funciona sin conexión y los cambios se introducen a mano en el juego.

## Comparativa

**Comparar pilotos** muestra las mejores tandas del circuito activo. **Recuperar mejor** carga los cinco ajustes con mayor confianza registrada sin borrar tu historial. Si faltan porcentajes, puedes escribirlos directamente en el historial. Los nombres se comparten entre circuitos.

## Instalación y actualizaciones

Cierra la versión anterior antes de instalar. El instalador crea un acceso en Inicio y guarda la aplicación en `%LOCALAPPDATA%\Programs\Box24`. Para desinstalar, cierra la aplicación y elimina ese directorio y el acceso de Inicio. Los datos se conservan aparte.

Para comprobar automáticamente las versiones privadas al abrir el programa, instala [GitHub CLI](https://cli.github.com/) en la ruta predeterminada de 64 bits y usa `gh auth login` con una cuenta que pueda leer Rimantico/box24. La comprobación usa `gh release view` y la descarga usa `gh release download`. Si aceptas una actualización, se verifica el instalador con SHA256SUMS.txt antes de ejecutarlo. La suma comprueba la integridad del archivo y no sustituye una firma digital. Sin GitHub CLI, pulsa **Buscar actualizaciones** y abre la página de versiones en el navegador.

## Guardado y copias

Al migrar se conserva el original en `reglajes.json.pre-1.1`.

Pulsa **Abrir carpeta de datos** para acceder a `%LOCALAPPDATA%\Box24`. El archivo `reglajes.json` contiene tus tandas, los ajustes actuales y la última selección. La copia `reglajes.json.bak` conserva el estado anterior al último cambio.

Para trasladar tu progreso, cierra BOX 24 y copia el JSON a la misma carpeta del otro ordenador. Guarda una copia del archivo de destino antes de sustituirlo.

## Compilar y probar

Desde la raíz del proyecto en PowerShell para Windows x64, con .NET Framework 4.8 y WebView2 Runtime instalados, ejecuta estos comandos.

```powershell
.\build.ps1
.\test.ps1
```

La compilación descarga Microsoft.Web.WebView2 1.0.2903.40 desde NuGet, comprueba el SHA-256 y genera `build\Box24.exe`, `build\Box24-Setup.exe` y `build\SHA256SUMS.txt`. Para usar una copia local del paquete, ejecuta `.\build.ps1 -Package C:\ruta\sdk.zip`.

La prueba abre dos veces una copia aislada del ejecutable. Comprueba el guardado en Mónaco, la separación entre pilotos y la función de deshacer. Genera una captura en `build\preview.png`.

## Código y licencia

El instalador está en `setup.cs` y las actualizaciones en `updates.cs`. El programa de escritorio está en `app.cs`. La interfaz, el motor y los reglajes están en `app.html`. BOX 24 adapta [F1M Setup de alexxmsh](https://github.com/alexxmsh/f1msetup) con interfaz española, historial, comparación de cambios y almacenamiento local. Modificado el 18 de diciembre de 2026.

El código se distribuye bajo [GPL v3](LICENSE). Las bibliotecas de WebView2 se distribuyen con su [licencia](third-party/LICENSE.txt) y [avisos](third-party/NOTICE.txt). Proyecto independiente sin afiliación oficial con Formula 1 ni Frontier Developments.

