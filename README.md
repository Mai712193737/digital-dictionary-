# Digital Dictionary

**A Functional Approach to Digital Word Management**

A desktop-based digital dictionary application developed using F# and Windows Forms, designed to provide efficient word management, intelligent search capabilities, and persistent data storage using JSON.

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Key Features](#2-key-features)
3. [Technologies and Tools](#3-technologies-and-tools)
4. [Functional Programming Concepts](#4-functional-programming-concepts)
5. [Project Architecture](#5-project-architecture)
6. [Proposed Directory Structure](#6-proposed-directory-structure)
7. [Application Workflow](#7-application-workflow)
8. [Installation and Setup](#8-installation-and-setup)
9. [How to Run](#9-how-to-run)
10. [Usage Guide](#10-usage-guide)
11. [Data Storage and Persistence](#11-data-storage-and-persistence)
12. [Testing](#12-testing)
13. [Screenshots](#13-screenshots)
14. [Team Members and Contributions](#14-team-members-and-contributions)
15. [GitHub Collaboration Workflow](#15-github-collaboration-workflow)
16. [Academic Context](#16-academic-context)
17. [Future Improvements](#17-future-improvements)
18. [License](#18-license)

---

## 1. Project Overview

Digital Dictionary is a desktop application developed as a team project for the Functional Programming course (PL-3).

The application aims to provide users with a simple and organized way to manage a digital dictionary through a graphical user interface.

Users can add new words, update existing definitions, delete dictionary entries, and search for words using exact or partial keyword matching.

The dictionary data is represented using the immutable `Map` collection in F#, while JSON is intended to provide persistent storage between application sessions.

The project emphasizes functional programming principles, modular design, and collaborative software development practices.

## 2. Key Features

The application is designed around the following core features:

### 2.1 Word Management

- **Add Entries:** Add new words along with their definitions.
- **Update Entries:** Modify definitions of existing words.
- **Delete Entries:** Remove words from the dictionary.

### 2.2 Search Functionality

- **Exact Search:** Find a word using its complete name.
- **Partial Search:** Find entries containing a specified keyword.
- **Case-Insensitive Search:** Search without distinguishing between uppercase and lowercase letters.

### 2.3 Data Persistence

- Store dictionary entries in a JSON file.
- Load previously saved dictionary data.
- Preserve dictionary information between application sessions.

### 2.4 Graphical User Interface

- Windows Forms desktop interface.
- Input fields for words and definitions.
- Search functionality.
- Buttons for dictionary operations.
- Organized display of dictionary entries.

> **Implementation Status:** The features above represent the project requirements and intended functionality. Their completion status will be updated as development progresses.

## 3. Technologies and Tools

| Technology | Purpose |
|---|---|
| F# | Primary programming language |
| .NET | Application framework and runtime |
| Windows Forms | Desktop graphical user interface |
| F# Map | Immutable dictionary data structure |
| JSON | Data serialization and persistence |
| System.IO | File reading and writing |
| Git | Version control |
| GitHub | Source code hosting and team collaboration |

## 4. Functional Programming Concepts

This project is designed to demonstrate important functional programming concepts using F#.

### 4.1 Immutable Data

The dictionary is intended to use F# `Map` to represent word-definition pairs.

F# `Map` is immutable, meaning that dictionary operations produce updated maps rather than modifying the original collection.

### 4.2 First-Class Functions

Functions can be passed as arguments, returned from other functions, and assigned to values.

This concept can be applied to reusable dictionary operations and search predicates.

### 4.3 Pattern Matching

Pattern matching provides a structured way to handle different execution cases.

It can be used to handle:

- Existing and missing dictionary entries.
- Successful and unsuccessful search results.
- Valid and invalid user input.
- File loading and error handling.

### 4.4 Functional Collection Operations

F# collection functions such as `Map.add`, `Map.remove`, `Map.tryFind`, `Map.filter`, and `Map.toList` can be used to implement dictionary functionality.

### 4.5 Functional Design Principles

The implementation aims to favor:

- Immutable data structures.
- Small and reusable functions.
- Separation of responsibilities.
- Predictable function behavior.
- Reduced unnecessary state mutation.

## 5. Project Architecture

The proposed architecture separates the application into logical responsibilities to improve maintainability and readability.

| Component | Responsibility |
|---|---|
| Domain | Dictionary data types and core operations |
| Services | Search and file persistence operations |
| UI | Windows Forms interface and user interactions |
| Application Entry Point | Application initialization and execution |

The graphical interface communicates with the underlying dictionary operations through appropriate application functions.

The architecture is a proposed design and will be adjusted to match the final implementation.

## 6. Proposed Directory Structure

The following structure is a proposed organization, not a verified description of the current repository.

```text
digital-dictionary/
│
├── src/
│   └── DictionaryApp/
│       │
│       ├── Domain/
│       │   ├── Models.fs
│       │   └── DictionaryOperations.fs
│       │
│       ├── Services/
│       │   ├── SearchService.fs
│       │   └── FileService.fs
│       │
│       ├── UI/
│       │   ├── MainForm.fs
│       │   └── UIHelpers.fs
│       │
│       ├── Program.fs
│       └── DictionaryApp.fsproj
│
├── tests/
│   └── DictionaryApp.Tests/
│
├── data/
│   └── dictionary.json
│
├── docs/
│   └── screenshots/
│
├── .gitignore
└── README.md
```

> **Important:** F# project files require compilation-order awareness. Source files must be included in the `.fsproj` in dependency order, with foundational types and operations compiled before files that depend on them.

## 7. Application Workflow

The intended application workflow is:

1. The application starts.
2. Previously saved dictionary data is loaded from the JSON file, if available.
3. The user interacts with the Windows Forms interface.
4. The user selects a dictionary operation.
5. The application processes the request using F# functions.
6. The dictionary state is updated through immutable Map operations.
7. Search results or updated entries are displayed.
8. Updated dictionary data is saved to the JSON file.

## 8. Installation and Setup

### Prerequisites

Before running the application, ensure that the following are available:

- Windows operating system.
- .NET SDK compatible with the project target framework.
- Git.
- An IDE or editor that supports F# development, such as Visual Studio.

### Clone the Repository

```bash
git clone https://github.com/Mai712193737/digital-dictionary-.git
```

### Navigate to the Project Directory

```bash
cd digital-dictionary-
```

### Open the Project

Open the solution or F# project file in your preferred development environment.

> The exact project path and target .NET version will be documented after the project setup is finalized.

## 9. How to Run

Once the F# project has been created and configured:

```bash
dotnet restore
dotnet build
```

To run the application, navigate to the directory containing the application project file and execute:

```bash
dotnet run
```

The application requires a compatible Windows target because Windows Forms is a Windows-specific UI framework.

## 10. Usage Guide

The following describes the intended user interactions.

| Operation | Description |
|---|---|
| Add Word | Enter a word and its definition, then add it to the dictionary. |
| Update Word | Select an existing word and provide its updated definition. |
| Delete Word | Select a dictionary entry and remove it. |
| Search Word | Enter a complete word or partial keyword to find matching entries. |
| View Entries | Display dictionary entries through the graphical interface. |

Detailed instructions and screenshots will be added after the GUI implementation is completed.

## 11. Data Storage and Persistence

The project uses JSON as the intended external data storage format.

Dictionary information is represented in memory using F# `Map`.

A serialization layer will convert dictionary data into a JSON-compatible representation when saving and reconstruct it when loading.

The implementation may use appropriate .NET JSON serialization libraries.

The persistence functionality is intended to support:

- Saving dictionary entries.
- Loading existing entries.
- Handling missing files.
- Handling invalid or corrupted data.
- Preserving data between application sessions.

The exact serialization implementation will be documented once finalized.

## 12. Testing

Testing is an important part of ensuring that dictionary operations behave correctly.

The planned testing scope includes:

| Test Area | Expected Verification |
|---|---|
| Add Entry | New words are added correctly. |
| Duplicate Entry | Existing words are handled according to the defined validation rules. |
| Update Entry | Existing definitions are updated correctly. |
| Missing Entry | Updating or deleting a missing word is handled correctly. |
| Delete Entry | Selected words are removed. |
| Exact Search | Complete word matching works correctly. |
| Partial Search | Partial keyword matching returns relevant entries. |
| Case-Insensitive Search | Different letter cases produce equivalent search results. |
| JSON Saving | Dictionary data is saved correctly. |
| JSON Loading | Previously saved entries are restored correctly. |

Unit testing will be organized according to the testing framework selected for the project.

> Test execution results and coverage statistics will be added only after actual tests have been implemented and executed.

## 13. Screenshots

Application screenshots will be added here after the Windows Forms interface is implemented.

**Main Interface**

*[Screenshot to be added]*

**Dictionary Management**

*[Screenshot to be added]*

**Search Results**

*[Screenshot to be added]*

Suggested screenshot locations:

```text
docs/
└── screenshots/
    ├── main-interface.png
    ├── dictionary-management.png
    └── search-results.png
```

## 14. Team Members and Contributions

This project is developed collaboratively by a team of seven members.

Each member is responsible for a specific development area, with contributions tracked through Git and GitHub.

| Member | Responsibility | GitHub Username |
|---|---|---|
| Member 1 | Project Setup & Data Model | [Username] |
| Member 2 | Add & Update Operations and Unit Tests | [Username] |
| Member 3 | Delete Operations, Statistics & Unit Tests | [Username] |
| Member 4 | Search & Filtering Engine | [Username] |
| Member 5 | JSON File Persistence | [Username] |
| Member 6 | Windows Forms UI Design | [Username] |
| Member 7 | UI Integration & Seed Data | [Username] |

**Team Members:**

1. Mai Ahmed Abdellateef
2. Salma Abdelrahman
3. Mostafa Khalid Mohamed Mohamed
4. Youssef Shawkat
5. Anas Mostafa Soliman
6. Ahmed Khalid
7. Ebtesam Abdel Gawad Mohamed Abdel Gawad

Actual responsibilities and contributions will be updated based on completed work and GitHub activity.

## 15. GitHub Collaboration Workflow

GitHub is used to coordinate development, track changes, and maintain a shared project history.

### 15.1 Branching Strategy

Each team member should work on a dedicated feature branch rather than directly modifying the `main` branch.

Example:

```bash
git checkout main
git pull origin main

git checkout -b feature/add-update
```

### 15.2 Making Changes

After implementing a feature:

```bash
git add .
git commit -m "feat: implement dictionary entry creation"
```

### 15.3 Pushing Changes

```bash
git push -u origin feature/add-update
```

### 15.4 Pull Requests

After pushing the branch:

1. Open the GitHub repository.
2. Create a Pull Request.
3. Select `main` as the base branch.
4. Provide a clear description of the changes.
5. Request a review from another team member.
6. Merge after the changes have been reviewed and approved.

### 15.5 Keeping Branches Updated

Before starting additional work:

```bash
git checkout main
git pull origin main

git checkout feature/add-update
git merge main
```

### 15.6 Commit Message Convention

The team follows the Conventional Commits style.

| Prefix | Purpose | Example |
|---|---|---|
| feat | New functionality | `feat: add dictionary search` |
| fix | Bug fixes | `fix: handle missing entries` |
| refactor | Code improvements | `refactor: simplify search logic` |
| test | Testing changes | `test: add dictionary unit tests` |
| docs | Documentation | `docs: update README` |
| chore | Maintenance | `chore: configure project structure` |

### 15.7 Contribution Requirements

All seven team members are expected to actively participate in the shared repository.

Contributions should include genuine development activity, such as:

- Cloning and pulling repository changes.
- Creating and working on feature branches.
- Committing code changes.
- Pushing contributions to GitHub.
- Reviewing and merging Pull Requests.
- Collaborating with other team members.

All required contributions must be recorded on GitHub at least five days before the project discussion date, according to the course requirements.

## 16. Academic Context

**Course:** Functional Programming (PL-3)

**Project:** Digital Dictionary

**Programming Language:** F#

**Application Type:** Windows Desktop Application

**Team Size:** 7 Members

### Learning Objectives

The project provides practical experience with:

- F# programming.
- Functional programming concepts.
- Immutable data structures.
- Map-based data management.
- Pattern matching.
- Higher-order functions.
- File handling and JSON persistence.
- Windows Forms development.
- Git and GitHub collaboration.
- Software testing and documentation.

## 17. Future Improvements

Potential future enhancements include:

- Dictionary categories and word grouping.
- Advanced filtering and sorting.
- Improved input validation.
- Import and export functionality.
- Enhanced user interface design.
- Additional dictionary management capabilities.

These improvements are optional ideas and are not part of the confirmed core requirements.

## 18. License

No open-source license has been selected for this project yet.

The repository's licensing terms will be determined by the project owners and applicable academic requirements.

---

**Digital Dictionary** — Functional Programming Project

Developed with F# as part of the PL-3 course.
