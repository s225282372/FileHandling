# 🧍 Population Management System

This is a **C# Console Application** that manages a population database using text files and in-memory indexes.  
The program demonstrates data management, indexing, file I/O, and menu-driven interaction in C#.

---

## 🚀 Overview

This system allows users to:
- Load population data from a text file (`PopulationData.txt`)
- Add new people with personal details
- Search for people by ID using **binary search indexing**
- Update a person’s address
- Display all records
- Automatically save changes to an output file when exiting

It’s a small-scale example of how data can be efficiently stored and retrieved using **indexing techniques** rather than direct file searches.

---

## 🧩 Key Features

✅ **Add New People** — Enter ID, name, address, phone, and date of birth  
✅ **Search by ID** — Fast lookup using a sorted binary search index  
✅ **Update Address** — Modify and save updated address info  
✅ **Display All People** — List everyone currently in memory  
✅ **File I/O Persistence** — Reads from `PopulationData.txt` and writes to `OutputPopulationData.txt` on exit  

---

## 🛠️ Tech Stack

| Category | Technology |
|-----------|-------------|
| Language | C# |
| Framework | .NET (Console App) |
| IDE | Visual Studio |
| Data Storage | Text file (CSV format) |
| Data Structures | ArrayList, Binary Search Index |

---

## 🧱 Architecture Overview

```
Prac12_REAttempt/
│
├── Person.cs             # Stores person details and display logic
├── PopulationList.cs     # Manages all Person objects, handles reading/writing data
├── Index.cs              # Represents an ID and its position in the main list
├── IndexList.cs          # Maintains a sorted index for binary searching
└── Program.cs            # Entry point with the user menu and program control flow
```

---

## ⚙️ How It Works

1. **Program Start**  
   - Reads existing people from `PopulationData.txt`  
   - Builds an index for quick searching  

2. **User Menu**  
   - Choose to add, update, search, or display records  

3. **Indexing**  
   - Each record has an ID; an **IndexList** stores IDs in sorted order  
   - Binary search makes finding a person fast  

4. **Program Exit**  
   - Writes all data to `OutputPopulationData.txt` automatically  

---


## 🧠 Concepts Demonstrated

- Object-Oriented Programming (Encapsulation & Methods)  
- File handling with `StreamReader` / `StreamWriter`  
- ArrayList manipulation  
- Binary search and insertion sort for indexing  
- Menu-driven console interaction  

---

## 📜 License

**Maselaelo Glen**

You’re free to use and modify it for learning or demonstration purposes.
