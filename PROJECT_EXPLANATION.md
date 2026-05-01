# Accessibility Places Hub - Project Explanation

## 1. Project Idea

This is a **Windows Forms C# application** for helping people with disabilities find suitable places and helping place owners register and manage accessibility services.

The application supports:

- User registration for people with disabilities
- Place owner registration
- Login for both account types
- Searching for places with filters
- Matching places based on the user's disability
- Editing user profile data
- Editing place profile data
- Saving data in a simple JSON file

---

## 2. Technologies Used

The project was built using:

- **C#**
- **.NET 9 Windows Forms**
- **System.Text.Json** for JSON serialization
- **Windows Forms Designer-style files**

### Important note

No external NuGet packages or third-party libraries were installed.

We only used built-in .NET libraries that come with the SDK.

---

## 3. Project Structure

### Main folders

- `Forms`
- `Models`
- `Services`
- `Styling`
- `Data`

### Purpose of each folder

#### `Forms`

Contains the application screens.

Each screen is split into:

- `FormName.cs` for logic
- `FormName.Designer.cs` for UI controls and layout

This follows the normal Visual Studio Windows Forms style.

#### `Models`

Contains the main business objects such as:

- users
- place owners
- place profile
- enums
- app data container

#### `Services`

Contains business logic and data handling, such as:

- loading and saving JSON data
- login
- registration
- search and filtering
- disability matching rules

#### `Styling`

Contains reusable UI theme settings such as:

- colors
- fonts
- button styles
- card layout helpers

#### `Data`

Contains the JSON file:

- `app-data.json`

This file acts as the simple database of the project.

---

## 4. Screens in the Project

### `WelcomeForm`

Files:

- `Forms/WelcomeForm.cs`
- `Forms/WelcomeForm.Designer.cs`

Purpose:

- First screen of the app
- Contains `Login` and `Register`

### `RegistrationChoiceForm`

Files:

- `Forms/RegistrationChoiceForm.cs`
- `Forms/RegistrationChoiceForm.Designer.cs`

Purpose:

- Lets the user choose:
  - register as disability user
  - register as place owner

### `UserRegistrationForm`

Files:

- `Forms/UserRegistrationForm.cs`
- `Forms/UserRegistrationForm.Designer.cs`

Purpose:

- Registers a disability user
- Takes:
  - full name
  - age
  - address
  - disability type
  - gender
  - username
  - password

### `PlaceRegistrationForm`

Files:

- `Forms/PlaceRegistrationForm.cs`
- `Forms/PlaceRegistrationForm.Designer.cs`

Purpose:

- Registers a place owner
- Takes:
  - owner name
  - place name
  - address
  - category
  - description
  - accessibility features
  - username
  - password

### `LoginForm`

Files:

- `Forms/LoginForm.cs`
- `Forms/LoginForm.Designer.cs`

Purpose:

- Logs in either a disability user or a place owner

### `UserDashboardForm`

Files:

- `Forms/UserDashboardForm.cs`
- `Forms/UserDashboardForm.Designer.cs`

Purpose:

- Edit user profile
- Search for places
- Filter by:
  - place name
  - address
  - category
  - feature
- Match results to the user's disability
- Logout

### `OwnerDashboardForm`

Files:

- `Forms/OwnerDashboardForm.cs`
- `Forms/OwnerDashboardForm.Designer.cs`

Purpose:

- Edit place owner data
- Edit place details
- Add or remove accessibility features
- Logout

---

## 5. Data Storage

### JSON file used as database

File:

- `Data/app-data.json`

The project uses a simple JSON file instead of SQL Server or SQLite.

Why:

- easy for learning
- easy to inspect
- good for prototype/demo project

### Responsible file

- `Services/JsonDataService.cs`

This file is responsible for:

- creating the `Data` folder
- creating the JSON file if it does not exist
- loading data
- saving data
- generating seed/sample data

---

## 6. OOP Concepts Used

The project applies several OOP concepts.

### A. Encapsulation

Encapsulation means grouping data and behavior in classes.

Applied in:

- `Models/UserAccount.cs`
- `Models/DisabilityUser.cs`
- `Models/PlaceOwner.cs`
- `Models/PlaceProfile.cs`
- `Services/AppService.cs`
- `Services/JsonDataService.cs`

Examples:

- `DisabilityUser` contains user data in one class
- `PlaceOwner` contains place owner data and a `PlaceProfile`
- `AppService` contains registration, login, update, and search logic
- `JsonDataService` hides JSON read/write details from the forms

### B. Inheritance

Inheritance is used when one class derives from another.

Applied in:

- `Models/UserAccount.cs`
- `Models/DisabilityUser.cs`
- `Models/PlaceOwner.cs`

Example:

- `UserAccount` is the base class
- `DisabilityUser : UserAccount`
- `PlaceOwner : UserAccount`

Why this is useful:

- both account types share common properties:
  - `Id`
  - `Username`
  - `Password`
  - `AccountType`

### C. Abstraction

Abstraction means hiding internal details and exposing only what is needed.

Applied in:

- `Services/AppService.cs`
- `Services/JsonDataService.cs`
- `Services/AccessibilityRules.cs`

Examples:

- forms do not directly work with JSON details
- forms call `AppService` methods like:
  - `RegisterUser`
  - `RegisterPlaceOwner`
  - `Login`
  - `UpdateUser`
  - `UpdatePlaceOwner`
  - `SearchPlaces`

This makes the UI cleaner and more maintainable.

### D. Polymorphism

