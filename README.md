# Практика №2 — мини веб-служба + модульное ядро

## Что это
ASP.NET Core приложение (`Host`), которое **не знает деталей модулей** и расширяется через внешние библиотеки из папки `Host/plugins`.

Каждый модуль реализует контракт `IAppModule` (проект `ModuleContract`) и содержит:
- имя модуля `Name`
- список зависимостей `Requires`
- 2 шага запуска: `ConfigureServices(...)` и `Initialize(...)`

Ядро:
- читает список модулей из `Host/appsettings.json` (`Modules:Enabled`)
- загружает `.dll` из `Host/plugins`
- строит порядок запуска по зависимостям (топологическая сортировка)
- останавливается с понятным сообщением при **отсутствующем модуле** или **цикле зависимостей**

## Как запускать

Из корня решения:

```bash
dotnet build
dotnet run --project Host
```

По умолчанию включены модули:
- `ReportingModule` — эндпоинт `GET /report`
- `ValidationModule` — middleware, требует заголовок `X-Request-Id` для `/report` и `/export`
- `ExportModule` — эндпоинт `POST /export`, зависит от `ReportingModule`, экспортирует отчёт в файл

Примеры:

```bash
curl -s http://localhost:5000/
curl -s -H 'X-Request-Id: 123' http://localhost:5000/report
curl -s -X POST -H 'X-Request-Id: 123' http://localhost:5000/export
```

## Демонстрационные сценарии

### 1) Отключить модуль
В `Host/appsettings.json` измените `Modules:Enabled`, например оставьте только:
`["ReportingModule"]`.

### 2) Отсутствующий модуль
В `Host/appsettings.json` добавьте в `Modules:Enabled` несуществующий модуль, например `"NoSuchModule"`.
Приложение завершится с понятной ошибкой, какой файл `.dll` ожидался.

### 3) Цикл зависимостей
Для демонстрации в решении есть модули `CyclicAModule` и `CyclicBModule`, которые зависят друг от друга.
Поставьте в `Modules:Enabled`:
`["CyclicAModule", "CyclicBModule"]`
— приложение остановится и напишет цикл зависимостей.

## Тесты (испытания)

```bash
dotnet test
```

Проверяется:
- корректный порядок запуска на наборе зависимостей
- ошибка отсутствующего модуля (понятное сообщение)
- ошибка циклических зависимостей (понятное сообщение)
- зависимости реально разрешаются через DI-контейнер (на примере связки `ExportModule -> ReportingModule`)

