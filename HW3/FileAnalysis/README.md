# Микросервис FileAnalysis

Проверка происходит через `System.IO.Compression.ZipArchive`: он позволяет проверять наличие файлов без разархивирования и сложной логики.

**Сервис проверяет (последовательно):**
- Файл не пустой
- Открывается как zip
- Есть решение (файл формата `.sln` или `.slnx`)
- Есть хотя бы один проект (`.csproj`)
- Есть хотя бы один `.cs` файл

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
