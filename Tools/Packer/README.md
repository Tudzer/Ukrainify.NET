# Packer

[![en](https://img.shields.io/badge/lang-en-red.svg)](README.md)
[![uk](https://img.shields.io/badge/lang-uk-blue.svg)](README.uk-ua.md)

A command-line utility for compressing files using DeflateStream compression. Part of the Ukrainify development tools suite.

## 🎯 Purpose

Packer compresses files in-place using .NET's DeflateStream algorithm for further use as embedded resources.

## 🛠️ Building

```bash
cd Tools/Packer
dotnet publish
# or use the main build script from project root
```

## �🚀 Usage

```bash
# Compress a single file
Packer.exe "path/to/file.ext"

# Compress multiple files
Packer.exe "file1.ext" "file2.ext" "file3.ext"

# Compress files with spaces in names
Packer.exe "file with spaces.ext" "another file.ext"

# Compress files in-place (overwrite originals)
Packer.exe --inplace "file1.ext" "file2.ext"
```
