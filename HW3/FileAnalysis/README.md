# Микросервис FileAnalysis
Работает с FileStoring: берёт загруженные артефакты и анализирует их на корректность.

Проверка происходит через `System.IO.Compression.ZipArchive`: он позволяет проверять наличие файлов без разархивирования и сложной логики.

**Сервис проверяет (последовательно):**
- Файл не пустой
- Открывается как zip
- Есть решение (файл формата `.sln` или `.slnx`)
- Есть хотя бы один проект (`.csproj`)
- Есть хотя бы один `.cs` файл

## Запуск
Сервису нужно подключение к FileStoring, без него анализировать будет нечего

Поднять БД (порт 5433)
```
docker run --name analysis-postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=analysis_db -p 5433:5432 -d postgres:17
```

Запустить
```
cd HW3/FileAnalysis/FileAnalysis
dotnet run
```

Анализ (нужно поменять айдишник, его возвращает Storage при загрузке)
```
curl -H "Content-Type: application/json" -d '{"artifactId":"<id>","studentName":"Amir","assignmentId":"hw3"}' http://localhost:6702/reports
```

Отчёты
```
curl http://localhost:6702/assignments/hw3/reports
```


## Внешнее взаимодействие
| Куда | Как | Параметры | Ответы |
|---|---|---|---|
| `/reports` | `POST` | `artifactId, studentName, assignmentId` | *201* + отчёт, *400* невалидно, *404* артефакта нет в Storage, *503* Storage/БД лежит |
| `/reports/{id}` | `GET` | — | *200* / *404* |
| `/assignments/{assignmentId}/reports` | `GET` | — | *200* + список (последний отчёт каждого студента), `[]` если сдач нет |

## Описание компонентов
- **Models**
    - `BuildReport` – студент, задание, artifactId, итог, лог правил
    - `RuleResult` – результат одного правила: имя, исход, пояснение
    - `RuleOutcome` – enum Passed / Failed / Skipped
- **Contracts**
    - `CreateReportRequest` – приходящий от Gateway; artifactId, studentName, assignmentId
    - `BuildReportResponse` – возвращаемый отчёт
- `AnalysisDbContext` – сессия работы с бд
- `IBuildReportRepository`
- `IFileStoringClient` – работа с FileStoring через HTTP
- **Analysis**
    - `IBuildRule` – реализуется каждым правилом
    - `SubmissionFile` – создаётся на основе архива и напрямую используется правилами
    - `IBuildAnalyzer` – прогоняет все правила и возвращает итог
- `IReportService` – скачивает, проверяет и сохраняет
- `ReportsController`
- **ErrorHandling**

## Помарки
- Микросервис будет хранить в себе копию данных, чтобы отдавать их одним запосом
