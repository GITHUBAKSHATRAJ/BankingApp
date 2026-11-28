# BankingApp

A clean, modern .NET 10 Windows Forms banking application with user authentication, deposit/withdrawal transaction management, and balance tracking.

---

## 🚀 Features

- **Authentication:** Login with username & PIN, plus registration for new accounts.
- **Preloaded Demo Account:**
  - **Username:** `user`
  - **PIN:** `1234`
  - **Opening Balance:** `$1,000.00`
- **Dashboard:**
  - Real-time balance updates.
  - Symmetrical, unified UI layout.
  - Full transaction ledger showing timestamp, transaction type, amount, and resulting balance.
  - Safe deposit and withdrawal validations (handles invalid inputs, zero/negative amounts, and insufficient funds).
- **Clean Architecture & Encapsulation:**
  - Strongly-typed `Transaction` record models.
  - Read-only exposed transaction collections (`IReadOnlyList<Transaction>`).
  - Encapsulated PIN verification logic.

---

## 🛠️ Tech Stack & Requirements

- **Runtime:** .NET 10.0 (Windows)
- **Framework:** Windows Forms (`net10.0-windows`)
- **Language:** C# 13

---

## 💻 How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/GITHUBAKSHATRAJ/BankingApp.git
   cd BankingApp/BankingApp
   ```

2. Run the application:
   ```bash
   dotnet run
   ```
