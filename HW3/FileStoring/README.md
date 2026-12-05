## Описание компонентов
- `Artifact` (Models): сущность – Id, студент, задание, имя файла, размер, время загрузки, путь на диске

- `ArtifactResponse` (Contracts): DTO, то есть то, что уходит наружу в JSON. Внутренний путь на диске наружу не свечу, поэтому сущность и DTO это разные классы

- `StorageDbContext` (Data): EF Core, таблица `Artifacts`

- `IArtifactRepository`: CRUD над метаданными, прячет EF от остального кода

- `IFileStorage` / `LocalDiskFileStorage`: сохранить и прочитать байты файла

- `IArtifactService`: склеивает 4 и 5 в один сценарий. Сюда же пойдёт обработка ситуаций вроде "файл записали, а БД упала"

- `ArtifactsController`: эндпоинты вроде POST /artifacts (загрузка), GET /artifacts/{id} (метаданные), GET /artifacts/{id}/content (файл)
