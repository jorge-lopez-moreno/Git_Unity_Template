# URJC – Plantilla Git + Unity 6 (Procesos de Desarrollo de Videojuegos)

Esta plantilla está preparada para **trabajo en equipo** con GitHub.

## ✅ Antes de empezar (Unity)
En Unity:
- **Edit → Project Settings → Editor**
  - **Version Control**: *Visible Meta Files*
  - **Asset Serialization**: *Force Text*

> Esta plantilla ya trae estos ajustes en `ProjectSettings/EditorSettings.asset`, pero es buena idea revisarlo.

## Flujo de trabajo recomendado
1. `git pull`
2. Crear rama: `git checkout -b feature/nombre`
3. Trabajar y hacer commits pequeños
4. `git push` y abrir **Pull Request**
5. Revisar y mergear (nunca directamente en `main`)

## Ejercicios de clase
- **Conflicto garantizado**: `Docs/Ejercicio_Conflicto.md`
- **Trabajo en equipo real**: `Docs/Ejercicio_Equipo.md`
