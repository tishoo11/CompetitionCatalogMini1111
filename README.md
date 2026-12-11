# CompetitionCatalogMini – Каталог на състезания

Уеб приложение с ASP.NET Core MVC, Entity Framework Core, SQL Server и ASP.NET Core Identity. Съхранява ученически състезания и олимпиади. За всяко състезание пазим име, учебен предмет, дата, място и описание. Името, датата и мястото са задължителни.

## Функционалност

- Каталог със състезанията, подреден по дата, достъпен за всички посетители.
- Търсене по име (частично съвпадение) и филтриране по учебен предмет.
- Добавяне, редактиране и изтриване на състезания (само за организатори).
- Регистрация, вход и изход на потребители.
- Демо данни и демо организатор при стартиране в режим Development.

## Потребители и роли

| Роля | Какво може |
| --- | --- |
| Посетител (без вход) | Разглежда каталога, търси и филтрира. |
| `Student` | Същото като посетител. Получава се автоматично при регистрация. |
| `Organizer` | Добавя, редактира и изтрива състезания. |

Ролите се създават автоматично при стартиране. В режим Development се създава и демо организатор:

- имейл: `organizer@example.com`
- парола: `organizer123`

## Модели / ентитита

| Ентити | Описание |
| --- | --- |
| `Subject` | Учебен предмет (Математика, Информатика и др.). |
| `Competition` | Състезание: име, дата, място, описание и учебен предмет (незадължителен). |
| `Participant` | Участник: име, имейл (уникален), училище. |
| `Registration` | Записване на участник за състезание (свързваща таблица със съставен ключ). |
| `ApplicationUser` | Потребител на сайта (наследява `IdentityUser`) с поле за трите имена. |

Връзки:

- Един `Subject` има много `Competition` (при изтриване на предмета полето става `NULL`).
- `Competition` и `Participant` са свързани „много към много“ чрез `Registration`.
- `CompetitionDbContext` наследява `IdentityDbContext<ApplicationUser>`, затова таблиците за потребители и роли са в същата база.

## Архитектура

```mermaid
flowchart TD
    W["CompetitionCatalogMini11.Web — контролери, ViewModel-и, Razor изгледи, Identity, AutoMapper"]
    S["CompetitionCatalogMini1111.Services — интерфейси, сървиси и DTO-та"]
    D["CompetitionCatalogMini1111.Data — ентитита, CompetitionDbContext, миграции и демо данни"]
    W --> S
    S --> D
    W --> D
```

| Проект | Зависи от | Предназначение |
| --- | --- | --- |
| `CompetitionCatalogMini11.Web` | Services, Data | Контролери, ViewModel-и, изгледи, валидация, профил на AutoMapper, настройка на Identity и ролите. |
| `CompetitionCatalogMini1111.Services` | Data | `CompetitionService` и `SubjectService` работят с базата и връщат DTO-та. |
| `CompetitionCatalogMini1111.Data` | — | Ентитита, Fluent API конфигурация, миграции и демо данни. |

Правила между слоевете:

- **ViewModel** описва формата в Web, **DTO** пренася данните към сервиза, а **ентитито** описва записа в базата.
- Сервизният слой не познава ViewModel-ите; достъпът до базата е само в сервизите.
- AutoMapper (`Web/Mappings/WebProfile`) преобразува ViewModel ⇄ DTO.

## Валидация и сигурност

- Атрибути във ViewModel-ите: `Required`, `StringLength`, `Display`.
- Собствен атрибут `CompetitionDate` (`Web/Validation/CompetitionValidations`): датата трябва да е от 2000 г. до 2 години напред от днес.
- Проверка чрез сервиза (`ExistsAsync`): не може да има две състезания с едно и също име на една и съща дата. Грешката се показва във формата чрез `ModelState`.
- Глобален филтър `AutoValidateAntiforgeryTokenAttribute`: всяка POST заявка без валиден antiforgery token връща HTTP 400 и не записва нищо.
- Изтриването става само с POST заявка и потвърждение в браузъра.
- `CompetitionsController` е достъпен само за роля `Organizer`, а списъкът (`Index`) е отворен за всички (`[AllowAnonymous]`).

## Стартиране

1. Проверете connection string-а в `CompetitionCatalogMini11.Web/appsettings.json` (по подразбиране `.\SQLEXPRESS`; за LocalDB: `(localdb)\MSSQLLocalDB`).
2. В Package Manager Console изпълнете:

   ```powershell
   Update-Database -Project CompetitionCatalogMini1111.Data -StartupProject CompetitionCatalogMini11.Web
   ```

3. Стартирайте `CompetitionCatalogMini11.Web` и отворете **Състезания** от менюто.
4. За управление на състезанията влезте с демо организатора.
