# Packer

[![en](https://img.shields.io/badge/lang-en-red.svg)](README.md)
[![uk](https://img.shields.io/badge/lang-uk-blue.svg)](README.uk-ua.md)

Утиліта командного рядка для стиснення файлів за допомогою алгоритму DeflateStream. Частина набору інструментів розробки Ukrainify.

## 🎯 Призначення

Packer стискає файли на місці за допомогою алгоритму DeflateStream від .NET для подальшого використання як вбудованих ресурсів.

## 🛠️ Збірка

```bash
cd Tools/Packer
dotnet publish -c Release
# або використовуйте основний скрипт збірки з кореня проєкту
../../build.ps1
```

## 🚀 Використання

```bash
# Стиснути один файл
Packer.exe "шлях/до/файлу.ext"

# Стиснути кілька файлів
Packer.exe "файл1.ext" "файл2.ext" "файл3.ext"

# Стиснути файли з пробілами в назвах
Packer.exe "файл з пробілами.ext" "інший файл.ext"

# Стиснути файли на місці (перезаписати оригінали)
Packer.exe --inplace "файл1.ext" "файл2.ext"
```
