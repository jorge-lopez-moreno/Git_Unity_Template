# Ejercicio (trabajo en equipo real) – Unity 6 + Git

## Objetivo
Simular un equipo de 3 personas trabajando en paralelo, con ramas, PRs y revisión ligera.

## Roles (grupo de 3)
- **Dev A (Player)**: añade movimiento al jugador
- **Dev B (Enemy)**: añade comportamiento simple al enemigo
- **Dev C (UI/Config)**: ajusta un fichero de configuración y documenta

> Consejo: que **una persona** actúe de integrador y revise/merge PRs (rota si hay tiempo).

## Paso 0 – Preparación
Todos:
```bash
git clone <repo>
cd <repo>
git pull
```

En Unity (comprobar):
- Visible Meta Files
- Force Text

## Paso 1 – Ramas
**A:**
```bash
git checkout -b feature/player-move
```
**B:**
```bash
git checkout -b feature/enemy-spin
```
**C:**
```bash
git checkout -b feature/config-doc
```

## Paso 2 – Trabajo (10–15 min)
### A (Player)
- Abre Unity, crea un objeto **Player** (Cube) si no existe.
- Añade el script `PlayerMover` al Player.
- Ajusta `speed` a 6.

Commit:
```bash
git add Assets/Scripts/PlayerMover.cs Assets/*
git commit -m "Player: add simple movement"
```

### B (Enemy)
- Crea un objeto **Enemy** (Sphere) si no existe.
- Añade `EnemySpinner`.
- Ajusta `degreesPerSecond` a 120.

Commit:
```bash
git add Assets/Scripts/EnemySpinner.cs Assets/*
git commit -m "Enemy: add simple spinning behavior"
```

### C (Config/Doc)
- Edita `Assets/Config/game_balance.json`:
  - `uiScale` a 1.2
- Añade una nota breve en `README.md` explicando dónde está el config.

Commit:
```bash
git add Assets/Config/game_balance.json README.md
git commit -m "Config: tweak uiScale and document config file"
```

## Paso 3 – Push + Pull Requests
Cada uno:
```bash
git push -u origin <tu-rama>
```
Abrir Pull Request en GitHub.

## Paso 4 – Review rápido (5 min)
Reglas:
- Al menos 1 comentario útil por PR (nombre claro, archivos correctos, etc.).
- Si está ok: approve y merge.

## Paso 5 – Sincronizar
Todos:
```bash
git checkout main
git pull
```

✅ Resultado: trabajo paralelo + integración por PR.
