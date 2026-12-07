# InventoryControl

Учебный проект по дисциплине «Предметно-ориентированное проектирование АСУ».
Веб-приложение на C# (.NET 10) для управления товарными запасами: товары, поставщики,
продажи, заказы поставщикам и расчёт точки заказа ROP = d · L + SS.

## Структура решения (DDD)

| Проект | Назначение |
|---|---|
| `InventoryControl.Domain` | Классы предметной области (`Model/`): Product, Supplier, Sale, PurchaseOrder, OrderStatus |
| `InventoryControl.Infrastructure` | Entity Framework Core + SQLite: `Data/Context.cs`, миграции, `Repository/` |
| `InventoryControl.API` | Web API: CRUD-контроллеры, Swagger |
| `InventoryControl.Front` | Веб-интерфейс на Blazor (Interactive Server) |

## Запуск (два терминала)

```
cd InventoryControl.API
dotnet run
```
API: http://localhost:5100, Swagger: http://localhost:5100/swagger.
При первом запуске создаётся база `inventory.db` с демонстрационными данными.

```
cd InventoryControl.Front
dotnet run
```
Интерфейс: http://localhost:5200.

Чтобы начать с чистыми демо-данными, остановите API и удалите `InventoryControl.API/inventory.db`.

## API

| Метод | Адрес | Операция |
|---|---|---|
| GET | /api/products, /api/suppliers, /api/sales, /api/orders | Read: все записи |
| GET | /api/{ресурс}/{id} | Read: запись по Id |
| POST | /api/{ресурс} | Create |
| PUT | /api/{ресурс}/{id} | Update |
| DELETE | /api/{ресурс}/{id} | Delete |
| GET | /api/products/{id}/reorder-point?days=30 | Расчёт точки заказа |
