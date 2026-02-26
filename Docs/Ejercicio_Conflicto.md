# Ejercicio (conflicto 100% garantizado) – Unity 6 + Git

## Objetivo
Provocar y **resolver un conflicto real** en Git, en un proyecto Unity, de forma controlada.

## Preparación (parejas)
- Persona A y Persona B trabajan sobre el **mismo repo**.
- Aseguraos de tener el proyecto clonado y que compila.

## Paso 1 – Cada uno crea su rama
**A:**
```bash
git pull
git checkout -b feature/balance-A
```
**B:**
```bash
git pull
git checkout -b feature/balance-B
```

## Paso 2 – Ambos editan EL MISMO archivo y LA MISMA LÍNEA
Archivo: `Assets/Config/game_balance.json` (es una única línea)

**A** cambia `playerSpeed` a **8** y guarda.

**B** cambia `playerSpeed` a **2** y guarda.

## Paso 3 – Commit y push
**A:**
```bash
git add Assets/Config/game_balance.json
git commit -m "Balance: playerSpeed 8"
git push -u origin feature/balance-A
```
Crear Pull Request y **mergearlo** a `main`.

**B:**
```bash
git add Assets/Config/game_balance.json
git commit -m "Balance: playerSpeed 2"
git push -u origin feature/balance-B
```
Crear Pull Request (NO lo merges todavía).

## Paso 4 – Forzar el conflicto (B actualiza su rama)
**B:**
```bash
git checkout feature/balance-B
git pull origin main
```
➡️ Debería aparecer un **conflicto** en `Assets/Config/game_balance.json`.

## Paso 5 – Resolver conflicto
Abrir el archivo y elegir el valor final (por ejemplo **5**). Dejarlo así (una sola línea válida JSON), por ejemplo:
```json
{"playerSpeed": 5, "enemyTurnRate": 90, "uiScale": 1}
```

Después:
```bash
git add Assets/Config/game_balance.json
git commit -m "Resolve conflict: playerSpeed final"
git push
```

## Paso 6 – Merge final
Ahora el PR de B debería estar listo para merge.

✅ Resultado: habéis vivido el ciclo completo de conflicto + resolución.
