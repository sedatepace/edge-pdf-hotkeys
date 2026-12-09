<p align="center">
  <img src="design/icons/icon-4-final.png" width="96" alt="Icono de Edge PDF Hotkeys">
</p>

<h1 align="center">Edge PDF Hotkeys</h1>

<p align="center">
  <a href="README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ja.md">日本語</a> · <a href="README.zh-CN.md">简体中文</a> · <b>Español</b>
</p>

<p align="center">
  ¿Lees un PDF en Microsoft Edge? Cambia de herramienta con <b>una sola tecla numérica</b> en lugar de ir a buscar el ratón.
</p>

<p align="center">
  <a href="https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe"><b>⬇ Descargar (instalador)</b></a> ·
  <a href="#uso">Uso</a> ·
  <a href="#solución-de-problemas">Solución de problemas</a>
</p>

---

| Tecla | Herramienta | Al pulsar otra vez la misma tecla |
| :-: | ---- | ------------------------ |
| `1` | Resaltador | Abre el menú de colores → púlsala una vez más para cerrarlo |
| `2` | Lápiz | Abre el menú de color y grosor → púlsala una vez más para cerrarlo |
| `3` | Borrador | — |

Si hay un menú abierto y pulsas la tecla de otra herramienta, el menú se cierra y se cambia a esa herramienta.

- **Instálalo o simplemente ejecútalo** — Usa el instalador, o descarga un único EXE y ejecútalo. En ambos casos se queda en la bandeja del sistema.
- **Solo funciona en el visor de PDF de Edge** — En cualquier otro programa no se toca ninguna tecla. En las páginas web normales de Edge, el número que pulsaste se deja pasar tal cual.
- **No interfiere con los campos de texto** — Si el cursor está en la barra de direcciones, en un cuadro de búsqueda o en cualquier otro campo de texto, el número se escribe como siempre.
- **No registra lo que escribes** — Los atajos que elegiste se registran en Windows solo mientras una ventana de Edge está en primer plano. Nunca se ve ninguna otra tecla.
- **No hace clic por coordenadas** — Los botones de las herramientas se localizan por su ID mediante Windows UI Automation, así que el tamaño de la ventana y la escala de la pantalla no influyen.
- **Sin permisos de administrador** — Se instala y se ejecuta solo para el usuario actual.
- **Nada sale de tu PC** — El contenido de los PDF, la configuración y el historial de uso no se envían a ningún sitio. Internet solo se usa para consultar en GitHub si hay una versión nueva y descargarla (se puede desactivar).

> La interfaz de la aplicación está en inglés, coreano, japonés, chino simplificado y español. Sigue el idioma de Windows y puedes cambiarlo en la ventana de configuración.

## Requisitos

- Windows 10 / 11 (x64)
- Microsoft Edge (visor de PDF integrado)

## Instalación

Los enlaces de abajo descargan directamente la última versión. Si no sabes cuál elegir, usa el **instalador**.

| Descarga | Tamaño | Descripción |
| -------- | ---- | ----------- |
| **[⬇ Instalador](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe)** | unos 65 MB | **Para la mayoría.** Instala la aplicación, la añade al menú Inicio y la configura para que se ejecute al iniciar Windows. |
| [⬇ EXE de ejecución directa](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys.exe) | unos 70 MB | Sin instalar y sin descomprimir nada. Haz doble clic en el archivo descargado y se ejecuta. La configuración se guarda en `%APPDATA%\EdgePdfHotkeys`. |
| [⬇ Portable](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-portable.zip) | unos 65 MB | Se usa sin instalar. La configuración se queda en la carpeta donde lo descomprimiste. |

