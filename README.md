# CompetitionCatalogMini – Каталог на състезания

Учебен проект по Интернет програмиране, разработен с ASP.NET Core MVC, Entity Framework Core и SQL Server. Приложението съхранява ученически състезания и олимпиади. За всяко състезание пазим име, учебен предмет, дата, място и описание. Името, датата и мястото са задължителни.

## Функционалност

- Списък с всички състезания, подредени по дата.
- Търсене по име (частично съвпадение).
- Филтриране по учебен предмет.
- Добавяне на ново състезание с валидация на задължителните полета.
- Демо данни при стартиране в режим Development.

## Модели / ентитита

| Ентити | Описание |
| --- | --- |
| `Subject` | Учебен предмет (Математика, Информатика и др.). |
| `Competition` | Състезание: име, дата, място, описание и учебен предмет (незадължителен). |
| `Participant` | Участник: име, имейл (уникален), училище. |
| `Registration` | Записване на участник за състезание (свързваща таблица със съставен ключ). |

Връзки:

- Един `Subject` има много `Competition` (при изтриване на предмета полето става `NULL`).
- `Competition` и `Participant` са свързани „много към много“ чрез `Registration`.

## Архитектура

```mermaid
flowchart TD
    W["CompetitionCatalogMini11.Web — контролери, ViewModel-и и Razor изгледи"]
    S["CompetitionCatalogMini1111.Services — интерфейси, сървиси и DTO-та"]
    D["CompetitionCatalogMini1111.Data — ентитита, CompetitionDbContext и миграции"]
    W --> S
    S --> D
    W --> D
```

| Проект | Зависи от | Предназначение |
| --- | --- | --- |
| `CompetitionCatalogMini11.Web` | Services, Data | Контролерите извикват сървисите; в `Program.cs` се регистрира `CompetitionDbContext`. |
| `CompetitionCatalogMini1111.Services` | Data | `CompetitionService` и `SubjectService` работят с базата и връщат DTO-та. |
| `CompetitionCatalogMini1111.Data` | — | Ентитита, Fluent API конфигурация, миграции и демо данни. |

## Стартиране

1. Проверете connection string-а в `CompetitionCatalogMini11.Web/appsettings.json` (по подразбиране `.\SQLEXPRESS`).
2. В Package Manager Console изберете **Default project: CompetitionCatalogMini1111.Data** и стартиращ проект **CompetitionCatalogMini11.Web**.
3. Изпълнете `Update-Database`.
4. Стартирайте уеб проекта и отворете **Състезания** от менюто.
