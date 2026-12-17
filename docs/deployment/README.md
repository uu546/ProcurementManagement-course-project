# Развёртывание

Источник: разделы 2.1.4 «Схема развёртывания», 3.7 «Развёртывание и устранение проблем эксплуатации» и приложение Ж пояснительной записки.

## Состав стенда

Docker Compose из корня репозитория поднимает три контейнера: pmw-web (nginx, порт 8080), pmw-api (.NET, порт 5000) и pmw-db (PostgreSQL 17, том pmw_pgdata). Контейнер API стартует после healthcheck базы и при старте применяет миграции и наполняет справочники.

![Схема развёртывания](../images/deployment-diagram.png)

*Рисунок 2.4. Схема развёртывания системы.*

## Порядок запуска

1. Клонировать репозиторий:

   ```bash
   git clone https://github.com/uu546/ProcurementManagement-course-project.git
   ```

2. Из корня репозитория выполнить:

   ```bash
   docker compose up --build -d
   ```

3. Дождаться готовности: контейнер pmw-api при старте применяет миграции и наполняет справочники.

4. Открыть приложение:

   - клиент — http://localhost:8080;
   - API — http://localhost:5000;
   - Swagger — http://localhost:5000/swagger;
   - база для отладки — localhost:5433.

## Демонстрационные учётные записи

| Роль | Email | Пароль | Подразделение |
|---|---|---|---|
| Сотрудник | employee.it@demo.local | demo | IT |
| Сотрудник | employee.sales@demo.local | demo | SALES |
| Сотрудник | employee.hr@demo.local | demo | HR |
| Сотрудник | employee.finance@demo.local | demo | FINANCE |
| Менеджер | manager.it@demo.local | demo | IT |
| Менеджер | manager.sales@demo.local | demo | SALES |
| Менеджер | manager.hr@demo.local | demo | HR |
| Менеджер | manager.finance@demo.local | demo | FINANCE |

## Устранение проблем эксплуатации

Серверное и клиентское приложения упакованы в многоэтапные образы Docker (этап сборки — SDK/npm, финальный — облегчённые рантаймы aspnet и nginx). В ходе контейнерного развёртывания выявлена ошибка DllNotFoundException: MklImports при первом обращении к SSA: нативная библиотека MKL в образе есть, но не разрешается зависимость от Intel OpenMP libiomp5.so. Проблема устранена установкой пакета libomp5 (ABI-совместим с Intel) и созданием символьной ссылки libiomp5.so → libomp.so.5 с обновлением кэша загрузчика.
