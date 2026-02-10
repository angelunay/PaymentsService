# Payments API

## Table of Contents
- [Project Overview](#project-overview)  
- [Assumptions](#assumptions)  
- [Architecture Decisions](#architecture-decisions)  
- [Trade-offs](#trade-offs)  
- [Getting Started](#getting-started)  
- [How It Works](#how-it-works)  
- [Database Design](#database-design)  
- [Idempotency](#idempotency)  
- [Endpoints](#endpoints)  
- [Optional Tests](#optional-tests)

---

## Project Overview
This is a **.NET 8 / ASP.NET Core Web API** for processing payments.  
The service handles payment creation, status management, and ensures **idempotency** using a unique `ReferenceId`.  

---

## Assumptions
- Payments are processed in a **single-currency context** per request.  
- Maximum allowed payment amount is **10,000 units**; amounts above this are rejected.  
- Payments between 5,001–10,000 units are marked as **Pending**.  
- Payments ≤5,000 units are **processed immediately** as `Success`.  
- Windows Authentication is used for SQL Server access in local development.  
- API consumers generate and provide **unique `ReferenceId`** for idempotency.  

---

## Architecture Decisions
- **Service-Oriented Architecture (SOA)**: Business logic is separated in `PaymentService`.  
- **Repository Pattern**: All DB operations are encapsulated in `PaymentRepository`.  
- **EF Core**: ORM for database persistence, ensuring easy transaction handling.  
- **Database Design**:
  - Table `Payments` stores all payment records.
  - `PaymentId` as PK (`UNIQUEIDENTIFIER`), `ReferenceId` as unique key.
  - `Status` is constrained to `(Success=0, InProgress=1, Rejected=2)`.
- **Idempotency Enforcement**: Duplicate requests (same `ReferenceId`) are ignored at service level.
- **Transaction Safety**: Future extensions (e.g., updating account balance) can be handled within EF Core transactions.

---

## Trade-offs
- Using **UNIQUEIDENTIFIER** for `PaymentId` ensures global uniqueness but may slightly affect index performance compared to `INT IDENTITY`.  
- Idempotency check is currently **application-level**; not database-level. High-concurrency scenarios could benefit from DB-level enforcement.  
- Payment processing rules (amount thresholds) are **hardcoded** in service logic for simplicity; could be externalized to config for flexibility.  

---

## Getting Started

### Prerequisites
- .NET 8 SDK  
- SQL Server (local or network-accessible)  
- Visual Studio 2022 / VS Code  
- Optional: Postman / Swagger for testing API endpoints  

### Step 1: Clone the Project
```bash
git clone <your-repository-url>
cd Payments.Api
```

### Step 2: Configure Database
1. Open `appsettings.json`.
2. Update the connection string for your SQL Server:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=Payments;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;"
}
```
> Replace `YOUR_SERVER_NAME` with your server name. If using Windows Authentication, `Integrated Security=True` is fine.

### Step 3: Create Database / Table
- If using EF Core migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```
- Or manually execute the SQL to create the `Payments` table:
```sql
CREATE TABLE Payments
(
    PaymentId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    ReferenceId NVARCHAR(100) NOT NULL UNIQUE,
    DateCreated DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Amount DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL,
    Status INT NOT NULL,
    RejectionReason NVARCHAR(250) NULL
);

ALTER TABLE Payments
ADD CONSTRAINT CK_Payments_Status CHECK (Status IN (0,1,2));
```

### Step 4: Run the API
```bash
dotnet run
```
- By default, it will run on `https://localhost:7237` (check console output).  
- Swagger UI is available at `https://localhost:7237/swagger/index.html`.

---

## How It Works

1. **Client sends a payment request**:
```json
{
  "ReferenceId": "INV-20260210-001",
  "Amount": 4500,
  "Currency": "PHP"
}
```

2. **Controller receives the request** (`PaymentsController`):
   - Validates the request via `PaymentRequestValidator`.
   - Calls `PaymentService.ProcessPayment()`.

3. **Service logic (`PaymentService`)**:
   - Checks for **duplicate `ReferenceId`** (idempotency).
   - Determines payment **status** based on `Amount`:
     - ≤ 5,000 → Success
     - 5,001–10,000 → Pending
     - >10,000 → Rejected (with reason)
   - Creates a `Payment` object.
   - Saves it to the database via `PaymentRepository`.

4. **Response is mapped** (`PaymentResponseMapper`):
   - Returns `ReferenceId`, `Status`, and message (or rejection reason).

5. **Database stores the payment**:
   - `Payments` table keeps the record.
   - `ReferenceId` ensures **idempotency**.
   - `Status` is enforced via `CHECK` constraint.

**Example API Call (cURL)**:
```bash
curl -X POST https://localhost:7237/api/payments \
-H "Content-Type: application/json" \
-H "Authorization: Bearer <your-jwt-token>" \
-d '{
  "ReferenceId": "INV-20260210-001",
  "Amount": 4500,
  "Currency": "PHP"
}'
```
**Response:**
```json
{
  "PaymentId": "INV-20260210-001",
  "Status": 1,
  "Message": "Payment processed"
}
```

---

## Database Design

```sql
CREATE TABLE Payments
(
    PaymentId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    ReferenceId NVARCHAR(100) NOT NULL UNIQUE,
    DateCreated DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Amount DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL,
    Status INT NOT NULL,
    RejectionReason NVARCHAR(250) NULL
);

ALTER TABLE Payments
ADD CONSTRAINT CK_Payments_Status CHECK (Status IN (0,1,2));
```

**Indexes**:  
- PK clustered index on `PaymentId`  
- Unique index on `ReferenceId`  
- Non-clustered indexes on `Status` and `DateCreated` for query performance  

---

## Idempotency
- Duplicate payments with the same `ReferenceId` are **not processed**.  
- The API returns a message `"Duplicate request detected"` when an existing record is found.  
- This ensures **safe retry behavior** for clients without risk of double processing.  

---

## Endpoints

| Method | Endpoint                  | Description                        |
|--------|---------------------------|------------------------------------|
| POST   | `/api/payments/process    | Process a payment request          |

---

## Optional Tests
- Automated tests can be run using `dotnet test`.  
- Example tests:
  - Payment thresholds (Success / InProgress / Rejected)  
  - Duplicate request prevention (idempotency)  
  - Correct database persistence  
- Unit tests verify **business logic**, integration tests verify **DB interaction** and **idempotency**.

