# CompetitionCatalogMini – Каталог на състезания

Учебен проект по Интернет програмиране, разработен с ASP.NET Core MVC, Entity Framework Core и SQL Server. Приложението съхранява ученически състезания и олимпиади. За всяко състезание пазим име, учебен предмет, дата, място и описание. Името, датата и мястото са задължителни.

## Функционалност

- Списък с всички състезания, подредени по дата.
- Търсене по име (частично съвпадение).
- Филтриране по учебен предмет.
- Добавяне, редактиране и изтриване на състезания (само за организатори).
- Валидация с атрибути, собствен атрибут `CompetitionDate` и проверка за дублиране чрез сервиза.
- Преобразуване между ViewModel и DTO с AutoMapper.
- Antiforgery защита на всички POST заявки.
- Регистрация и вход с ASP.NET Core Identity, роли `Organizer` и `Student`.
- Демо данни и демо организатор при стартиране в режим Development.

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
5. За управление на състезанията влезте с демо организатора: `organizer@example.com` / `organizer123` (създава се автоматично в режим Development).

## Етап 6. Създаване на записи с DTO и ViewModel, валидация и AutoMapper

- `CreateCompetitionViewModel` описва формата, а `CreateCompetitionDto` пренася данните към `CompetitionService`.
- Задължителни са името, датата и мястото (`Required`); дължините се ограничават със `StringLength`.
- Собственият атрибут `CompetitionDate` (`Web/Validation/CompetitionValidations`) приема дата от 2000 г. до 2 години напред от днешния ден.
- Сервизът предоставя `ExistsAsync`: ако вече има състезание със същото име на същата дата, контролерът добавя грешка в `ModelState` и показва формата отново.
- AutoMapper (`Web/Mappings/WebProfile`) преобразува ViewModel ⇄ DTO.
- Глобалният филтър `AutoValidateAntiforgeryTokenAttribute` в `Program.cs` проверява antiforgery token-а на всяка POST заявка. Заявка без token или с невалиден token връща HTTP 400 и не записва нищо.

## Етап 7. Редактиране и изтриване

- `EditCompetitionViewModel` и `EditCompetitionDto` за формата за редактиране; сервизът има `GetForEditAsync`, `UpdateAsync` и `DeleteAsync`.
- Изтриването става само с POST заявка (с antiforgery token) и потвърждение в браузъра.

## Етап 8. Автентикация и авторизация с ASP.NET Core Identity

- `ApplicationUser` наследява `IdentityUser`, а `CompetitionDbContext` наследява `IdentityDbContext<ApplicationUser>`.
- Регистрацията пази трите имена на потребителя и му дава роля `Student`.
- Ролите `Organizer` и `Student` се създават при стартиране (`Infrastructure/IdentitySeeder`).
- `CompetitionsController` е достъпен само за роля `Organizer`; списъкът (`Index`) е достъпен за всички (`[AllowAnonymous]`).
- Бутоните за добавяне, редактиране и изтриване се показват само на организатори.
