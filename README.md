# Library Management System

## Project Overview

The Library Management System is a C# console application that manages books, borrowers, and borrowing activities. It allows users to add books, register borrowers, view available books, borrow books, return borrowed books, and view borrowing records.

This project started with an intentionally poorly structured implementation. The main objective was to identify design and maintainability problems in the original application and refactor it into a cleaner, more organised, and testable solution.

## Features

- Add books with title, author, and quantity.
- View registered books and their available copies.
- Register borrowers.
- View registered borrowers.
- Borrow books using borrower and book IDs.
- Return borrowed books using borrowing record IDs.
- View borrowing records, including borrower details, book details, borrowing dates, and return status.
- Validate user input and prevent invalid library operations.
- Track total and available book copies.

## Technology Stack

- C#
- .NET 9
- xUnit
- Visual Studio Code
- Git and GitHub

## Project Structure

```text
LibraryManagementSystem/
│
├── Models/
│   ├── Book.cs
│   ├── Borrower.cs
│   └── BorrowRecord.cs
│
├── Services/
│   └── LibraryService.cs
│
├── UI/
│   └── LibraryMenu.cs
│
├── LibraryManagementSystem.Tests/
│   ├── LibraryManagementSystem.Tests.csproj
│   └── LibraryServiceTests.cs
│
├── Program.cs
├── LibraryManagementSystem.csproj
├── LibraryManagementSystem.sln
└── README.md
```

## Architecture and Design Decisions

The application uses a simple separation of responsibilities to improve maintainability and readability.

### Models

The Models folder contains the core entities used by the application.

- Book represents a library book and manages its total and available copies.
- Borrower represents a registered library user.
- BorrowRecord represents a borrowing transaction and tracks whether a book has been returned.

The models use encapsulation to protect their internal state. For example, the available book count can only be modified through the appropriate borrowing and returning methods.

### Services

LibraryService contains the application's business logic. It manages books, borrowers, and borrowing records.

The service is responsible for validating operations, checking book availability, registering borrowers, processing borrowing and returning activities, and retrieving library information.

The internal collections are private, and read-only collection access is provided to other parts of the application.

### User Interface

LibraryMenu handles console interaction. It displays menu options, collects user input, calls the appropriate service methods, and displays results or error messages.

This keeps presentation logic separate from business logic.

### Program Entry Point

Program.cs is intentionally kept small. It creates the LibraryService and LibraryMenu instances and starts the application.

## Refactoring Improvements

The original implementation placed the application logic, user interface, data collections, and model definitions together in one file.

The following improvements were introduced:

1. Extracted Book, Borrower, and BorrowRecord into separate model classes.
2. Moved library operations into a dedicated LibraryService class.
3. Separated console interaction into LibraryMenu.
4. Reduced Program.cs to application startup responsibilities.
5. Applied encapsulation to model properties and internal collections.
6. Added validation to prevent invalid book, borrower, and borrowing record data.
7. Improved borrowing and returning operations to protect book inventory.
8. Introduced TotalCopies to ensure available copies cannot exceed the total inventory.
9. Added automated tests for normal operations and edge cases.
10. Improved console output and empty-state handling.

## Design Patterns and Principles

The refactoring focused on applying appropriate object-oriented design principles rather than introducing design patterns unnecessarily.

**Separation of Concerns:** Business logic, presentation logic, and domain models have distinct responsibilities.

**Encapsulation:** Model state is protected through private setters and controlled methods.

**Dependency Injection:** LibraryMenu receives LibraryService through its constructor instead of creating its own dependency.

**Single Responsibility Principle:** Classes have focused responsibilities, making the application easier to understand and maintain.

A Repository pattern was not introduced because the application uses in-memory collections and does not require database persistence. A Strategy pattern was also unnecessary because there are no multiple borrowing or pricing policies requiring interchangeable algorithms.

## Getting Started

### Prerequisites

- .NET 9 SDK
- Git
- Visual Studio Code or another C# compatible editor

### Clone the Repository

```bash
git clone https://github.com/jacobOpintan/LibraryManagementSystem.git
```

Navigate into the project directory:

```bash
cd LibraryManagementSystem
```

### Build the Application

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

The console menu will appear, allowing you to interact with the library system.

## Running Automated Tests

The project uses xUnit for automated testing.

Run the tests with:

```bash
dotnet test
```

The test suite currently contains 16 tests covering library operations, input validation, borrowing and returning behaviour, and important edge cases.

## Assumptions and Known Limitations

- The application uses in-memory collections for data storage.
- Data is not persisted when the application closes.
- Sample books and a borrower are created when LibraryService is initialised.
- Each book and borrower receives an automatically generated ID during the application's lifetime.
- The application is designed as a console application rather than a web or desktop application.
- There is no authentication or role-based access control.
- The application does not support multiple library branches or concurrent users.

## Future Improvements

Possible future enhancements include:

- Database persistence using Entity Framework Core.
- A web-based user interface.
- Borrowing due dates and overdue tracking.
- Authentication and user roles.
- Search and filtering functionality.
- More detailed borrowing reports.

## Author

Jacob Opintan

GitHub: https://github.com/jacobOpintan