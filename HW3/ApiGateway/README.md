# Микросервис ApiGateway
Создаёт API для взаимодействия внешнего пользователя с системой.

## Запуск
```
cd HW3/ApiGateway/ApiGateway
dotnet run
```

Можно отрыть в `http://localhost:6700/swagger`

## Внешнее взаимодействие
| Куда | Как | Что делает |
|---|---|---|
| `/submissions` | `POST` | студент сдаёт работу, она проходит через Storage, Analysis и возвращает результат |
| `/reports/{reportId}` | `GET` | результат анализа одной сдачи |
| `/assignments/{assignmentId}/reports/html` | `GET` | красивая HTML страничка с результатом |
| `/artifacts/{artifactId}/content` | `GET` | сданный архив |

## Описание компонентов
- **Controllers** – обработка запросов пользователя
- **Clients** – взаимодействие с другими сервисами
- **Contracts** – DTOшки
- `ISubmissionService` – оркестрация остальных
- `ReportsHtmlRenderer` – рисует HTML отчёты