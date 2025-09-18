# AsciiWordle

**AsciiWordle** is a console game written in C#, inspired by the popular word game **Wordle**. The player has to guess a hidden 5-letter word within 5 attempts. Letters that are correct and in the right position are highlighted in green, letters that are in the word but in the wrong position are yellow, and incorrect letters are gray.

https://github.com/user-attachments/assets/342e166d-ccd4-4d49-8e62-a54d7ff9d2be

---

## Technologies
- **C# (.NET 6+)** — main programming language  
- **System.Console** — rendering and input handling  
- **System.IO** — reading word list from a file
- **System.Threading.Tasks** — delays between rounds

---

## Controls
- **Typing the word + Enter** — submit guess

---

## Installation & Run

### Requirements
- [.NET SDK 6.0+](https://dotnet.microsoft.com/download)

### Steps
```bash
git clone https://github.com/maksimsavicev/AsciiWordle.git
cd AsciiWordle
dotnet build
dotnet run
