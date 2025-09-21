# Демонстрационный API с JWT-авторизацией для генерации договора
Небольшой учебный REST API на C# для демонстрации:
- как работать JWT Bearer авторизацию в ASP.NET Core;
- как выстроить взаимодействие с внешним сервисом.

_Проект создан для учеников 4 курса школы программирования ПРОГТАЙМ (progtime.net)._

### Стек
- C# / ASP.NET Core Web API (.NET 7/8)
- JWT Bearer Authentication
- Swagger / OpenAPI

### Установка и запуск
```bash
# Клонирование
git clone <url-эту-репозиторию>
cd <папка-проекта>

# Запуск (профиль Development)
dotnet restore
dotnet run
```

### Файл с конфигурацией
Расположен по пути: `/files/config.json`

```json
{
  "Jwt": "ExampleSecretKeyForJwtTokenGeneration",
    "JwtIssuer": "ProgtimeDemoAPI",
    "JwtAudience": "ProgtimeDemoAPIClients"
}
```

### Аутентификация и авторизация
- Получение JWT-токена: используйте эндпоинт аутентификации (см. точный маршрут и контракт в Swagger).
- Использование токена: добавляйте заголовок Authorization: Bearer <token> ко всем защищённым запросам.

Пример запроса с токеном:
```bash
curl -X GET "https://localhost:5001/api/protected" ^
  -H "Authorization: Bearer <your_jwt_token>"
```

### Для кого
Учебный пример для 4 курса ПРОГТАЙМ, иллюстрирует практику:
- Использование JWT в запросах;
- Работа со Swagger и чужим API;

### Лицензия
MIT License. См. файл LICENSE в корне репозитория.


