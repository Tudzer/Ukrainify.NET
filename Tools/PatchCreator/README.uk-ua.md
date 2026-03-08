# PatchCreator

[![en](https://img.shields.io/badge/lang-en-red.svg)](README.md)
[![uk](https://img.shields.io/badge/lang-uk-blue.svg)](README.uk-ua.md)

Утиліта створення бінарних патчів з використанням бібліотеки BsDiff для створення диференційних патчів між оригінальними та зміненими файлами ігор.

## 🎯 Призначення

PatchCreator створює бінарні патчі, які можуть перетворювати оригінальні файли ігор на змінені версії, що є важливим для:
- Ефективної дистрибуції змін локалізації
- Створення оновлень для ігор
- Зменшення розмірів завантажень для модифікацій

## 🛠️ Збірка

```bash
cd Tools/PatchCreator
dotnet publish -c Release
# або використовуйте основний скрипт збірки з кореня проєкту
../../build.ps1
```

## 🚀 Використання

### Налаштування директорії
```
PatchCreator/
├── original/          # Розмістіть оригінальні файли тут
├── [поточна директорія]/     # Розмістіть змінені файли тут
└── patch/            # Згенеровані патчі з'являються тут
```

### Запуск інструменту
```bash
cd Tools/PatchCreator

# 1. Розмістіть оригінальні файли в папці 'original'
# 2. Розмістіть змінені файли в поточній директорії
# 3. Запустіть генерацію патчів
PatchCreator.exe
```

### Процес
1. **Автоматичне виявлення** - Знаходить відповідні файли між `original/` та поточною директорією
2. **Асинхронна паралельна обробка** - Створює кілька патчів одночасно з контрольованим паралелізмом
3. **Відстеження прогресу** - Показує прогрес в реальному часі для кожного файлу з таймінгом
4. **Підтримка скасування** - Гнучка обробка Ctrl+C з очищенням
5. **Генерація виводу** - Створює файли `.patch` в папці `patch/`

## 📊 Формат виводу

### Файли патчів
- **Розташування**: директорія `patch/`
- **Найменування**: Таке саме як оригінал (наприклад, `game.exe.patch`)
- **Формат**: Бінарний формат патчів BsDiff
- **Використання**: Може бути застосований з утилітою BsPatch

### Відображення прогресу
```
Creating patch for game.exe... [3s]
Creating patch for resources.dat... [1s]
Creating patch for localization.txt... [0s]
Done.
```

## 🔧 Технічні деталі

### Алгоритм
- **Бібліотека**: BsDiff (бінарний диференційний алгоритм)
- **Ефективність**: Створює малі патчі для схожих файлів
- **Формат**: Стандартний формат патчів BsDiff

### Паралельна обробка
- Використовує `Task.WhenAll` з `SemaphoreSlim` для контрольованого паралелізму
- Безпечний для потоків звіт про прогрес з блокуванням
- Поважає кількість ядер CPU для запобігання виснаження ресурсів
- Асинхронні файлові операції I/O для кращої продуктивності

### Логіка відповідності файлів
```csharp
var files = Directory.GetFiles(originalDir)
    .Select(x => (Original: x, ExpectedChangedPath: Path.Combine(dir, Path.GetFileName(x))))
    .ToList();
```

### Відстеження прогресу
- Відображення таймера в реальному часі для кожного патчу
- Безпечний для потоків вивід в консоль з позиціонуванням курсору
- Звіт про час завершення
- Підтримка скасування з очищенням

## 📝 Огляд коду

### Основний цикл обробки
```csharp
var tasks = files
    .Select((file, index) => CreateFilePatchAsync(file, patchDir, startRow + index, lockObj, semaphore, appCts.Token))
    .ToList();

await Task.WhenAll(tasks);
```

### Створення патчу
```csharp
static async Task CreateFilePatchAsync(
    (string Original, string ExpectedChangedPath) file,
    string patchDir,
    int row,
    object lockObj,
    SemaphoreSlim semaphore,
    CancellationToken cancellationToken)
{
    var original = await File.ReadAllBytesAsync(file.Original, cancellationToken);
    var changed = await File.ReadAllBytesAsync(file.ExpectedChangedPath, cancellationToken);
    
    using var patch = File.Create(patchPath);
    await Task.Run(() => BinaryPatch.Create(original, changed, patch), cancellationToken);
    await patch.FlushAsync(cancellationToken);
}
```

## 🛠️ Розробка

### Залежності
- **Бібліотека BsDiff** - Бінарний диференційний алгоритм
- **System.IO** - Файлові операції
- **System.Threading.Tasks** - Асинхронна паралельна обробка
- **System.Threading** - SemaphoreSlim для контролю паралелізму
- **.NET 8**
