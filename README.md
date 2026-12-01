# 🧪 Protocolo de Contención: Memoria bajo presión

## Descripción del proyecto

**Protocolo de Contención: Memoria bajo presión** es un videojuego desarrollado en Unity con tecnología de realidad virtual (VR), orientado a la interacción, exploración y resolución de desafíos dentro de un laboratorio científico futurista.

El jugador asume el papel de un investigador encargado de mantener la estabilidad del laboratorio, recolectar muestras, resolver emergencias y completar diferentes pruebas antes de que se agote el tiempo disponible.

El proyecto utiliza el **XR Interaction Toolkit** para permitir la interacción con objetos mediante controles de realidad virtual. También incorpora el **XR Device Simulator**, que permite probar y desarrollar las mecánicas sin necesidad de disponer de un visor VR físico.

---

## 🎮 Modos de juego

### Modo Misión

El jugador dispone de 120 segundos para recolectar tres muestras de diferentes colores y colocarlas en sus respectivos recipientes.

Durante la partida se activan eventos secundarios que requieren la intervención del jugador:

- **Muestra azul:** activa una emergencia en el reactor. El jugador debe presionar el botón de emergencia antes de que termine la cuenta regresiva.
- **Muestra roja:** inicia una investigación. El jugador debe llevar una muestra desconocida a la zona de escaneo y posteriormente instalar un filtro de repuesto en el módulo de purificación.
- **Muestra verde:** activa un desafío de seguridad. El jugador debe localizar la terminal, introducir correctamente el código y completar el procedimiento de seguridad.

La victoria se consigue al entregar las tres muestras y resolver todas las misiones secundarias.

### Modo Memoria

El jugador debe observar una secuencia aleatoria de siete colores y recordar el orden en el que aparecen.

Después, debe recolectar las muestras y colocarlas en los recipientes correspondientes, respetando la secuencia mostrada.

- La secuencia cambia en cada partida.
- Las entregas correctas aumentan el progreso.
- Las entregas incorrectas activan una advertencia y un sonido de error.
- El jugador dispone de 180 segundos para completar el desafío.

---

## ⚙️ Funcionalidades principales

- Entorno de laboratorio científico futurista.
- Interacción con objetos mediante XR Interaction Toolkit.
- Agarre y manipulación de muestras.
- Detección de zonas de entrega mediante colliders.
- Temporizador de partida.
- Sistema de progreso y objetivos.
- Paneles de victoria y derrota.
- Eventos secundarios y desafíos interactivos.
- Terminal de seguridad con validación de código.
- Sistema de secuencia aleatoria para el modo Memoria.
- Mensajes dinámicos que orientan al jugador durante la partida.
- Efectos de sonido para interacciones, entregas, errores y eventos.
- Reinicio de partida y retorno al menú principal.
- Compatibilidad con XR Device Simulator para pruebas en computadora.

---

## 📦 Requisitos para ejecutar el proyecto

Antes de abrir el proyecto, instala las siguientes herramientas:

1. **Unity Hub:** para administrar e instalar versiones de Unity.
2. **Unity Editor:** utiliza la misma versión de Unity con la que fue desarrollado el proyecto.
3. **Git:** para clonar y administrar el repositorio.
4. **Git LFS:** para descargar correctamente los archivos multimedia de gran tamaño.

---

## 💻 Cómo clonar el proyecto en otra computadora

### 1. Instalar las herramientas

Instala Git desde:

https://git-scm.com/

Instala Git LFS desde:

https://git-lfs.com/

Instala Unity Hub desde:

https://unity.com/download

Después, desde Unity Hub, instala la versión de Unity utilizada en el proyecto.

### 2. Configurar Git LFS

Abre Git Bash y ejecuta:

```bash
git lfs install
```

Este comando configura Git LFS en la computadora.

### 3. Clonar el repositorio

Ubícate en la carpeta donde deseas guardar el proyecto.

Por ejemplo, para guardarlo en `E:\UnityGames`:

```bash
cd /e/UnityGames
```

Clona el repositorio:

```bash
git clone https://github.com/Sarax2477/ProtocoloDeContencionVR.git
```

Entra a la carpeta del proyecto:

```bash
cd ProtocoloDeContencionVR
```

### 4. Descargar los archivos grandes

Ejecuta:

```bash
git lfs pull
```

Esto descarga los archivos administrados mediante Git LFS, como determinados recursos multimedia.

### 5. Abrir el proyecto en Unity

1. Abre Unity Hub.
2. Selecciona **Add → Add project from disk**.
3. Busca la carpeta `ProtocoloDeContencionVR`.
4. Selecciona la carpeta raíz del proyecto, donde se encuentran `Assets`, `Packages` y `ProjectSettings`.
5. Abre el proyecto con la versión de Unity correspondiente.
6. Espera a que Unity termine de importar los recursos.

**Importante:** no es necesario crear un proyecto nuevo ni importar los Assets manualmente. El repositorio contiene la estructura completa del proyecto.

---

## 🔄 Cómo actualizar el proyecto desde GitHub

Si ya tienes el proyecto clonado y deseas descargar los cambios realizados desde otra computadora:

Abre Git Bash dentro de la carpeta del proyecto y ejecuta:

```bash
git pull
```

Después, actualiza los archivos grandes:

```bash
git lfs pull
```

Abre Unity y espera a que se actualicen los recursos.

---

## 📤 Cómo subir cambios al repositorio

Después de realizar modificaciones en Unity, puedes guardar los cambios en GitHub.

Desde Git Bash, dentro de la carpeta del proyecto:

```bash
git add .
```

Crea un commit:

```bash
git commit -m "Descripción de los cambios realizados"
```

Sube los cambios:

```bash
git push
```

Si trabajas desde otra computadora, recuerda descargar primero los cambios del repositorio antes de comenzar a modificar el proyecto.

---

## 👥 Trabajo en diferentes computadoras

El repositorio permite continuar el desarrollo del proyecto desde distintas computadoras sin tener que crear un nuevo proyecto de Unity ni exportar los Assets manualmente.

Para mantener el trabajo organizado:

- Descarga los cambios antes de comenzar.
- Evita modificar simultáneamente los mismos archivos desde diferentes computadoras.
- Guarda los cambios mediante commits descriptivos.
- No subas las carpetas temporales generadas por Unity, como `Library`, `Temp` o `Logs`.
- Conserva los archivos de configuración necesarios para que Unity pueda reconstruir el proyecto.

---

## 📁 Estructura general del proyecto

```text
ProtocoloDeContencionVR/
│
├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   ├── Materials/
│   ├── Models/
│   ├── Prefabs/
│   ├── Sounds/
│   ├── Textures/
│   └── UI/
│
├── Packages/
├── ProjectSettings/
├── .gitattributes
├── .gitignore
└── README.md
```

La estructura puede variar según la organización actual de los recursos dentro de Unity.

---

## 🎯 Objetivo del proyecto

Desarrollar una experiencia interactiva de realidad virtual que combine exploración, manipulación de objetos, resolución de problemas y desafíos de memoria dentro de un entorno científico.

El proyecto busca demostrar el uso de herramientas de realidad virtual en Unity, la implementación de mecánicas interactivas y la creación de una experiencia de juego funcional.

---

## 🔗 Repositorio

GitHub:

https://github.com/Sarax2477/ProtocoloDeContencionVR
