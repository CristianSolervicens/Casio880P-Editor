# Casio FX-880P / FX-850P BASIC Editor for Windows

**[English](#english) · [Español](#español)**

![Casio FX-880P Program Editor connected to a COM port](docs/images/connected-toolbar.png)

## English

A Windows editor for **CASIO FX-880P** BASIC programs. Write programs on your PC and transfer them to and from the calculator through a serial (COM) port.

It was made for and used with the FX-880P. It should also work with the **FX-850P**, but that hasn't been tested. If you try it, please let me know.

**[⬇ Download the latest version](https://github.com/CristianSolervicens/Casio880P-Editor/releases/latest)** · **[📖 Help](https://github.com/CristianSolervicens/Casio880P-Editor/wiki/Help)**

### Features

- Syntax highlighting for Casio BASIC, with keywords put in uppercase automatically.
- Automatic line numbers, and renumbering that updates `GOTO`, `GOSUB`, `THEN`, `ELSE`, `RESTORE` and `RESUME`.
- Upload to and download from the calculator through a COM port.
- List of the calculator's 116 Scientific Library functions.
- Works offline. The editor is based on Monaco, the one used in Visual Studio Code, so you also get find (`Ctrl+F`) and bracket matching.

### Install

1. Download the `.zip` from the [latest release](https://github.com/CristianSolervicens/Casio880P-Editor/releases/latest) and extract the whole folder.
2. Run `Casio880PEditor.exe`.

You need Windows 10 or later, the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) and the [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

### Transfer programs

Choose the port, click **Connect**, and then:

| In the editor | On the calculator | Result |
|---|---|---|
| **Upload** | `LOAD "COM0:5,N,8,1"` | Sends the program from the PC to the calculator |
| **Download** | `SAVE "COM0:5"` | Receives the program from the calculator on the PC |

The [help](https://github.com/CristianSolervicens/Casio880P-Editor/wiki/Help) explains each step with screenshots.

### The adapter

I use a very basic adapter that I built from a small board sold on AliExpress for Arduino and ESP32 projects. It is simple to put together, so feel free to ask me for the details.

### Build from source

With the .NET 10 SDK on Windows:

```powershell
dotnet build Casio880PEditor.slnx
dotnet run --project Casio880PEditor
```

---

## Español

Un editor para Windows de programas BASIC para la calculadora **CASIO FX-880P**. Escribe los programas en el PC y transfiérelos hacia y desde la calculadora por un puerto serie (COM).

Está hecho para la FX-880P y se usa con ella. También debería funcionar con la **FX-850P**, pero no se ha probado. Si lo pruebas, cuéntame cómo te fue.

**[⬇ Descargar la última versión](https://github.com/CristianSolervicens/Casio880P-Editor/releases/latest)** · **[📖 Ayuda](https://github.com/CristianSolervicens/Casio880P-Editor/wiki/Ayuda)**

### Características

- Coloreado de sintaxis para Casio BASIC, con las palabras reservadas en mayúsculas automáticamente.
- Numeración automática de líneas, y renumeración que actualiza `GOTO`, `GOSUB`, `THEN`, `ELSE`, `RESTORE` y `RESUME`.
- Envío y recepción de programas por un puerto COM.
- Lista de las 116 funciones de la biblioteca científica de la calculadora.
- Funciona sin conexión a internet. El editor está basado en Monaco, el mismo de Visual Studio Code, por lo que también incluye búsqueda (`Ctrl+F`) y marcado de paréntesis.

![Biblioteca científica de la CASIO FX-850P/FX-880P](docs/images/library-sheet.png)

### Instalación

1. Descarga el `.zip` de la [última versión](https://github.com/CristianSolervicens/Casio880P-Editor/releases/latest) y extrae la carpeta completa.
2. Ejecuta `Casio880PEditor.exe`.

Necesitas Windows 10 o posterior, [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) y [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

### Transferir programas

Elige el puerto, haz clic en **Connect** y luego:

| En el editor | En la calculadora | Resultado |
|---|---|---|
| **Upload** | `LOAD "COM0:5,N,8,1"` | Envía el programa del PC a la calculadora |
| **Download** | `SAVE "COM0:5"` | Recibe en el PC el programa de la calculadora |

La [ayuda](https://github.com/CristianSolervicens/Casio880P-Editor/wiki/Ayuda) explica cada paso con capturas.

### El adaptador

Uso un adaptador muy básico que construí con una pequeña placa que venden en AliExpress para proyectos con Arduino y ESP32. Es muy simple de armar; pueden preguntarme libremente por los detalles.

### Compilar

Con el SDK de .NET 10 en Windows:

```powershell
dotnet build Casio880PEditor.slnx
dotnet run --project Casio880PEditor
```

---

## Contact / Contacto

If you use this program, I'd love to hear from you, and suggestions are welcome ;)

Si alguien más llega a usar este programa le agradeceré un correo, y también sugerencias de mejoras ;)

Cristian Solervicéns C. · cscornely@gmail.com

License / Licencia: [GPL-3.0](LICENSE.txt)