Polymorphism appears through the shared base type `UserAccount`.

Applied in:

- `Models/UserAccount.cs`
- `Forms/LoginForm.cs`
- `Forms/WelcomeForm.cs`

Example:

- `Login` returns `UserAccount?`
- after login, the program decides whether the account is:
  - `DisabilityUser`
  - `PlaceOwner`

In `WelcomeForm.cs`, the app opens a different dashboard depending on the real object type.

### E. Composition

Composition is also used.

Applied in:

- `Models/PlaceOwner.cs`

Example:

- `PlaceOwner` has a `PlaceProfile`

This means the owner object is composed of another object that describes the place itself.

---

## 7. Main Models

### `UserAccount`

File:

- `Models/UserAccount.cs`

Base abstract class for all account types.

Properties:

- `Id`
- `Username`
- `Password`
- `AccountType`

### `DisabilityUser`

File:

- `Models/DisabilityUser.cs`

Represents the disability user.

Extra properties:

- `FullName`
- `Age`
- `Address`
- `DisabilityType`
- `Gender`

### `PlaceOwner`

File:

- `Models/PlaceOwner.cs`

Represents the place owner account.

Extra properties:

- `OwnerName`
- `Place`

### `PlaceProfile`

File:

- `Models/PlaceProfile.cs`

Represents the registered place.

Properties:

- `PlaceName`
- `Address`
- `Category`
- `Description`
- `Features`

### `AppData`

File:

- `Models/AppData.cs`

Acts as the root object for the JSON file.

Contains:

- `List<DisabilityUser>`
- `List<PlaceOwner>`

---

## 8. Enums Used

File:

- `Models/Enums.cs`

Enums used:

- `AccountType`
- `GenderType`
- `DisabilityType`
- `PlaceCategory`
- `AccessibilityFeature`

Why enums are useful:

- safer than plain strings
- reduce typing mistakes
- easier filtering and dropdown binding

---

## 9. Services Explained

### `CatalogService`

File:

- `Services/CatalogService.cs`

Purpose:

- provides lists for dropdowns and checkboxes
- converts enum values to user-friendly display text

Examples:

- disability type display names
- category display names
- accessibility feature display names

### `AccessibilityRules`

File:

- `Services/AccessibilityRules.cs`

Purpose:

- defines which place features are recommended for each disability type

Example:

- mobility impairment matches features like:
  - wheelchair ramp
  - elevator
  - accessible restroom
  - wheelchair available

This is used in the user search screen.

### `JsonDataService`

File:

- `Services/JsonDataService.cs`

Purpose:

- file-based data storage layer

Methods:

- `Load()`
- `Save(AppData data)`

Also creates seed data the first time the application runs.

### `AppService`

File:

- `Services/AppService.cs`

Purpose:

- central business logic layer

Main responsibilities:

- register disability users
- register place owners
- validate unique usernames
- login
- update user profile
- update place owner profile
- search and filter places

This file is one of the most important files in the project.

---

## 10. UI and Design

### Theme and styling

File:

- `Styling/Theme.cs`

Purpose:

- centralizes design settings
- avoids repeating style code in every form

Contains:

- colors
- fonts
- primary button style
- secondary button style
- card creation helper
- rounded region helper

This helped create a cleaner modern UI style.

---

## 11. Program Flow

Main entry file:

- `Program.cs`

Flow:

1. The app starts
2. `AppService` is created
3. `WelcomeForm` opens
4. User chooses register or login
5. On login:
   - if disability user -> open `UserDashboardForm`
   - if place owner -> open `OwnerDashboardForm`

---

## 12. Seed Data

The project contains default sample data.

Defined in:

- `Services/JsonDataService.cs`

Sample accounts:

- disability user
- restaurant owner
- cafe owner

This helps test the project quickly after first run.

---

## 13. Validation Used

Basic validation exists in registration and edit flows.

Examples:

- checking empty required fields
- checking valid age
- checking duplicate usernames
- checking login credentials

Files involved:

- `Forms/UserRegistrationForm.cs`
- `Forms/PlaceRegistrationForm.cs`
- `Forms/UserDashboardForm.cs`
- `Services/AppService.cs`

---

## 14. External Libraries

External packages used:

- None

NuGet packages installed manually:

- None

Third-party UI libraries:

- None

Database packages:

- None

We used only:

- built-in WinForms controls
- built-in .NET JSON serialization

---

## 15. Why This Design Is Good for a Student Project

This structure is useful because it is:

- easy to understand
- easy to present
- easy to extend later
- cleanly separated
- based on OOP
- close to real application architecture

You can later improve it by adding:

- delete account/place
- image upload
- place details screen
- favorites
- admin panel
- real database like SQL Server
- stronger validation and security

---

## 16. Summary

This project uses:

- WinForms for UI
- JSON for data storage
- OOP with inheritance, encapsulation, abstraction, polymorphism, and composition
- service layer for business logic
- designer files for UI layout
- modern themed UI helper

The most important OOP files are:

- `Models/UserAccount.cs`
- `Models/DisabilityUser.cs`
- `Models/PlaceOwner.cs`
- `Models/PlaceProfile.cs`
- `Services/AppService.cs`
- `Services/JsonDataService.cs`

The most important UI files are:

- `Forms/WelcomeForm.cs`
- `Forms/LoginForm.cs`
- `Forms/UserRegistrationForm.cs`
- `Forms/PlaceRegistrationForm.cs`
- `Forms/UserDashboardForm.cs`
- `Forms/OwnerDashboardForm.cs`

