# Микросервис *FileStoring*
Хранит артефакты и их метаданные. Сервис использует PostgreSQL для хранения вторых, а загружаемые файлы находятся локально в `stored-files/`.

## Запуск
Перед запуском нужно поднять БД (порт 5432)
```
docker run --name storage-postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=storage_db -p 5432:5432 -d postgres:17
```

Потом запустить
```
cd HW3/FileStoring/FileStoring
dotnet run
```

### Пример использования
```
curl -F studentName=Amir -F assignmentId=hw3 -F file=@HW3/Examples/good.zip http://localhost:6701/artifacts
```


## Внешнее взаимодействие
| Куда | Как | Что делает | Ответы |
|---|---|---|---|
| `/artifacts` | `POST` | Загружает form-data: `studentName`, `assignmentId`, `file` | *201* + JSON артефакта, *400* если поля не заполнены |
| `/artifacts/{id}` | `GET` | Даёт метаданные | *200* или *404* |
| `/artifacts/{id}/content` | `GET` | Возвращает сам файл |*200* (байты, с оригинальным именем) или *404* |

## Описание компонентов
- `Artifact` (Models): сущность – Id, студент, задание, имя файла, размер, время загрузки, путь на диске

- `ArtifactResponse` (Contracts): DTO, то есть то, что уходит наружу в JSON. Внутренний путь на диске наружу не свечу, поэтому сущность и DTO это разные классы

- `StorageDbContext` (Data): это сессия работы с БД. EF Core, таблица `Artifacts`

- `IArtifactRepository`: CRUD над метаданными, прячет EF от остального кода

- `IFileStorage` / `LocalDiskFileStorage`: сохранить и прочитать байты файла

- `IArtifactService`: склеивает в один сценарий `IArtifactRepository` и `IFileStorage`. Тут идёт обработка ситуаций вроде "файл записали, а БД упала"

- `ArtifactsController`: обработка эндпоинтов с использованием `IArtifactService`

## Помарки
- **Artifact**: `Id` типа `Guid`, а не `int`. `Guid` генерируется в коде ещё до записи в БД, поэтому им сразу можно назвать файл на диске. С автоинкрементным `int` пришлось бы сначала вставить строку в БД, а уже потом узнать `Id`.
- Конфигурация параметров находится в appsettings.json, данные можно получать через IConfiguration