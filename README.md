# HelpDeskSystem

Учебный проект на C# для практики по профессиональному модулю "Разработка модулей программного обеспечения для компьютерных систем".

HelpDeskSystem - это система учета заявок пользователей. Проект реализован как ASP.NET Core Web API с REST API, Swagger, Dependency Injection, JSON-хранилищем, паттернами Repository и Service Layer, а также простым веб-интерфейсом на HTML, CSS и JavaScript.

## Технологии

- .NET 8
- ASP.NET Core Web API
- REST API
- JSON-файл для хранения данных
- Swagger
- Dependency Injection
- ООП
- Repository Pattern
- Service Layer Pattern

## Структура проекта

```text
HelpDeskSystem
├── Controllers
│   └── RequestsController.cs
├── Data
│   └── requests.json
├── Interfaces
│   ├── IRequestRepository.cs
│   └── IRequestService.cs
├── Models
│   ├── CreateRequestDto.cs
│   ├── Request.cs
│   ├── RequestStatus.cs
│   ├── UpdateRequestDto.cs
│   └── UpdateStatusDto.cs
├── Properties
│   └── launchSettings.json
├── Repositories
│   └── JsonRequestRepository.cs
├── Services
│   └── RequestService.cs
├── wwwroot
│   ├── app.js
│   ├── index.html
│   └── styles.css
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── HelpDeskSystem.csproj
└── HelpDeskSystem.sln
```

## Модель заявки

```csharp
public class Request
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string AuthorName { get; set; }
    public DateTime CreatedAt { get; set; }
    public RequestStatus Status { get; set; }
    public string Priority { get; set; }
}
```

## Статусы заявки

```csharp
public enum RequestStatus
{
    New,
    InProgress,
    Completed,
    Rejected
}
```

## REST API

| Метод | Адрес | Назначение |
| --- | --- | --- |
| GET | `/api/requests` | Получить все заявки |
| GET | `/api/requests/{id}` | Получить заявку по ID |
| POST | `/api/requests` | Создать заявку |
| PUT | `/api/requests/{id}` | Обновить заявку |
| PUT | `/api/requests/{id}/status` | Изменить статус заявки |
| DELETE | `/api/requests/{id}` | Удалить заявку |

Используемые HTTP-коды: `200`, `201`, `204`, `400`, `404`.

## Пример requests.json

```json
[
  {
    "Id": "11111111-1111-1111-1111-111111111111",
    "Title": "Не работает принтер",
    "Description": "После отправки документа на печать принтер не реагирует.",
    "AuthorName": "Иван Петров",
    "CreatedAt": "2026-06-16T08:00:00Z",
    "Status": "New",
    "Priority": "Средний"
  }
]
```

## Запуск в Visual Studio 2022

1. Откройте файл `HelpDeskSystem.sln`.
2. Убедитесь, что установлен .NET 8 SDK.
3. Восстановите NuGet-пакеты, если Visual Studio не сделала это автоматически.
4. Запустите проект профилем `https` или `http`.
5. Swagger откроется автоматически по адресу `/swagger`.
6. Веб-интерфейс доступен на главной странице приложения.

## Запуск из командной строки

```bash
dotnet restore
dotnet run
```

После запуска откройте:

- Swagger: `https://localhost:7094/swagger` или `http://localhost:5088/swagger`
- Веб-интерфейс: `https://localhost:7094` или `http://localhost:5088`

## Хранение данных

Данные хранятся в файле `Data/requests.json`. Репозиторий `JsonRequestRepository` создает файл при отсутствии и сохраняет изменения после создания, редактирования, изменения статуса и удаления заявок. Поэтому данные сохраняются между запусками приложения.
