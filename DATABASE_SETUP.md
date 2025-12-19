# Banking & Wallet API - PostgreSQL Setup

## 🗄️ Database Configuration

This API now uses **PostgreSQL** for durable, production-ready data storage.

### Local Development Options:

#### Option 1: Use Docker (Easiest)

```bash
# Run PostgreSQL in Docker
docker run --name postgres-banking \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=banking_wallet_db \
  -p 5433:5432 \
  -d postgres:16

# Update appsettings.json connection string to:
"DefaultConnection": "Host=localhost;Database=banking_wallet_db;Username=postgres;Password=postgres"
```

#### Option 2: Use Local PostgreSQL

If you have PostgreSQL installed locally:

1. Create database:

```bash
createdb banking_wallet_db
```

2. Update `appsettings.json` with your credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=banking_wallet_db;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
  }
}
```

3. Run migrations:

```bash
dotnet ef database update
```

### Cloud Deployment (Render/Railway):

The app automatically detects the `DATABASE_URL` environment variable provided by cloud platforms.

#### Render Setup:

1. Create a new PostgreSQL database on Render
2. Copy the **Internal Database URL**
3. Add as environment variable: `DATABASE_URL`
4. Deploy - migrations run automatically! ✅

#### Railway Setup:

1. Add PostgreSQL plugin to your project
2. Railway automatically sets `DATABASE_URL`
3. Deploy - migrations run automatically! ✅

### Features:

- ✅ **ACID Transactions** - Money transfers are atomic
- ✅ **Data Persistence** - No data loss on restart
- ✅ **Auto-Migrations** - Database schema updates automatically
- ✅ **Connection String Parsing** - Works with Render/Railway DATABASE_URL format
- ✅ **Seed Data** - Pre-populated with 2 sample accounts

### Database Schema:

**Accounts Table:**

- AccountNumber (Primary Key)
- AccountName, Email, PhoneNumber
- AccountType (Savings, Current, Wallet)
- Balance (with 2 decimal precision)
- Currency (default: NGN)
- Status, CreatedAt, UpdatedAt

**Transactions Table:**

- TransactionId (Primary Key)
- AccountNumber (Foreign Key)
- Type (Deposit, Withdrawal, Transfer)
- Amount, BalanceBefore, BalanceAfter
- RecipientAccountNumber, RecipientName
- Reference (unique), Description, Status
- CreatedAt

### Seed Data:

```
Account 1: 1234567890 - Adebayo Johnson (Savings, ₦50,000)
Account 2: 0987654321 - Chioma Okafor (Current, ₦150,000)
```
