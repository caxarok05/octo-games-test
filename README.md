# Octo Games Unity Developer Test

Этот репозиторий содержит решение тестового задания. Проект разделён по задачам, поэтому каждую часть можно проверять отдельно.

## Где находятся решения

### Task 1 — Coding Principles

Расположение:
`Assets/Client/Scripts/Task1/task1.md`

### Task 2 — Save / Load Utility

Расположение:
`Assets/Client/Scripts/Task2`

Содержит переиспользуемую JSON save/load utility:

* `ISaveLoadService.cs` — публичный API для сохранения и загрузки.
* `JsonFileSaveLoadService.cs` — реализация сохранения в JSON-файл с безопасной загрузкой и транзакционным сохранением.
* `SaveLoadConfig.cs` — конфигурация путей сохранения, имени папки и расширения файла.
* `GameDataService.cs` — пример использования save/load service для проектных данных.
* `Data/` — примеры сериализуемых data-классов.

### Task 3 — Popup / UI System

Расположение:
`Assets/Client/Scripts/Task3`

Содержит простую popup-систему с разделением View / Presenter:

* `PopupData.cs` — данные попапа: title, body и buttons.
* `PopupView.cs` — Unity view references и логика show/hide.
* `PopupPresenter.cs` — инициализация попапа, callbacks и cleanup.
* `PopupFactory.cs` — создание попапов и кнопок.
* `PopupButtonView.cs` — wrapper для кнопки.
* `task3.md` — пояснение, какие Unity components используются для popup prefab и почему.

Связанные префабы:

* `Assets/Client/Prefabs/ExamplePopUp.prefab`
* `Assets/Client/Prefabs/Button.prefab`

### Task 4 — UI Performance & Refactoring

Расположение:
`Assets/Client/Scripts/Task4`

Содержит отрефакторенную версию примера с обновлением UI:

* `CharactersView.cs` — cached references, исправленный расчёт average value, null handling и ограничение частоты обновления UI.
* `Character.cs` — простой компонент с данными персонажа, который используется во view.
* `task4.md` — пояснение исправлений и решений, связанных с производительностью.

### Task 5 — Gameplay / State Logic

Расположение:
`Assets/Client/Scripts/Task5`

Содержит небольшую систему отслеживания gameplay entities:

* `IGameplayEntity.cs` — контракт gameplay entity.
* `GameplayEntity.cs` — базовая MonoBehaviour-реализация entity.
* `IGameplayEntityService.cs` — контракт сервиса.
* `GameplayEntityService.cs` — регистрация entities, получение active entities и cleanup невалидных ссылок.
* `Enemy.cs` — простой пример entity.
* `task5.md` — reasoning и заметки по production use.
