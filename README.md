# IW3. ASP.NET Core MVC — роль Administrator
   
Виконав: Руслан Гідзяк

## Що реалізовано
- **ASP.NET Core MVC** (.NET 8), 4 проєкти: `AdminApp.Web`, `AdminApp.BLL`, `AdminApp.DAL`, `AdminApp.Tests`
- **Бізнес-логіка:** `UserService`, `AccountService` (AdminApp.BLL)
- **Інверсія залежностей:** реєстрація сервісів у `Program.cs`, інтерфейси в контролерах
- **AutoMapper:** сутність → DTO (`EntityToDtoProfile`), DTO → модель представлення (`DtoToViewModelProfile`)
- **Валідація:** атрибути DataAnnotations у моделях + бізнес-правила в BLL
- **Автентифікація й авторизація:** ASP.NET Core Identity, `[Authorize(Roles = "Administrator")]`
- **Логування користувачів без привілеїв:** спроби доступу до адмін-сторінки записуються в журнал (`AccountController.AccessDenied`)
- **Тести контролерів:** NUnit + Moq + FakeLogger (16 тестів)

## Роль Administrator
- вхід → стартова сторінка → пункт меню «Адміністрування»
- таблиця користувачів: пошук, фільтр за статусом, сортування за колонками
- активація та блокування облікових записів
- у системі завжди залишається хоча б один адміністратор
- вихід із системи

## Як запустити
1. Відкрити `AdminApp.sln` у Visual Studio 2022
2. За потреби змінити ім'я сервера в `AdminApp.Web/appsettings.json`
3. Build → Rebuild Solution, потім F5 (база створюється автоматично)
4. Тести: Test → Run All Tests

## Облікові записи
| Роль | Email | Пароль |
|---|---|---|
| Адміністратор | ruslan@admin.com | Admin123 |
| Користувач | taras@test.com | User123 |
| Користувач (неактивний) | olena@test.com | User123 |
