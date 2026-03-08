# InstallerCreator

[![en](https://img.shields.io/badge/lang-en-red.svg)](README.md)
[![uk](https://img.shields.io/badge/lang-uk-blue.svg)](README.uk-ua.md)

WPF-додаток для генерації нових проєктів інсталяторів ігор з шаблонів для проєкту Ukrainify.

## 🎯 Призначення

InstallerCreator спрощує процес створення нових інсталяторів локалізації ігор шляхом:
- Генерації шаблонної структури проєкту
- Заповнення файлів шаблону ігровою інформацією
- Додавання стилізованих ігрових зображень
- Включення лише тих бібліотек виявлення ігор, що потрібні для вибраних платформ

## 🖥️ Інтерфейс

Додаток надає просту форму з наступними полями:
- **Hero image** - Вибір банерного зображення (800x250)
- **Logo image** - Вибір логотипа
- **GameTitle** - Відображувана назва гри
- **GameIdentifiers** - Кодові назви гри в магазинах (розділені крапкою з комою)
- **AssemblyName** - Назва .NET збірки для інсталятора
- **ProjectName** - Назва папки проєкту (без пробілів)
- **Supported Platforms** - Прапорці для Steam, GOG та Epic Games Store

## 🛠️ Збірка

```bash
cd Tools/InstallerCreator
dotnet publish -c Release
# або використовуйте основний скрипт збірки з кореня проєкту
../../build.ps1
```

### Додавання нових змінних шаблону
1. Додайте змінну до файлів шаблону з синтаксисом `{VariableName}`
2. Оновіть `ProjectCreator.cs` для включення заміни:
   ```csharp
   ReplaceInFile(path, "{VariableName}", replacementValue);
   ```

### Модифікація шаблону
Редагуйте файли в директорії `InstallerProjectTemplate/` для зміни структури згенерованого проєкту.

## 🚀 Використання

### Запуск додатку
```bash
cd Publish/Tools/InstallerCreator
InstallerCreator.exe
```

### Створення нового інсталятора
1. Заповніть всі обов'язкові поля у формі
2. Виберіть зображення hero та logo
3. Відмітьте платформи, на яких доступна гра (Steam, GOG, Epic Games Store)
4. Натисніть "Create Installer Project"
5. Новий проєкт буде створено у вибраній цільовій директорії як `Ukrainify.{ProjectName}`
6. Відкрийте рішення в Visual Studio та додайте новий проєкт до рішення
7. **Заповніть Metadata.cs** інформацією про гру:
   - Структура файлу вже згенерована з `Common` та `PlatformSpecificLocalizations`
   - Пройдіть через кожне поле та заповніть або видаліть за потреби:

   **Важлива примітка:** Якщо ваша локалізація працює однаково на всіх платформах, ви можете використовувати **тільки `Common` метадані** і замінити `PlatformSpecificLocalizations` на порожній словник:

   ```csharp
   public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
     = new Dictionary<string, MetadataEntry>();
   ```

   **Спільний MetadataEntry:**
   - **`executable`** - Назва виконуваного файлу гри (напр., `"Game.exe"`)
     - **Видаліть параметр** якщо відрізняється для кожної платформи
   - **`markerFile`** - Файл для визначення платформи (напр., `"steam_api.dll"`)
     - **Видаліть параметр** якщо відрізняється для кожної платформи
   - **`changedFiles`** - Файли для модифікації (напр., `["Game.exe"]`)
     - **Видаліть параметр** якщо немає файлів для зміни
   - **`addedFiles`** - Список файлів локалізації для додавання (напр., `["ukr/0", "ukr/1"]`)
     - **Видаліть параметр** якщо немає файлів для додавання

   **Специфічний для платформи MetadataEntry (Steam, GOG, Epic):**
   Заповнюйте цей розділ лише якщо ваша локалізація відрізняється між платформами.
   - **`executable`** - Назва виконуваного файлу для платформи
     - **Видаліть параметр** якщо використовується спільний виконуваний файл
   - **`markerFile`** - Файл для визначення платформи
     - **Видаліть параметр** якщо не потрібен для визначення
   - **`changedFiles`** - Файли для модифікації для цієї платформи
     - **Видаліть параметр** якщо немає файлів для зміни
   - **`addedFiles`** - Специфічні для платформи файли для додавання
     - **Видаліть параметр** якщо немає додаткових файлів

   **Видаліть цілі записи платформ**, які ви не підтримуєте.

   Приклад (тільки Common):
   ```csharp
   public MetadataEntry Common { get; } = new MetadataEntry(
     executable: "MyAwesomeGame.exe",
     changedFiles: new[] { "MyAwesomeGame.exe", "data/config.xml" },
     addedFiles: new[] { "localization/text.dat", "localization/audio/", "localization/fonts/" }
   );

   public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
     = new Dictionary<string, MetadataEntry>();
   ```

   Приклад (специфічний для платформи):
   ```csharp
   public MetadataEntry Common { get; } = new MetadataEntry(
     addedFiles: new[] { "shared/assets/", "shared/ui/" }
   );

   public IReadOnlyDictionary<string, MetadataEntry> PlatformSpecificLocalizations { get; }
     = new Dictionary<string, MetadataEntry>
     {
       ["steam"] = new MetadataEntry(
         executable: "MyGameSteam.exe",
         markerFile: "steam_api64.dll",
         changedFiles: new[] { "MyGameSteam.exe" },
         addedFiles: new[] { "platform/steam/overlay.dll" }
       ),
       ["gog"] = new MetadataEntry(
         executable: "MyGameGOG.exe",
         markerFile: "goggame-1234567890.info",
         changedFiles: new[] { "MyGameGOG.exe", "gog/config.ini" }
       ),
       ["epic"] = new MetadataEntry(
         executable: "MyGameEpic.exe",
         markerFile: "EOSSDK-Win64-Shipping.dll",
         changedFiles: new[] { "MyGameEpic.exe" },
         addedFiles: new[] { "platform/epic/services.dat" }
       )
     };
   ```
8. **Реалізуйте логіку локалізації** в `Installer.cs`:
   - Перевизначте метод `OnInstall()` для визначення файлових операцій
   - Додайте логіку вилучення ресурсів для виконуваних файлів та архівів
   - Приклад: Вилучіть локалізований виконуваний файл та розпакуйте папки з даними

### Згенерована структура
```
Installers/Ukrainify.{ProjectName}/
├── Ukrainify.{ProjectName}.csproj    # Файл проєкту
├── App.cs                           # Точка входу додатку
├── Installer.cs                     # Логіка інсталятора
├── Metadata.cs                      # Метадані гри
├── Properties/
│   └── AssemblyInfo.cs              # Інформація про збірку
├── Branding/
│   ├── hero.png                    # Банер
│   └── logo.png                    # Логотип
└── Resources/
    └── localization                # Вбудовані файли перекладів
```

## 📝 Змінні шаблону

Створювач інсталяторів замінює ці заповнювачі в файлах шаблону:

| Змінна | Опис | Приклад |
|----------|-------------|---------|
| `{ProjectName}` | Назва папки проєкту | `A_Short_Hike` |
| `{AssemblyName}` | Назва .NET збірки | `Ukrainify.A_Short_Hike` |
| `{GameTitle}` | Відображувана назва | `A Short Hike` |
| `{GameIdentifiers}` | Кодові назви гри в магазинах | `"AShortHike", "ashorthike"` |
| `{Year}` | Поточний рік | `2026` |
| `{DetectorUsings}` | `using`-директиви для детекторів вибраних платформ | *(генерується)* |
| `{DetectorInstances}` | Виклики конструкторів детекторів для вибраних платформ | *(генерується)* |
| `{DetectorProjectReferences}` | MSBuild `ProjectReference` записи для вибраних платформ | *(генерується)* |

## 🐛 Виправлення проблем

### Поширені проблеми
- **"Template directory not found"** - Переконайтесь, що додаток запущено з правильної директорії
- **"File already exists"** - Видаліть існуючий проєкт або використайте іншу назву
- **Не вибрано жодної платформи** - Перед створенням проєкту необхідно відмітити хоча б одну платформу
