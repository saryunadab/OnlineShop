# OnlineShop: сервис заказов интернет-магазина

Учебный проект на C# (.NET 8) на основе архитектуры BookTracker: сервис заказов (Order Service) с доменной моделью по DDD.
Покупатель создаёт заказ, наполняет корзину, указывает адрес доставки, оформляет и отменяет заказ, смотрит свои заказы и их статус.

## Структура решения

```
OnlineShop/
├── Domain/
│   ├── OnlineShop.ValueObjects/                  — Объекты-значения: ProductName, Quantity, Money, Currency, ShippingAddress
│   ├── OnlineShop.Domain/                        — Агрегат Order (корень) и OrderItem, статусы, доменные исключения
│   ├── OnlineShop.Domain.Repositories.Abstractions/ — Интерфейсы репозиториев (IOrderRepository)
│   └── OnlineShop.Domain.Tests/                  — Юнит-тесты домена (xUnit)
├── Application/
│   ├── OnlineShop.Application.Models/            — Модели приложения (OrderModel, CreateOrderModel, ...)
│   └── OnlineShop.Application.Services/          — OrdersApplicationService, профиль AutoMapper
├── Infrastructure/
│   └── OnlineShop.Infrastructure.EntityFramework/ — EF Core + PostgreSQL: DbContext, конфигурации, OrderRepository
└── Presentation/
    └── OnlineShop.WebHost/                       — REST API: Controllers, Requests, Responses, Validators, Mapping
```

Зависимости идут в одну сторону: WebHost, затем Application, затем Domain. Домен ни от чего не зависит.

## Сценарии покупателя и правила

| Сценарий | Эндпоинт (`/api/v1/customers/{customerId}/...`) | Правила (проверяет домен) |
| --- | --- | --- |
| Создать новый пустой заказ | `POST orders` | Генерируется ID, статус Pending |
| Добавить товар | `POST orders/{orderId}/items` | Нельзя, если заказ оформлен (менять можно только Pending). Тот же товар увеличивает количество в позиции |
| Удалить товар | `DELETE orders/{orderId}/items/{productId}` | Товар должен быть в заказе; оформленный заказ менять нельзя |
| Указать адрес доставки | `PUT orders/{orderId}/shipping-address` | Только до оформления |
| Выбрать из прежних адресов | `GET shipping-addresses` | Адреса из прежних заказов без повторов, от новых к старым |
| Оформить заказ | `POST orders/{orderId}/submit` | Корзина не пуста, адрес указан, статус Pending |
| Отменить заказ | `POST orders/{orderId}/cancel` | Можно, если заказ в ожидании (Pending) или оформлен (Submitted) |
| Посмотреть все свои заказы | `GET orders?onlySubmitted=false` | `onlySubmitted=true` показывает только оформленные |
| Посмотреть статус заказа | `GET orders/{orderId}/status` | Доступно, только если заказ был оформлен |

Жизненный цикл: `Pending, Submitted, Paid, Shipped, Completed`, а также `Cancelled` и `Refunded`.
Переходы `MarkPaid`, `MarkShipped`, `Complete`, `Refund` есть в домене (для будущих сервисов оплаты и доставки), в API покупателя их нет.

Коды ответов: 400 для неверных данных (проверка запросов и объектов-значений), 404 если заказ не найден или принадлежит другому покупателю, 409 если действие запрещено правилами заказа.

## База данных (PostgreSQL)

| Таблица | DDD-конструкция | Примечание |
| --- | --- | --- |
| `Orders` | Aggregate Root | `CustomerId` без внешнего ключа (другой сервис), `Status` строкой, `TotalAmount` decimal(18,2), `Currency` char(3), метки времени `CreatedAt`, `SubmittedAt`, `PaidAt`, `ShippedAt`, `CancelledAt`, `RefundedAt` |
| `OrderItems` | Дочерняя сущность | Внешний ключ `OrderId`; `ProductId` без внешнего ключа; `ProductName` и `UnitPrice` копируются на момент заказа; `TotalPrice` вычисляется (цена, умноженная на количество), в таблице не хранится |
| `ShippingAddresses` | Value Object (owned type) | `Id` (технический), `OrderId`, `Street`, `City`, `ZipCode`, `Country` |

Идентификаторы создаются в домене (Guid), не автоинкрементом.

## Запуск

1. Нужны .NET 8 SDK и PostgreSQL. Например, через Docker:
   ```
   docker run --name onlineshop-db -e POSTGRES_PASSWORD=1234 -p 5433:5432 -d postgres
   ```
2. Строка подключения лежит в `Presentation/OnlineShop.WebHost/appsettings.json` (`DefaultConnection`).
3. Запуск:
   ```
   dotnet run --project Presentation/OnlineShop.WebHost
   ```
   Откройте Swagger: `https://localhost:63090/swagger`. Примеры запросов лежат в `OnlineShop.WebHost.http`.

Таблицы создаются при старте автоматически. Если вы хотите работать с миграциями:
```
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project Infrastructure/OnlineShop.Infrastructure.EntityFramework --startup-project Presentation/OnlineShop.WebHost
```
После этого при запуске будут применяться миграции.

## Тесты

```
dotnet test
```
Тесты домена проверяют правила заказа: добавление и удаление товаров, оформление, отмену, статусы, владельца заказа и все объекты-значения.
