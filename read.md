# 📦 Inventory Management System

> A C# Console Application — LexCourse Checkpoint-1 Individual Project  
> **Deadline:** 2026-04-03

---

## 📌 Project Overview

A console-based Inventory Management System built with **C# (.NET)**. The app allows users to **add, remove, update, search, and display** inventory items through an interactive menu. All data is **persisted to a JSON file** (`inventory.json`) so items are saved between sessions.

---

## 🗂️ Project Structure

```
Inventory Management/
├── Program.cs          → Entry point: main menu loop + user input handlers
├── Inventory.cs        → Core logic: CRUD operations + JSON file persistence
├── Item.cs             → Data model: Item class with Id, Name, Price, Quantity
├── inventory.json      → Auto-generated data file (persists inventory state)
└── Inventory Management.csproj
```

---

## 🏗️ Classes & Architecture

### `Item` (Item.cs)
Represents a single inventory item.

| Property   | Type      | Description                    |
|------------|-----------|--------------------------------|
| `Id`       | `int`     | Unique identifier for the item |
| `Name`     | `string`  | Name/description of the item   |
| `Price`    | `decimal` | Unit price of the item         |
| `Quantity` | `int`     | Stock quantity                 |

**Method:**
- `ToString()` — Formats item as a neat console row.

---

### `Inventory` (Inventory.cs)
Manages the collection of items and handles file I/O.

| Method                                          | Description                                      |
|-------------------------------------------------|--------------------------------------------------|
| `AddItem(Item item)`                            | Adds a new item (checks for duplicate ID first)  |
| `RemoveItem(int id)`                            | Removes item by ID                               |
| `UpdateItem(int id, name, price, qty)`          | Updates item fields (skips fields left blank)    |
| `DisplayItems()`                                | Prints all items to console                      |
| `SearchItem(int id)`                            | Finds and displays a single item by ID           |
| `ItemExists(int id)`                            | Returns bool — checks if ID is already taken     |
| `LoadData()` *(private)*                        | Loads item list from `inventory.json` on startup |
| `SaveData()` *(private)*                        | Writes item list to `inventory.json` after change|

---

### `Program` (Program.cs)
Entry point. Runs the interactive menu loop.

| Method            | Description                                          |
|-------------------|------------------------------------------------------|
| `Main()`          | Menu loop — reads user choice and dispatches actions |
| `AddItem()`       | Prompts user for item details and calls `AddItem`    |
| `RemoveItem()`    | Prompts for ID and calls `RemoveItem`                |
| `UpdateItem()`    | Prompts for new values (blank = keep current)        |
| `SearchItem()`    | Prompts for ID and calls `SearchItem`                |
| `ReadInt()`       | Safe integer input with default value support        |
| `ReadDecimal()`   | Safe decimal input with default value support        |

---

## 🖥️ Menu Options

```
--- Inventory Management System ---
1. Add Item
2. Remove Item
3. Update Item
4. Display All Items
5. Search Item
6. Exit
```
> You can also type `exit` (case-insensitive) to quit.

---

## 💾 Data Persistence

- Data is stored in **`inventory.json`** (auto-created in the app's working directory).
- On startup the app **reads** from file → populates the in-memory list.
- After every **Add / Remove / Update** operation, the list is **saved back** to file.
- Uses `System.Text.Json` for serialization/deserialization.

**Sample `inventory.json`:**
```json
[
  {
    "Id": 1,
    "Name": "Laptop",
    "Price": 999.99,
    "Quantity": 5
  }
]
```

---

## ✅ Features Implemented

- [x] Add new item (with duplicate ID check)
- [x] Remove item by ID
- [x] Update item fields (partial update supported — leave blank to skip)
- [x] Display all items in a formatted table
- [x] Search item by ID
- [x] Persistent storage via JSON file
- [x] Input validation (safe integer and decimal parsing)
- [x] Error handling with try/catch throughout

---

## 🚀 How to Run

1. Open the project in **Visual Studio** or **VS Code** with the C# extension.
2. Build and run:
   ```bash
   dotnet run
   ```
3. Follow the on-screen menu prompts.

---

## 🛠️ Tech Stack

| Technology         | Usage                          |
|--------------------|--------------------------------|
| C# / .NET          | Core language & runtime        |
| `System.Text.Json` | JSON serialization (data file) |
| `System.Linq`      | List querying / searching      |
| Console API        | User interface (CLI)           |

---

## 📋 Project Requirements Checklist (LexCourse)

| Requirement                              | Status |
|------------------------------------------|--------|
| Console Application (C#)                | ✅     |
| Separate class files                     | ✅     |
| Classes defined (`Item`, `Inventory`)    | ✅     |
| Objects and Lists used                   | ✅     |
| Menu system (Console App)               | ✅     |
| Add / Edit / Delete / Display operations | ✅     |
| Save & Read from file                    | ✅     |
| Simple & clean structure                 | ✅     |

---

## 👤 Author

- **Project:** Inventory Management (Project-III)
- **Course:** LexCourse — Checkpoint-1
- **Language:** C# (.NET Console App)