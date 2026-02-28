# 👨‍🍳 CookingApp | WPF + PostgreSQL

Учебный проект: WPF приложение для управления рецептами, продуктами и пользователями.

## 🛠 Технологический стек

- **Frontend:** WPF (.NET), MVVM
- **Backend:** C#, ADO.NET / Entity Framework
- **База данных:** PostgreSQL 15 (8 таблиц, 6 views, 12 процедур, 2 функции)
- **Инфраструктура:** Docker, Docker Compose

## 📊 База данных

### Структура
- 8 таблиц: `type_of_dish`, `base_of_dish`, `product`, `dish`, `content_dish`, `recipe`, `roles`, `users`
- 6 представлений (views) для аналитики
- 12 хранимых процедур для бизнес-логики
- 2 функции для поиска по аллергенам

### Пример процедуры
```sql
-- Добавление блюда со всеми связанными данными
CALL add_complete_dish('Тирамису', 'Десерт', 'Бисквит', 500, 'tiramisu.jpg', 'Рецепт...');