# Miro LLM Diagram Prompt — Inventory Management System

## UML Class Diagram Prompt

Paste this into Miro > AI > Generate Diagram:

---

Create a complete UML Class Diagram for a C# Console Application called "Inventory Management System".

The system has 3 classes:

CLASS 1: Item
Properties (public):
  + Id : int
  + Name : string
  + Price : decimal
  + Quantity : int
Constructor:
  + Item(id: int, name: string, price: decimal, quantity: int)
Methods:
  + ToString() : string

---

CLASS 2: Inventory
Fields (private):
  - items : List<Item>
  - FilePath : const string = "inventory.json"
Constructor:
  + Inventory()
Public Methods:
  + AddItem(item: Item) : void
  + RemoveItem(id: int) : void
  + UpdateItem(id: int, newName: string, newPrice: decimal, newQuantity: int) : void
  + DisplayItems() : void
  + SearchItem(id: int) : void
  + ItemExists(id: int) : bool
Private Methods:
  - LoadData() : void
  - SaveData() : void

---

CLASS 3: Program (static entry point)
Fields:
  - inventory : Inventory  [static]
Methods (all static):
  + Main(args: string[]) : void
  + AddItem() : void
  + RemoveItem() : void
  + UpdateItem() : void
  + SearchItem() : void
  - ReadInt(prompt: string, defaultValue: int) : int
  - ReadDecimal(prompt: string, defaultValue: decimal) : decimal

---

RELATIONSHIPS:
1. Program depends on Inventory — draw a dashed arrow labeled "uses"
2. Inventory has a composition with Item — draw a filled diamond arrow from Inventory to Item, labeled "1..*" (one Inventory contains many Items)
3. Program depends on Item — draw a dashed arrow labeled "creates"

---

DATA FLOW NOTES (add as sticky notes on the board):
- Startup: Program instantiates Inventory → LoadData() reads inventory.json → List<Item> is populated
- Add/Remove/Update: Program calls Inventory method → List<Item> is modified → SaveData() writes to inventory.json
- Display/Search: Inventory reads List<Item> → outputs formatted text to Console

---

Additional notes:
- Language: C# (.NET)
- Architecture pattern: Separation of Concerns
- Persistence: System.Text.Json serialization to inventory.json
- Input safety: ReadInt() and ReadDecimal() handle bad user input gracefully

Style: Blue class headers, white body, clear arrows with labels, title at top: "Inventory Management System — UML Class Diagram"

---

## Sequence Diagram Prompt (Add Item Flow)

Paste this separately to generate a Sequence Diagram:

---

Create a UML Sequence Diagram titled "Inventory Management System — Add Item Flow".

Participants (in order left to right):
- User
- Program
- Inventory
- inventory.json (File System)

Sequence of messages:
1. User -> Program : Enter choice "1" (Add Item)
2. Program -> User : Prompt "Enter Item ID"
3. User -> Program : Provide ID value
4. Program -> Inventory : ItemExists(id)
5. Inventory -> Program : return false (unique ID confirmed)
6. Program -> User : Prompt "Enter Name, Price, Quantity"
7. User -> Program : Provide item details
8. Program -> Program : Create new Item object
9. Program -> Inventory : AddItem(item)
10. Inventory -> Inventory : items.Add(item)
11. Inventory -> inventory.json : SaveData() — write JSON
12. Inventory -> Program : Print "Item added successfully."
13. Program -> User : Show confirmation message
