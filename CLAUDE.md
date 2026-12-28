# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Windows-only WinForms app (`net10.0-windows`) for editing CASIO FX-880P BASIC programs and transferring them to and from the calculator over a serial (COM) port. The editor is Monaco hosted in WebView2. The README and wiki are in English and Spanish; commit messages are in Spanish; UI strings and code comments are in English.

## Commands

```powershell
dotnet build Casio880PEditor.slnx
dotnet run --project Casio880PEditor
.\download-monaco.ps1    # re-fetch Monaco 0.45.0; run from the repo root (relative output path)
```

There is no test project or lint configuration. `test-program.bas` is a sample program for trying the editor by hand. The build currently emits warnings for a WindowsBase version conflict (from WebView2), CS0108 and CS8602.

## Architecture

- `frmMain.cs`: all UI flow, including file operations, dirty state (`_isModified`), connect/upload/download and renumbering. Layout and shortcuts are in `frmMain.Designer.cs`.
- `MonacoEditor.cs`: `WebView2` subclass bridging C# and JavaScript.
- `wwwroot/editor.html`: the editor itself, i.e. language definition, theme, and Enter-key auto-numbering.
- `CasioSerialPort.cs`: serial protocol.
- `BasicLineNumbering.cs`: static, UI-free text functions for renumbering.

### C# / JavaScript bridge

- C# calls the globals `getEditorText`, `setEditorText` and `setAutoNumbering` through `ExecuteScriptAsync`. JavaScript posts `{type: 'initialized'}` and `{type: 'textChanged'}` back. `InitializeAsync` waits for `initialized`, so a JavaScript error before that message leaves the app stuck on "Initializing editor...".
- **There are two copies of the editor page.** `wwwroot/editor.html` is the one normally used. The HTML string in `MonacoEditor.GetMonacoHtml()` is a CDN fallback, loaded only if `editor.html` is missing from the output directory. They have diverged (language id, theme, keywords), so keyword or highlighting changes made only in `MonacoEditor.cs` have no visible effect.
- In `editor.html`, the tokenizer matches a whole word and looks it up in the `keywords` and `functions` arrays; add new words there. Include the `$` in names such as `LEFT$`, but not a trailing `#`, which has its own rule.
- `editor.html` uses the same arrays to uppercase reserved words once the cursor leaves them, and on `setEditorText`/`getEditorText`. Strings, comments and unquoted `DATA` values are skipped.
- `setEditorText` in `editor.html` suppresses `textChanged`, so C# code that replaces the text must set `_isModified` and call `UpdateTitle()` itself.
- Keys pressed in the page never reach the menu. `MonacoEditor.OnKeyDown` forwards any `ShortcutKeys` defined on a menu item, so new shortcuts need no extra code but take precedence over Monaco's own bindings.
- Use `GetTextAsync`/`SetTextAsync`. The synchronous `EditorText` property blocks on those tasks and can deadlock on the UI thread.
- `SaveFileAsync()` and `SaveFileAsAsync()` return `false` if the save failed or was cancelled; await them before discarding text. `Form1_FormClosing` sets `e.Cancel` before awaiting the save, then closes the form again.

### Monaco files

Monaco is vendored in `wwwroot/monaco-editor/` so the app works offline, and the csproj copies `wwwroot/**` to the output directory. The app registers its own language and doesn't use Monaco's `basic-languages`. `download-monaco.ps1` copies the whole `min` package, so running it brings those files back.

### Serial protocol

- 2400 baud, 8N1, no handshake, ASCII. This corresponds to `COM0:5,N,8,1` on the calculator.
- Directions are named from the PC's side: Upload = PC to calculator (`LOAD "COM0:5,N,8,1"` on the calculator); Download = calculator to PC (`SAVE "COM0:5,N,8,1"`).
- Sending: each line is trimmed and followed by `\r\r`, with a 200 ms delay per line, then an EOF byte selectable in the menu (Ctrl+Z by default, Ctrl+D, or none). The double CR and delays are deliberate, for the calculator's sake.
- Receiving: ends on a read timeout (10 s for the first line, 2 s afterwards) or an empty line with nothing left in the buffer. `ReadLine` is synchronous and blocks the UI thread.

### Line numbering

`RenumberProgram` works in two passes: it maps old to new line numbers, then rewrites the references after `GOTO`, `GOSUB`, `THEN`, `ELSE`, `RESTORE` and `RESUME`, including comma-separated lists (`ON X GOTO 100,200`). Keywords and line numbers are only recognized when separated by whitespace (`GOTO100` is not updated), and matching text inside strings and `REM` is rewritten too. Auto-numbering on Enter is implemented separately in JavaScript.