Si ya tienes [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) y prefieres el portable ligero de aproximadamente 1 MB (`…-portable-lite.zip`), o si necesitas una versión anterior, descárgalos desde [Releases](https://github.com/sedatepace/edge-pdf-hotkeys/releases). Los demás archivos pesan más de 65 MB porque incluyen el entorno de ejecución de .NET, así que no hay que instalar nada más.

¿Es tu primera vez? Descarga y ejecuta el **instalador** → cierra la ventana de configuración que se abre al terminar → abre un PDF en Edge y pulsa `1` `2` `3` en la fila de números de la parte superior del teclado.

Este es un proyecto personal sin certificado de firma de código, así que el navegador puede mostrar una advertencia al descargarlo y Windows puede mostrar otra la primera vez que lo ejecutes. Consulta [Si aparece una advertencia](#si-aparece-una-advertencia).

### Instalador

1. Ejecuta el archivo descargado `EdgePdfHotkeys-setup.exe`. No pide permisos de administrador.
2. **Ejecutar automáticamente al iniciar Windows** viene marcado de forma predeterminada. Desmárcalo si no lo quieres y haz clic en instalar.
3. La aplicación se inicia cuando termina la instalación. Si es la primera vez que la instalas, la ventana de configuración se abre una vez.

La aplicación se instala en `%LOCALAPPDATA%\Programs\EdgePdfHotkeys`. La configuración está en `%APPDATA%\EdgePdfHotkeys`.

### EXE de ejecución directa

Haz doble clic en el archivo descargado `EdgePdfHotkeys.exe`. La ventana de configuración se abre una vez en la primera ejecución.

Si piensas seguir usándolo, mueve el archivo a una carpeta que no vayas a vaciar (por ejemplo, `Documentos`) antes de ejecutarlo. Si **Ejecutar al iniciar Windows** está activado y borras el archivo de la carpeta **Descargas**, dejará de iniciarse automáticamente.

### Portable

1. Descomprímelo en cualquier carpeta (por ejemplo, `Documentos\EdgePdfHotkeys` o una unidad USB).
2. Ejecuta `EdgePdfHotkeys.exe`. La ventana de configuración se abre una vez en la primera ejecución.

El archivo `portable.txt` de la misma carpeta indica que es la versión portable. Mientras ese archivo esté ahí, la configuración (`settings.json`) se guarda junto al EXE, así que se mueve con la carpeta.

Uses la opción que uses, aparece un icono (tres barras amarillas y grises) en la bandeja, en la parte inferior derecha de la barra de tareas. Si no lo ves, haz clic en el `^` que está a la izquierda del reloj para mostrar los iconos ocultos.

### Si aparece una advertencia

Como no hay certificado de firma de código, es posible que veas dos advertencias. Continúa solo si el archivo proviene de un enlace de este repositorio. Si lo obtuviste en cualquier otro sitio, no lo ejecutes.

- **Al descargar** — Si el navegador bloquea el archivo porque "no se descarga habitualmente", abre la lista de descargas, haz clic en `…` en ese archivo y elige **Conservar**. El texto exacto depende del navegador y de su versión.
- **En la primera ejecución** — Si aparece una ventana azul que dice "Windows protegió su PC", haz clic en **Más información → Ejecutar de todas formas**.

Para comprobar que tu archivo coincide con el de la versión publicada, ejecuta el comando de abajo y compara el resultado con la línea del mismo nombre de archivo en [SHA256SUMS.txt](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/SHA256SUMS.txt) (da igual que esté en mayúsculas o minúsculas).

```powershell
Get-FileHash .\EdgePdfHotkeys-setup.exe -Algorithm SHA256
```

Los archivos de cada versión se compilan a partir del código de este repositorio con [GitHub Actions](https://github.com/sedatepace/edge-pdf-hotkeys/actions), no en un PC personal.

## Uso

<p align="center">
  <img src="design/promo/toolbar-guide.png" width="640" alt="La barra de herramientas de PDF de Edge, con el botón que pulsa cada tecla numérica">
</p>

1. Abre un archivo PDF en Edge.
2. Con la barra de herramientas de dibujo visible, pulsa `1` `2` `3`.

Haz **clic derecho** en el icono de la bandeja para ver este menú.

| Menú | Qué hace |
| ------------------- | ------------ |
| Activado | Desmárcalo para desactivar los atajos por un tiempo |
| Configuración… | Abre la ventana de configuración. Hacer doble clic en el icono de la bandeja hace lo mismo |
| Abrir el archivo de configuración | Abre el archivo de configuración en el Bloc de notas (opciones avanzadas, como los ID de los botones) |
| Volver a cargar la configuración | Aplica los cambios que hayas hecho a mano en el archivo de configuración |
| Ejecutar al iniciar Windows | Si está marcado, la aplicación se inicia cuando inicias sesión |
| Buscar actualizaciones | Comprueba al momento si hay una versión nueva |
| Acerca de | Muestra la versión, tus atajos actuales, la licencia y enlaces al código fuente y a las notas de la versión |
| Reiniciar / Salir | Reinicia o cierra la aplicación |

### Ventana de configuración

- **Atajos** — Haz clic en una casilla y pulsa la tecla que quieras. **Restablecer valores predeterminados** vuelve a `1` `2` `3`.
- **Ejecutar al iniciar Windows**, **Avisos de nueva versión** — Interruptores que activas y desactivas.
- **Idioma** — Elige el idioma de la aplicación. De forma predeterminada sigue el de Windows. La aplicación se reinicia al guardar el cambio.
- **Guardar** aplica los cambios al momento. **Guardar y reiniciar** guarda y luego reinicia la aplicación.

Si mueves el EXE a otra carpeta, la entrada de inicio automático se actualiza con la nueva ubicación la próxima vez que lo ejecutes.

### Editar el archivo de configuración a mano

Normalmente basta con la ventana de configuración. El archivo de configuración es `%APPDATA%\EdgePdfHotkeys\settings.json` para el instalador y el EXE de ejecución directa, y `settings.json` junto al EXE para la versión portable.

```json
{
  "CheckForUpdates": true,
  "Language": "auto",
  "Hotkeys": [
    { "Name": "Highlighter", "Keys": "1", "AutomationId": "highlight", "MenuAutomationId": "highlight-button-split" },
    { "Name": "Pen",         "Keys": "2", "AutomationId": "ink",       "MenuAutomationId": "ink-button-split" },
    { "Name": "Eraser",      "Keys": "3", "AutomationId": "erase",     "MenuAutomationId": null }
  ]
}
```

- `Name` — Un nombre propio para el atajo. Mientras sea uno de los nombres predeterminados, la aplicación lo muestra en su idioma.
- `Keys` — Se escribe como `1`, `F2`, `Alt+1`, `Ctrl+Shift+H`. `1` es la tecla de la fila de números de la parte superior del teclado. Para el teclado numérico de la derecha, escribe `NumPad1`.
- `AutomationId` — El ID del botón de herramienta de Edge que se va a pulsar. Normalmente no hace falta cambiarlo.
- `MenuAutomationId` — El ID del botón de menú que se abre al pulsar otra vez la misma tecla. `null` significa que no se hace nada.
- `CheckForUpdates` — Ponlo en `false` para dejar de buscar versiones nuevas.
- `Language` — El idioma de la aplicación: `auto` (el de Windows), `en`, `ko`, `ja`, `zh-CN` o `es`.

Después de editarlo, elige **Volver a cargar la configuración** en el menú de la bandeja. Si borras el archivo, se vuelve a crear con los valores predeterminados la próxima vez que se inicie la aplicación.

## Actualizaciones

Cuando sale una versión nueva, una ventana te pregunta si quieres instalarla. Funciona igual con el instalador, el EXE de ejecución directa y la versión portable.

1. Haz clic en **Aceptar**. Si hiciste clic en **Cancelar**, puedes instalarla más tarde desde **Instalar la nueva versión vX.Y.Z** en el menú de la bandeja.
2. La nueva versión se descarga y se comprueba con `SHA256SUMS.txt`; después se sustituye el ejecutable y la aplicación se reinicia. Tu configuración se conserva.
3. Si el hash no coincide o algo falla por el camino, no se instala nada y el archivo original queda como estaba.

Si el EXE está en una carpeta en la que no puedes escribir, como `Program Files`, se abre la página de descarga en lugar de instalarse automáticamente.
En ese caso, descarga el archivo nuevo, elige **Salir** en el menú de la bandeja y sobrescribe `EdgePdfHotkeys.exe`.
Con la versión del instalador también puedes descargar el nuevo `EdgePdfHotkeys-setup.exe` e instalar de nuevo. Tu configuración se conserva.

Buscar una versión nueva consiste únicamente en pedir a GitHub la información de la última versión. La solicitud solo lleva el nombre y la versión de la aplicación. No se envían ni el contenido de los PDF ni la configuración.
Para desactivarlo, apaga **Avisos de nueva versión** en la ventana de configuración o pon `CheckForUpdates` en `false` en el archivo de configuración. Los cambios se recogen en el [CHANGELOG](CHANGELOG.md) (en coreano).

## Solución de problemas

**Al pulsar una tecla no cambia la herramienta**
- Comprueba que la ventana de Edge está en primer plano, que hay una pestaña con un PDF abierta y que la barra de herramientas de dibujo está visible.
- Comprueba que **Activado** está marcado en el menú de la bandeja.
- Comprueba que pulsaste una tecla de la fila de números de la parte superior del teclado. Con la configuración predeterminada, el teclado numérico de la derecha no funciona.
- Si sigue sin funcionar, puede que una actualización de Edge haya cambiado la barra de herramientas. Usa **Buscar actualizaciones** en el menú de la bandeja y, si no hay una versión nueva, [abre una incidencia](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose) indicando tu versión de Edge (escribe `edge://version` en la barra de direcciones).

**Los números no se escriben**
- Si un número no se escribe en algún sitio donde debería, por favor [abre una incidencia](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose). Para detener los atajos por un tiempo, desmarca **Activado** en el menú de la bandeja.

**Aparece una notificación de que "otro programa está usando el atajo"**
- Otro programa registró antes la misma tecla. Elige una tecla distinta en la ventana de configuración.

## Desinstalación

**Versión del instalador** — En Configuración de Windows → Aplicaciones → Aplicaciones instaladas, quita **Edge PDF Hotkeys**. La entrada de inicio automático se elimina con ella, y se te pregunta si quieres borrar el archivo de configuración.

**Portable · EXE de ejecución directa**

1. Desmarca **Ejecutar al iniciar Windows** en el menú de la bandeja.
2. Elige **Salir** y borra la carpeta descomprimida (en el caso del EXE de ejecución directa, ese único archivo).
3. Si usaste el EXE de ejecución directa, borra también la carpeta de configuración `%APPDATA%\EdgePdfHotkeys`.

Lo único que se escribe en el registro es la entrada de inicio automático (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run\EdgePdfHotkeys`). Si una actualización falló a medias, puede quedar una carpeta temporal `%TEMP%\EdgePdfHotkeys-update`. Se puede borrar sin problema.

## Compilarlo por tu cuenta

Necesitas el [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
dotnet publish src/EdgePdfHotkeys -c Release -o dist
```

Para generar los mismos archivos que en una versión publicada (instalador, EXE de ejecución directa, zips portables, `SHA256SUMS.txt`), instala [Inno Setup](https://jrsoftware.org/isdl.php) y ejecuta lo siguiente. El resultado queda en `out/release`.

```powershell
powershell -ExecutionPolicy Bypass -File tools\package.ps1 -Version 0.1.0
```

| Carpeta | Contenido |
| ------ | -------- |
| `src/EdgePdfHotkeys/` | Código de la aplicación (C# / WinForms / [FlaUI](https://github.com/FlaUI/FlaUI)) |
| `tools/` | `dump-edge-uia.ps1`, un script de diagnóstico que lista los ID de los botones de la barra de herramientas de Edge, y `package.ps1`, que genera los archivos de la versión |
| `packaging/` | Script del instalador (Inno Setup) y el archivo que marca la versión portable |
| `design/icons/` | Original del icono y el script que lo genera |
| `design/promo/` | Imágenes para el README y para presentar la aplicación |
| `docs/planning/` | Documentos de la planificación inicial (en coreano) |
| `docs/RELEASING.md` | Cómo publicar una versión nueva (en coreano) |

## Licencia

[MIT](LICENSE) © 2026 sedatepace

Las licencias del software de código abierto que se distribuye con la aplicación (FlaUI y otros) están en [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Este es un proyecto personal no oficial, sin ninguna relación con Microsoft. Microsoft, Windows y Microsoft Edge son marcas comerciales de Microsoft Corporation.
