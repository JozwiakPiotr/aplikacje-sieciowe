# Task Manager - Dokumentacja projektu

> **Projekt zaliczeniowy** z przedmiotu "Aplikacje sieciowe i webowe"

## Spis treści

1. [Opis projektu](#opis-projektu)
2. [Użyte technologie](#użyte-technologie)
3. [Architektura systemu](#architektura-systemu)
4. [Schemat bazy danych](#schemat-bazy-danych)
5. [Przepływ danych w systemie](#przepływ-danych-w-systemie)
6. [Opis endpointów API](#opis-endpointów-api)
7. [Diagramy klas](#diagramy-klas)
8. [Diagram wdrożenia](#diagram-wdrożenia)
9. [Uruchomienie projektu](#uruchomienie-projektu)
10. [Funkcjonalności](#funkcjonalności)

## Opis projektu

Task Manager to pełnoprawna aplikacja webowa do zarządzania zadaniami, umożliwiająca użytkownikom:
- Rejestrację i bezpieczne logowanie
- Tworzenie, edycję, usuwanie zadań (pełny CRUD)
- Organizację zadań według statusu (Todo, In Progress, Done)
- Priorytetyzację zadań (Low, Medium, High)
- Ustawianie terminów wykonania
- Filtrowanie zadań według statusu

## Użyte technologie

### Backend

| Technologia | Wersja | Przeznaczenie |
|------------|--------|---------------|
| ASP.NET Core | 10.0 | Framework do budowy REST API |
| Entity Framework Core | 10.0 | ORM do komunikacji z bazą danych |
| PostgreSQL | 16 | Relacyjna baza danych |
| Npgsql | 10.0 | Provider PostgreSQL dla EF Core |
| JWT Bearer | 10.0 | Uwierzytelnianie użytkowników |
| BCrypt.Net | 4.1 | Hashowanie haseł |

### Frontend

| Technologia | Wersja | Przeznaczenie |
|------------|--------|---------------|
| React | 18 | Biblioteka do budowy UI |
| Vite | 6 | Narzędzie do budowania aplikacji |
| React Router | 6 | Routing w aplikacji SPA |
| Axios | 1.x | Klient HTTP do komunikacji z API |
| CSS3 | - | Stylowanie komponentów |

### DevOps

| Technologia | Przeznaczenie |
|------------|---------------|
| Docker | Konteneryzacja aplikacji |
| Docker Compose | Orkiestracja kontenerów |
| Nginx | Reverse proxy i serwer statyczny |

## Architektura systemu

Projekt wykorzystuje **architekturę trójwarstwową** (three-tier architecture) z wyraźnym podziałem odpowiedzialności.

**Diagram architektury:** [docs/architecture.puml](docs/architecture.puml)

![Architektura systemu](docs/architecture.png "Diagram architektury systemu")

### Struktura projektu Backend

| Katalog | Przeznaczenie |
|---------|---------------|
| Controllers/ | Kontrolery HTTP obsługujące żądania |
| Services/ | Logika biznesowa |
| Models/ | Modele danych (encje) |
| Data/ | Kontekst bazy danych |
| DTOs/ | Data Transfer Objects |
| Migrations/ | Migracje EF Core |

### Struktura projektu Frontend

| Katalog | Przeznaczenie |
|---------|---------------|
| src/components/ | Komponenty React |
| src/pages/ | Strony aplikacji |
| src/services/ | Serwisy komunikacji z API |
| src/context/ | Context API dla stanu globalnego |

## Schemat bazy danych

**Diagram bazy danych:** [docs/database.puml](docs/database.puml)

![Schemat bazy danych](docs/database.png "Diagram ERD bazy danych")

### Tabela: Users

| Kolumna | Typ | Ograniczenia | Opis |
|---------|-----|--------------|------|
| Id | INTEGER | PRIMARY KEY, AUTO INCREMENT | Unikalny identyfikator użytkownika |
| Username | VARCHAR(255) | NOT NULL, UNIQUE | Nazwa użytkownika (login) |
| Email | VARCHAR(255) | NOT NULL, UNIQUE | Adres email użytkownika |
| PasswordHash | VARCHAR(255) | NOT NULL | Zahashowane hasło (BCrypt) |
| CreatedAt | TIMESTAMP | NOT NULL, DEFAULT UTC NOW | Data utworzenia konta |

### Tabela: Tasks

| Kolumna | Typ | Ograniczenia | Opis |
|---------|-----|--------------|------|
| Id | INTEGER | PRIMARY KEY, AUTO INCREMENT | Unikalny identyfikator zadania |
| Title | VARCHAR(255) | NOT NULL | Tytuł zadania |
| Description | TEXT | NOT NULL | Szczegółowy opis zadania |
| Status | INTEGER | NOT NULL | Status: 0=Todo, 1=InProgress, 2=Done |
| Priority | INTEGER | NOT NULL | Priorytet: 0=Low, 1=Medium, 2=High |
| CreatedAt | TIMESTAMP | NOT NULL, DEFAULT UTC NOW | Data utworzenia zadania |
| DueDate | TIMESTAMP | NULLABLE | Opcjonalny termin wykonania |
| UserId | INTEGER | NOT NULL, FOREIGN KEY | ID właściciela zadania |

### Relacje

- Tasks.UserId → Users.Id (FOREIGN KEY)
- ON DELETE CASCADE - usunięcie użytkownika usuwa wszystkie jego zadania

### Enumeracje

**TaskStatus:**
- 0 = Todo (Do zrobienia)
- 1 = InProgress (W trakcie)
- 2 = Done (Ukończone)

**TaskPriority:**
- 0 = Low (Niski priorytet)
- 1 = Medium (Średni priorytet)
- 2 = High (Wysoki priorytet)

## Przepływ danych w systemie

### 1. Rejestracja użytkownika

**Diagram sekwencji:** [docs/flow-registration.puml](docs/flow-registration.puml)

![Przepływ rejestracji](docs/registration.png "Diagram sekwencji - rejestracja")

**Sekwencja kroków:**

1. Użytkownik wypełnia formularz rejestracji (username, email, password)
2. Frontend waliduje dane po stronie klienta
3. Frontend wysyła POST /api/auth/register
4. AuthController przekazuje dane do AuthService
5. Sprawdzenie unikalności username i email w bazie danych
6. Hashowanie hasła przy użyciu BCrypt
7. Zapis nowego użytkownika do bazy danych
8. Generowanie JWT token
9. Zwrot tokenu do frontend
10. Zapisanie tokenu w localStorage
11. Przekierowanie na Dashboard

### 2. Logowanie użytkownika

**Diagram sekwencji:** [docs/flow-login.puml](docs/flow-login.puml)

![Przepływ logowania](docs/login.png "Diagram sekwencji - logowanie")

**Sekwencja kroków:**

1. Użytkownik wypełnia formularz logowania
2. Frontend wysyła POST /api/auth/login
3. Pobranie użytkownika z bazy danych po username
4. Weryfikacja hasła przy użyciu BCrypt.Verify()
5. Generowanie JWT token (ważność: 7 dni)
6. Zwrot tokenu do frontend
7. Zapisanie tokenu w localStorage
8. Przekierowanie na Dashboard

### 3. Tworzenie zadania

**Diagram sekwencji:** [docs/flow-create-task.puml](docs/flow-create-task.puml)

![Przepływ tworzenia zadania](docs/create-task.png "Diagram sekwencji - tworzenie zadania")

**Sekwencja kroków:**

1. Użytkownik klika "New Task"
2. Otwarcie TaskModal z pustym formularzem
3. Użytkownik wypełnia pola (title, description, priority, dueDate)
4. Frontend wysyła POST /api/tasks z tokenem JWT
5. JWT Middleware weryfikuje token i wyciąga UserId
6. TasksController tworzy TaskItem entity
7. Zapis do bazy danych
8. Zwrot utworzonego zadania
9. Odświeżenie listy zadań

### 4. Edycja zadania

**Diagram sekwencji:** [docs/flow-update-task.puml](docs/flow-update-task.puml)

![Przepływ edycji zadania](docs/update-task.png "Diagram sekwencji - edycja zadania")

### 5. Usuwanie zadania

**Diagram sekwencji:** [docs/flow-delete-task.puml](docs/flow-delete-task.puml)

![Przepływ usuwania zadania](docs/delete-task.png "Diagram sekwencji - usuwanie zadania")

## Opis endpointów API

### Uwierzytelnianie (publiczne endpointy)

#### POST /api/auth/register

Rejestracja nowego użytkownika.

**Request Body:**
```json
{
  "username": "string",
  "email": "string",
  "password": "string"
}
```

**Response 200 OK:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "john_doe"
}
```

**Response 400 Bad Request:**
```json
{
  "message": "Username or email already exists"
}
```

#### POST /api/auth/login

Logowanie istniejącego użytkownika.

**Request Body:**
```json
{
  "username": "string",
  "password": "string"
}
```

**Response 200 OK:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "john_doe"
}
```

**Response 401 Unauthorized:**
```json
{
  "message": "Invalid credentials"
}
```

### Zadania (chronione endpointy - wymagają JWT token)

Wszystkie endpointy zadań wymagają nagłówka:
```
Authorization: Bearer {jwt-token}
```

#### GET /api/tasks

Pobiera wszystkie zadania zalogowanego użytkownika.

**Response 200 OK:**
```json
[
  {
    "id": 1,
    "title": "Zrobić zakupy",
    "description": "Kupić mleko, chleb, masło",
    "status": 0,
    "priority": 1,
    "createdAt": "2024-01-15T10:30:00Z",
    "dueDate": "2024-01-20T18:00:00Z"
  }
]
```

#### GET /api/tasks/{id}

Pobiera szczegóły pojedynczego zadania.

**Response 200 OK:** Obiekt TaskDto

**Response 404 Not Found:** Zadanie nie istnieje lub nie należy do użytkownika

#### POST /api/tasks

Tworzy nowe zadanie.

**Request Body:**
```json
{
  "title": "Nowe zadanie",
  "description": "Szczegółowy opis",
  "priority": 1,
  "dueDate": "2024-01-30T18:00:00Z"
}
```

**Response 201 Created:** Utworzone zadanie

#### PUT /api/tasks/{id}

Aktualizuje istniejące zadanie.

**Request Body (wszystkie pola opcjonalne):**
```json
{
  "title": "Zaktualizowany tytuł",
  "description": "Nowy opis",
  "status": 2,
  "priority": 2,
  "dueDate": "2024-02-01T12:00:00Z"
}
```

**Response 204 No Content:** Aktualizacja zakończona sukcesem

#### DELETE /api/tasks/{id}

Usuwa zadanie.

**Response 204 No Content:** Usunięcie zakończone sukcesem

### Kody odpowiedzi HTTP

| Kod | Nazwa | Opis |
|-----|-------|------|
| 200 | OK | Żądanie zakończone sukcesem |
| 201 | Created | Zasób utworzony |
| 204 | No Content | Operacja zakończona sukcesem |
| 400 | Bad Request | Błędne dane wejściowe |
| 401 | Unauthorized | Brak autoryzacji |
| 404 | Not Found | Zasób nie istnieje |
| 500 | Internal Server Error | Błąd serwera |

## Diagramy klas

### Backend - Diagram klas

**Diagram klas backend:** [docs/class-diagram-backend.puml](docs/class-diagram-backend.puml)

![Diagram klas backend](docs/class-diagram-backend.png "Diagram klas - backend")

**Warstwy:**

- **Models** - encje User, TaskItem oraz enumeracje TaskStatus, TaskPriority
- **DTOs** - obiekty transferu danych dla API
- **Data** - AppDbContext zarządzający połączeniem z bazą
- **Services** - logika biznesowa (AuthService)
- **Controllers** - warstwa API (AuthController, TasksController)

### Frontend - Diagram komponentów

**Diagram komponentów frontend:** [docs/class-diagram-frontend.puml](docs/class-diagram-frontend.puml)

![Diagram komponentów frontend](docs/class-diagram-frontend.png "Diagram komponentów - frontend")

**Warstwy:**

- **Pages** - Login, Register, Dashboard
- **Components** - TaskModal, PrivateRoute
- **Context** - AuthContext, AuthProvider
- **Services** - authService, taskService, api

## Diagram wdrożenia

**Diagram wdrożenia:** [docs/deployment.puml](docs/deployment.puml)

![Diagram wdrożenia](docs/deployment.png "Diagram wdrożenia Docker")

**Architektura kontenerowa:**

Aplikacja składa się z trzech kontenerów Docker:

1. **taskmanager-frontend** (port 3000)
   - Nginx jako reverse proxy i serwer plików statycznych
   - Buildy produkcyjne React
   - Przekierowuje /api/* do backendu

2. **taskmanager-backend** (port 5000)
   - ASP.NET Core API
   - Entity Framework Core
   - Automatyczne migracje przy starcie

3. **taskmanager-db** (port 5433)
   - PostgreSQL 16
   - Persistent volume dla danych
   - Healthcheck: pg_isready

## Uruchomienie projektu

### Wymagania systemowe

- Docker 24.0+ i Docker Compose 2.0+
- Porty 3000, 5000, 5433 dostępne

### Szybki start

```bash
docker-compose up -d --build
```

### Dostęp do aplikacji

| Serwis | Adres |
|--------|-------|
| Frontend | http://localhost:3000 |
| Backend API | http://localhost:5000 |
| Database | localhost:5433 |

### Zatrzymanie aplikacji

```bash
docker-compose down      # Zatrzymaj kontenery
docker-compose down -v   # Zatrzymaj i usuń dane
```

## Funkcjonalności

### Moduł rejestracji

- Formularz rejestracji z polami: username, email, password
- Walidacja danych po stronie klienta
- Walidacja unikalności username i email w bazie danych
- Hashowanie hasła algorytmem BCrypt
- Automatyczne logowanie po rejestracji

### Moduł logowania

- Formularz logowania z polami: username, password
- Weryfikacja credentials w bazie danych
- Generowanie JWT token z czasem ważności 7 dni
- Przechowywanie tokenu w localStorage
- Automatyczne dodawanie tokenu do nagłówków HTTP

### Pełen CRUD dla zadań

**Create:**
- Modal z formularzem tworzenia zadania
- Pola: title, description, priority, dueDate
- Status automatycznie ustawiany na "Todo"

**Read:**
- Lista wszystkich zadań użytkownika
- Filtrowanie zadań według statusu
- Kolorowe oznaczenia priorytetów i statusów

**Update:**
- Modal z formularzem edycji
- Możliwość zmiany wszystkich pól
- Partial update - tylko przesłane pola są aktualizowane

**Delete:**
- Przycisk "Delete" na karcie zadania
- Okno potwierdzenia przed usunięciem
- Weryfikacja właściciela zadania

### Interfejs użytkownika

- Responsywny design
- Gradient koloru głównego
- Spójne zaokrąglenia i cienie
- Płynne przejścia na hover
- Formularze z walidacją i komunikatami błędów

## Podsumowanie

| Wymaganie | Status |
|-----------|--------|
| Moduł rejestracji użytkowników | Zaimplementowany |
| Moduł logowania i uwierzytelniania | Zaimplementowany (JWT) |
| Pełen CRUD | Create, Read, Update, Delete |
| Czytelny interfejs użytkownika | Responsywny, nowoczesny design |
| Dokumentacja - opis technologii | Szczegółowo opisane |
| Dokumentacja - architektura systemu | Diagramy PlantUML |
| Dokumentacja - przepływ danych | Diagramy sekwencji PlantUML |
| Dokumentacja - endpointy API | Kompletna specyfikacja |
