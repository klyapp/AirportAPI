# Airport API

REST API для управления аэропортами.

Проект реализован на ASP.NET Core Web API с использованием Entity Framework Core и PostgreSQL.

Цель проекта — демонстрация навыков разработки backend-приложений на C#:
- создание REST API
- работа с базой данных
- Dependency Injection
- Middleware
- валидация данных
- миграции Entity Framework Core
- контейнеризация через Docker


## Технологии

- C#
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker
- AutoMapper
- FluentValidation
- Swagger/OpenAPI


## Возможности

API позволяет:

- создавать аэропорты
- получать список аэропортов
- получать аэропорт по ID
- обновлять данные аэропортов
- удалять аэропорты


## Архитектура проекта

AirportAPI
Controllers - обработка HTTP запросов
Services - бизнес-логика приложения
Repositories - работа с базой данных
Data - Entity Framework Core
