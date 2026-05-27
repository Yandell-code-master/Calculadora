# Konoha Calculator 🍃

Calculadora temática de **Konoha (Aldea de la Hoja)** de *Naruto Shippuden*. Construida en .NET 8 (Windows Forms) con sonidos reales extraídos de *Naruto Storm 4*, fuente temática y empaquetado como un único `.exe` autónomo.

---

## 📦 Descarga rápida

Solo descarga y ejecuta — **no requiere .NET Runtime**:

1. Ve a `C:\Users\Usuario\Desktop\KonohaCalculator\`
2. Haz doble clic en `KonohaCalculator.exe`
3. ¡Disfruta!

> El .exe pesa ~155 MB porque incluye todo .NET 8 en su interior (self-contained). La primera ejecución extrae los sonidos y la fuente a `%TEMP%\KonohaCalculator\` automáticamente.

---

## 🎮 Cómo usar

### Botones y funciones

| Botón | Función |
|-------|---------|
| `%` | Porcentaje |
| `CE` | Limpiar entrada actual |
| `C` | Limpiar todo |
| `←` | Retroceso (borrar último dígito) |
| `¹/x` | Inverso (1 / x) |
| `x²` | Cuadrado |
| `√x` | Raíz cuadrada |
| `+/-` | Cambiar signo |
| `+` `-` `x` `÷` | Operadores básicos |
| `0`–`9` | Dígitos |
| `.` | Punto decimal |
| `=` | Calcular resultado |

### Sonidos 🔊

- Cada tipo de botón reproduce un sonido diferente de *Naruto Storm 4*
- Botón 🔊/🔇 en la esquina superior derecha para activar o silenciar
- Al presionar `=` se reproduce el sonido especial *Jutsu*

### Atajos de teclado

| Tecla | Acción |
|-------|--------|
| `0`–`9` | Dígitos |
| `.` | Punto decimal |
| `+` `-` `*` `/` | Operadores |
| `Enter` o `=` | Calcular |
| `Escape` | Limpiar todo (C) |
| `Backspace` | Retroceso |

---

## 🛠️ Compilar desde el código fuente

### Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11 (por WinForms)

### Compilar y ejecutar

```bash
# Compilar
dotnet build

# Ejecutar
dotnet run --project DesktopApp/DesktopApp.csproj
```

### Publicar como .exe autónomo

```bash
# Self-contained: no necesita .NET Runtime (~155 MB)
dotnet publish -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:DebugType=None -p:DebugSymbols=false ^
  -o ./publish

# Framework-dependent: necesita .NET 8 Runtime (~500 KB)
dotnet publish -c Release -r win-x64 --self-contained false ^
  -p:PublishSingleFile=true ^
  -o ./publish-fd
```

El `.exe` publicado estará en `./publish/KonohaCalculator.exe`.

---

## 🎨 Temática

- **Colores**: Crema (fondo), verde hoja (botones de función), azul chakra (operadores), naranja Naruto (botón =)
- **Fuente**: *Ninja Naruto* (cargada desde recurso embebido)
- **Ícono**: Hoja de Konoha multi-resolución (16×16 a 256×256)
- **Sonidos**: 6 WAVs auténticos de *Naruto Shippuden: Ultimate Ninja Storm 4*

---

## 📁 Estructura del proyecto

```
DesktopApp/
├── DesktopApp.slnx              # Archivo de solución
├── DesktopApp/
│   ├── DesktopApp.csproj        # Proyecto .NET 8
│   ├── Program.cs               # Punto de entrada
│   ├── Form1.cs                 # Lógica principal + tema Konoha
│   ├── Form1.Designer.cs        # Diseñador de formularios
│   ├── Form1.resx               # Recursos del formulario
│   ├── Sounds/                  # 6 WAVs (Naruto Storm 4)
│   │   ├── numero.wav
│   │   ├── operador.wav
│   │   ├── funcion.wav
│   │   ├── clear.wav
│   │   ├── retroceso.wav
│   │   └── jutsu.wav
│   ├── Fonts/                   # Fuente Ninja Naruto
│   │   └── njnaruto.ttf
│   └── Resources/               # Ícono de la aplicación
│       └── icon.ico
├── AGENTS.md                    # Convenciones del proyecto
└── README.md                    # Este archivo
```

---

## 🧑‍💻 Tecnologías

- **.NET 8** (Windows Forms)
- **C#** con nullable reference types habilitados
- `SoundPlayer` para reproducción de WAV
- `PrivateFontCollection` para fuente embebida
- `PublishSingleFile` para distribución autónoma

---

## 📝 Notas

- Los sonidos y la fuente se extraen automáticamente a `%TEMP%\KonohaCalculator\` en la primera ejecución
- Si eliminas la carpeta temporal, se recreará al abrir la app nuevamente
- El ícono multi-resolución se muestra correctamente en la barra de tareas y la ventana

---

Hecho con 🍃 por un fan de Naruto
