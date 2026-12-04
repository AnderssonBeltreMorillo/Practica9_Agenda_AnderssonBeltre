<div align="center">

# 📒 Práctica 9 — Agenda de Contactos con SQLite (.NET MAUI)

**Aplicación móvil multiplataforma con persistencia local en SQLite, operaciones CRUD completas, buscador en tiempo real y arquitectura MVVM**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![SQLite](https://img.shields.io/badge/SQLite-sqlite--net--pcl-003B57?style=for-the-badge&logo=sqlite&logoColor=white)](https://github.com/praeclarum/sqlite-net)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-arquitectura-mvvm--sqlite) • [Flujo CRUD](#-flujo-de-operaciones-crud) • [Módulos](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** para la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Implementa una **Agenda de Contactos** con almacenamiento persistente local en el dispositivo mediante **SQLite (`sqlite-net-pcl`)**, separando la interfaz de usuario, la lógica de negocio y el acceso a datos bajo el patrón **MVVM**.

---

## 🧭 Arquitectura MVVM + SQLite

```mermaid
flowchart TD
    V[Vistas XAML<br/>MainPage / Formulario] -->|DataBinding & ICommand| VM[ViewModels<br/>INotifyPropertyChanged]
    VM -->|Usa| CMD[Helpers / RelayCommand]
    VM -->|Solicita operaciones CRUD| SVC[Services<br/>DatabaseService]
    SVC -->|Mapea entidad| M[Models<br/>Contact]
    SVC -->|Consultas asíncronas| DB[(SQLite Local<br/>sqlite-net-pcl)]
```

---

## ⚡ Flujo de Operaciones CRUD y Búsqueda

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as Vista (XAML)
    participant VM as ViewModel
    participant SVC as DatabaseService
    participant DB as SQLite (Dispositivo)

    Usuario->>UI: Crea, edita, elimina o busca un contacto
    UI->>VM: Ejecuta Command / Actualiza SearchText
    VM->>SVC: Llama método async (Save / Delete / Get / Search)
    SVC->>DB: Ejecuta operación SQLiteAsyncConnection
    DB-->>SVC: Retorna resultado / lista actualizada
    SVC-->>VM: Devuelve registros
    VM-->>UI: Notifica cambios (ObservableCollection)
```

---

## 🧩 Componentes Implementados

| Capa | Carpeta / Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Modelo** | `Models/` | Define la entidad de contacto con atributos de SQLite (`[PrimaryKey, AutoIncrement]`, nombre, teléfono, correo, etc.). |
| **Servicios** | `Services/` | Gestiona la conexión `SQLiteAsyncConnection`, inicialización de tablas y métodos CRUD + búsqueda en tiempo real. |
| **ViewModels** | `ViewModels/` | Expone la colección observable de contactos, comandos de acción (`Add`, `Edit`, `Delete`, `Search`) y estado de la UI. |
| **Helpers** | `Helpers/` | Implementación de comandos (`RelayCommand` / `ICommand`) y utilidades de enlace. |
| **Vistas** | `MainPage.xaml` / `.cs` | Interfaz con listado de contactos, barra de búsqueda en tiempo real y controles CRUD. |

---

## 📁 Estructura del Proyecto

```text
Practica09_SQLite_AnderssonBeltre/
├── Helpers/                    # Comandos (ICommand / RelayCommand)
├── Models/                     # Entidad de contacto anotada para SQLite
├── Services/                   # Servicio de acceso a datos SQLite (CRUD)
├── ViewModels/                 # Lógica MVVM, estado y filtro de búsqueda
├── Platforms/                  # Configuración nativa (Android, iOS, Windows)
├── Resources/                  # Estilos, fuentes, colores e íconos
├── App.xaml / AppShell.xaml    # Configuración global y navegación
├── MainPage.xaml(.cs)          # Interfaz principal de la agenda
└── MauiProgram.cs              # Configuración de dependencias y servicios
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Paquete NuGet: `sqlite-net-pcl` (y `SQLitePCLRaw.bundle_green` si aplica).
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/Practica09_SQLite_AnderssonBeltre.git](https://github.com/AnderssonBeltreMorillo/Practica09_SQLite_AnderssonBeltre.git)
   cd Practica09_SQLite_AnderssonBeltre
   ```
2. Abrir la solución `.sln` en **Visual Studio 2022**.
3. Restaurar paquetes NuGet y recompilar (`Ctrl + Shift + B`).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)
