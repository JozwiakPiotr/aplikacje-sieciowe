# Task Manager

Aplikacja webowa do zarządzania zadaniami z pełnym CRUD, autoryzacją JWT i interfejsem React.

## Szybki start

```bash
docker-compose up -d --build
```

Aplikacja dostępna pod adresem: **http://localhost:3000**

## Technologie

- **Backend**: ASP.NET Core 10.0 + PostgreSQL 16
- **Frontend**: React 18 + Vite
- **DevOps**: Docker + Docker Compose

## Struktura projektu

```
├── backend/TaskManager/     # ASP.NET Core API
├── frontend/client/         # React aplikacja
├── docs/                    # Diagramy PlantUML
├── docker-compose.yml       # Orkiestracja kontenerów
└── dokumentacja_projektu.md # Pełna dokumentacja
```

## Funkcjonalności

- Rejestracja i logowanie użytkowników (JWT)
- Pełny CRUD dla zadań
- Filtrowanie według statusu
- Priorytety i terminy wykonania
- Responsywny interfejs

## Dostęp

| Serwis | Adres |
|--------|-------|
| Frontend | http://localhost:3000 |
| Backend API | http://localhost:5000 |
| Database | localhost:5433 |

## Dokumentacja

Pełna dokumentacja projektu: [dokumentacja_projektu.md](dokumentacja_projektu.md)

## Zatrzymanie

```bash
docker-compose down        # Zatrzymaj kontenery
docker-compose down -v     # Zatrzymaj i usuń dane
```
