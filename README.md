# Voice-Activated ERP & Accounting System (Showcase Version)

A commercial desktop **ERP & Accounting System** built with **C# (.NET 8)**, **Windows Forms (MaterialSkin)**, and **Microsoft SQL Server**. This system is built for real business use and has already been sold to **3 local clients**.

> **Note:** This GitHub repository is a **showcase version** to display the project architecture and code quality. The full commercial accounting modules are kept private, but you can see screenshots of all screens (including the hidden ones) inside the **[`docs/`](./docs)** folder.

---

## ERP Integration & Accounting Features

The full system works as a **connected ERP system**, where all daily operations update the accounting records automatically:

* **Purchases & Suppliers:** Connects Purchase Requests, Purchase Invoices, Returns, and Supplier balances, updating stock quantities and accounts automatically.
* **Warehouses & Inventory:** Manages multiple warehouses, item units, stock issue/supply orders, and live stock tracking linked directly to sales and purchases.
* **Sales & POS:** Fast Point of Sale (POS) and Sales Invoices with multi-currency support, customer balances, and automatic stock updates.
* **Automated Journal Entries:** Daily operations in Sales, Purchases, and Inventory create balanced **Journal Entries** automatically, feeding into the Chart of Accounts, Trial Balance, Income Statement, and Balance Sheet.
* **Modular Reporting System:** Includes a clean reporting structure (`ReportManager`, `Engine`, `Models`, and `Templates`) to organize, generate, and print financial reports, invoices, and inventory summaries easily.

---

## Voice-Activated Data Entry

To make data entry faster in repetitive forms, the system includes a **Voice-to-Text feature** built for accounting fields.

### Main Benefits
* **Clean Accounting Text:** The voice engine uses filtering rules to clean the spoken text and remove extra symbols or marks that accounting systems do not accept.
* **Smooth Field Navigation:** You can move between different input fields and keep recording without stopping.

### How to Use It
1. **Check Permissions:** Make sure Windows allows desktop apps to use your microphone.
2. **Start (`F4`):** Click on any input field and press **`F4`** to turn on the microphone.
   * *Tip:* When it starts, you will see the **microphone icon** at the bottom of the Windows taskbar. If it does not appear, please check your Windows microphone permissions (this is a Windows setting issue, not a bug in the system).
3. **Speak & Move:** Speak clearly to fill the field, then move to the next field as needed.
4. **Stop (`ESC`):** When you finish filling the data, press **`ESC`** to exit voice-to-text mode.

---

## Project Screenshots (`docs/`)

Check the **[`docs/`](./docs)** folder in the root directory to view screenshots of the included screens as well as the full commercial interfaces (POS, Invoices, Journal Entries, and Financial Reports).

---

## Architecture & Security

The project is built using a **3-Tier Architecture** to keep the code organized and easy to maintain:
* **PL (Presentation Layer):** All Windows Forms screens and UI design.
* **BL (Business Logic Layer):** All system rules, classes, and validations.
* **DAL (Data Access Layer):** Handles all SQL Server connections using `async/await`, Stored Procedures, and Table-Valued Parameters (TVPs).

**Security Features:**
* **Audit Log:** Tracks user actions across screens and modules (`FRM_AUDIT_LOG` and `FRM_AUDIT_LOG_Settings`).
* **Encrypted Settings:** Saves database connection details safely using `SecureStorage.cs`.
* **User Permissions:** Supports user login, roles, and active session management.

---

## Tech Stack

| Part | Tools Used |
| :--- | :--- |
| **Language & Framework** | C#, .NET 8, Windows Forms |
| **UI Design** | MaterialSkin |
| **Database** | Microsoft SQL Server (Stored Procedures & Table Types) |
| | **Reports** | Custom Modular Reporting Engine (`ReportManager.cs`, Templates & Models) |

---

## Included Modules in This Version

In this GitHub version, you can test and review the following working screens:
* **Login & Main Screen:** `FRM_LOGIN`, `FRM_MAIN` (commercial buttons are disabled).
* **Accounting & Setup:** Chart of Accounts (`FRM_ACCOUNT_TREE`), Currencies (`FRM_CURRENCIES`), Country System Setup (`SP_INITIALIZE_COUNTRY_SYSTEM`), and System Settings.
* **Purchases & Stock:** Suppliers (`FRM_SUPPLIERS`), Categories (`FRM_CATAGORIES_MANAGE`), Purchase Requests (`FRM_PURCHASE_REQUEST`), and Stock Issue (`FRM_ISSUE_MAIN`, `FRM_ISSUE_REQUEST`).
* **System Tools:** Database Connection (`FRM_CONFIG`) and Audit Log (`FRM_AUDIT_LOG`).

---

## Project Structure

```text
├── Database/
│   └── demo_schema.sql          # Database structure + demo admin user
├── docs/                        # Screenshots of the full system and UI
├── project_management_sales_sys/
│   ├── PL/                      # Forms and UI
│   │   └── Reports/             # Modular Reporting System
│   │   |   ├── Engine/          # Report generation engine
│   │   |   ├── forms/           # Report viewer forms
│   │   |   ├── Helpers/         # Reporting helper utilities
│   │   |   ├── Models/          # Report data models
│   │   |   ├── Templates/       # Report layout templates
│   │   |   └── ReportManager.cs # Central report controller
│   │   ├── Speech/              # Voice Input Module (WebView2 + Speech API)
│   │   │   ├── speech.html      # Speech recognition interface
│   │   │   ├── SpeechController.cs
│   │   │   └── SpeechForm.cs
│   │   └── Forms...             # Core ERP screens.
│   ├── BL/                      # Business logic classes
│   ├── DAL/                     # Database connection layer
│   └── Properties/              # App settings
├── .gitignore
└── README.md

```

## How to Run the Project

### What You Need
* **Visual Studio 2022** (with `.NET desktop development` installed)
* **.NET 8 SDK**
* **Microsoft SQL Server** & **SSMS**

### Step 1: Set Up the Database
1. Open **SQL Server Management Studio (SSMS)** and create a new empty database named `SALES_DB`.
2. Open the file `Database/demo_schema.sql` inside SSMS.
3. Click **Execute (`F5`)** on `SALES_DB`. This will create all required tables, stored procedures, table types, and the default demo user.

### Step 2: Run the Application
1. Clone this repository and open `project_management_sales_sys.sln` in Visual Studio.
2. Build the solution (`Ctrl + Shift + B`) to restore NuGet packages.
3. Press **`F5`** to run the project.
4. On the first run, enter your local SQL Server details in the connection screen (`FRM_CONFIG`).

### Step 3: Demo Login
You can log in right away using the default demo account:
* **Username:** `admin`
* **Password:** `123`

> **Note:** This database script was exported from **SQL Server 2017**. If you are using a newer version of SQL Server, some syntax lines might need small adjustments. If you face any error while running the script, you can easily use **Gemini** to help fix the syntax for your version.
---

## Full Commercial Version & Contact

The full commercial version includes POS, Sales & Purchase Invoices, Returns, Journal Entries, Trial Balance, Income Statement, Balance Sheet, Fixed Assets, and Cost Centers.

If you are interested in a live demo, purchasing the full system, or software engineering opportunities, feel free to reach out:
* **GitHub:** [github.com/magd-basim](https://github.com/magd-basim)
* **LinkedIn:** [linkedin.com/in/myPROFILE](www.linkedin.com/in/magd-basim)
* **Email:** magdb7@gmail.com
