# student-records-management
Visual Programming Language CCP Project

A desktop application for managing student records with full CRUD functionality, built using C# WinForms.

## Features

- Add new students
- Update existing records
- Delete students
- Search by name
- View statistics (average marks, top student)
- JSON file-based persistence
- Multithreaded data loading
- Input validation and error handling


## Technologies

- **Language:** C# (.NET Framework 4.7.2)
- **UI Framework:** Windows Forms
- **Data Storage:** JSON (Newtonsoft.Json)
- **OOP Concepts:** Classes, Encapsulation, Constructors
- **Async Programming:** Task, Thread


## Project Structure
```
VPLAssistPlus/
├── Models/
│   └── Student.cs          # Student data model
├── Services/
│   └── DataService.cs      # Data operations & persistence
├── Data/
│   └── students.json       # JSON data file (auto-created)
└── MainForm.cs             # Main UI form
```



## How to Run

1. Clone this repository
2. Open `VPLAssistPlus.sln` in Visual Studio
3. Restore NuGet packages (Newtonsoft.Json)
4. Press F5 to run


## 👨‍💻 Author

Mahedi Raza
Course: Visual Programming Language
Institution: Iqra University



