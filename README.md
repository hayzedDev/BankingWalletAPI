# Banking & Wallet API

A comprehensive digital banking and wallet management API built with .NET 10 and PostgreSQL. Perfect for demonstrating financial systems knowledge!

## 🚀 Features

- **Account Management**: Create and manage bank accounts (Savings, Current, Wallet)
- **Balance Inquiry**: Check account balances in real-time
- **Deposit Funds**: Add money to accounts
- **Withdraw Funds**: Withdraw money with insufficient funds protection
- **Money Transfer**: Transfer funds between accounts instantly
- **Transaction History**: View detailed transaction records
- **PostgreSQL Database**: Durable, production-ready data storage
- **ACID Transactions**: Atomic money transfers with database transactions
- **Async/Await**: Modern asynchronous programming patterns
- **Nigerian Naira Support**: Default currency is NGN (perfect for Sterling Bank!)

## 📋 API Endpoints

### Accounts

- `POST /api/accounts` - Create a new account
- `GET /api/accounts` - Get all accounts
- `GET /api/accounts/{accountNumber}` - Get specific account
- `GET /api/accounts/{accountNumber}/balance` - Get account balance

### Transactions

- `POST /api/transactions/deposit` - Deposit funds
- `POST /api/transactions/withdraw` - Withdraw funds
- `POST /api/transactions/transfer` - Transfer between accounts
- `GET /api/transactions/history/{accountNumber}` - Get transaction history

## 🛠️ Technologies Used

- **.NET 10** - Latest .NET framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM for database operations
- **PostgreSQL** - Production-grade relational database
- **Npgsql** - PostgreSQL provider for EF Core
- **Swagger/OpenAPI** - Interactive API documentation

## 📦 Installation & Running

### Prerequisites

- .NET 10 SDK
- PostgreSQL 12+ (or use Docker)

### Quick Start with Docker

```bash
# Start PostgreSQL
docker run --name postgres-banking \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=banking_wallet_db \
  -p 5432:5432 \
  -d postgres:16

# Run the API
dotnet run
```

### Steps for Local PostgreSQL

1. **Navigate to project**

   ```bash
   cd BankingWalletAPI
   ```

2. **Configure database credentials**

   ```bash
   # Copy the example file
   cp appsettings.Development.json.example appsettings.Development.json
   
   # Edit with your credentials
   # Update Username and Password in appsettings.Development.json
   ```

3. **Create database**

   ```bash
   createdb -U postgres banking_wallet_db
   ```

4. **Restore dependencies**

   ```bash
   dotnet restore
   ```4. **Run database migrations** (creates database automatically)

   ```bash
   dotnet ef database update
   ```

5. **Run the application**

   ```bash
   dotnet run --urls="http://localhost:5001"
   ```

6. **Access the API**
   - Swagger UI: `http://localhost:5001`
   - API Base: `http://localhost:5001/api`

## 📝 Sample Data

The API comes with 2 pre-loaded accounts:

**Account 1:**

- Account Number: `1234567890`
- Name: John Doe
- Type: Savings
- Balance: ₦50,000.00

**Account 2:**

- Account Number: `0987654321`
- Name: Jane Smith
- Type: Current
- Balance: ₦150,000.00

## 🧪 Testing the API

### Create a New Account

```bash
curl -X POST http://localhost:5001/api/accounts \
  -H "Content-Type: application/json" \
  -d '{
    "accountName": "Test User",
    "accountType": 0,
    "email": "test@example.com",
    "phoneNumber": "+2348012345678",
    "initialDeposit": 10000
  }'
```

### Check Balance

```bash
curl http://localhost:5001/api/accounts/1234567890/balance
```

### Deposit Money

```bash
curl -X POST http://localhost:5001/api/transactions/deposit \
  -H "Content-Type: application/json" \
  -d '{
    "accountNumber": "1234567890",
    "amount": 5000,
    "description": "Salary payment"
  }'
```

### Transfer Money

```bash
curl -X POST http://localhost:5001/api/transactions/transfer \
  -H "Content-Type: application/json" \
  -d '{
    "fromAccountNumber": "1234567890",
    "toAccountNumber": "0987654321",
    "amount": 2000,
    "description": "Payment"
  }'
```

### View Transaction History

```bash
curl http://localhost:5001/api/transactions/history/1234567890?limit=10
```

## 🏗️ Project Structure

```
BankingWalletAPI/
├── Controllers/          # API endpoint handlers
│   ├── AccountsController.cs
│   └── TransactionsController.cs
├── Models/              # Data models
│   ├── Account.cs
│   └── Transaction.cs
├── DTOs/                # Data Transfer Objects
│   └── BankingDtos.cs
├── Services/            # Business logic
│   └── BankingService.cs
├── Enums/               # Enumerations
│   └── Enums.cs
└── Program.cs           # Application entry point
```

## 💡 Key Features Explained

### Thread Safety

All transactions use locking mechanisms to ensure data consistency during concurrent operations.

### Account Types

- **Savings**: Traditional savings account
- **Current**: Business/checking account
- **Wallet**: Digital wallet

### Transaction Types

- **Deposit**: Add funds to account
- **Withdrawal**: Remove funds from account
- **Transfer**: Move funds between accounts

### Reference Generation

Each transaction gets a unique reference number in the format: `TXNYYYYMMDDHHMMSSxxxx`

## 🔐 Security Considerations

- This is a demo project without authentication
- For production:
  - Add JWT authentication
  - Add PIN/password verification
  - Implement transaction limits
  - Add fraud detection
  - Use a real database
  - Add audit logging

## 🌐 Deployment

Same deployment options as E-Commerce API:

- Railway
- Azure App Service
- Render
- AWS Elastic Beanstalk

## 🎯 Perfect for Sterling Bank!

This API demonstrates:

- ✅ Understanding of banking operations
- ✅ Transaction management
- ✅ Account management
- ✅ Nigerian banking context (NGN currency)
- ✅ Thread-safe concurrent operations
- ✅ RESTful API design
- ✅ Professional code structure

## 📧 Contact

Created by **HayzedDev**

- Email: azeezade04@gmail.com

## 📄 License

MIT License - Free to use for learning and portfolio!
