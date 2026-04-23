# StarBuko POS System

A professional Point of Sale (POS) system built with **.NET 8** and **Windows Forms**, featuring transaction management, receipt generation, and comprehensive reporting.

## Features

✅ **Transaction Management**
- Create and manage sales transactions
- Real-time cart calculations
- Multiple product sizes and quantities
- Transaction history tracking

✅ **Receipt Generation**
- Professional formatted receipts (40-character width)
- Print functionality
- Clear itemization with totals
- Fixed-width monospace formatting

✅ **Advanced Reporting**
- Generate all orders report with grand total
- Sort transactions by ID (ascending)
- Transaction summary with item counts
- Amount tendered and change calculations

✅ **User Management**
- Role-based access (Admin/Cashier)
- User authentication
- Admin-only features

✅ **Professional UI**
- Dark teal theme (RGB 3, 53, 44)
- Color-coded buttons for different actions
- Intuitive product grid layout
- Real-time totals and calculations

## Technology Stack

- **Framework**: .NET 8
- **UI**: Windows Forms (WinForms)
- **Database**: MySQL 8.0
- **Architecture**: 3-Layer Architecture (Presentation → Business Logic → Data Access)
- **Patterns**: Repository Pattern, Service Layer Pattern, Dependency Injection

## Project Structure

```
StarBuko/
├── StarBuko/                          # Main application
│   ├── Form1.cs                       # Main POS interface
│   ├── TransactionReceiptForm.cs      # Receipt display form
│   ├── AllOrdersReportForm.cs         # Reports form
│   ├── Models/
│   │   ├── Domain/                    # Business models (Transaction, TransactionItem, User, Product)
│   │   └── Reports/                   # DTO models (ReceiptItem, AllOrderItem)
│   ├── Services/
│   │   ├── ReportService.cs           # Report generation logic
│   │   └── AuthenticationService.cs   # User authentication
│   ├── Data/
│   │   └── Repositories/              # Data access layer
│   │       ├── ITransactionRepository.cs
│   │       ├── IUserRepository.cs
│   │       └── IProductRepository.cs
│   └── appsettings.json               # Database configuration
└── StarBuko.Tests/                    # Unit tests (optional)
```

## Database Setup

### MySQL Configuration

**Connection String** (in `appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StarBuko;User=root;Password=root;Port=3306;"
  }
}
```

### Tables

**Transactions**
- `TransactionId` (PK, Auto-increment)
- `UserId` (FK)
- `TransactionDate`
- `TotalAmount`
- `AmountTendered`
- `ChangeAmount`

**TransactionItems**
- `TransactionItemId` (PK, Auto-increment)
- `TransactionId` (FK)
- `ProductId` (FK)
- `Quantity`
- `Size`
- `UnitPrice`
- `TotalPrice`

**Users**
- `UserId` (PK)
- `Username`
- `Password`
- `FullName`
- `Role` (Admin/Cashier)

**Products**
- `ProductId` (PK)
- `ProductName`
- `Price`

## Getting Started

### Prerequisites
- .NET 8 SDK
- MySQL 8.0 or higher
- Visual Studio 2022+ or Visual Studio Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR-USERNAME/StarBuko.git
   cd StarBuko
   ```

2. **Configure database**
   - Update `appsettings.json` with your MySQL credentials
   - Create database and run migration scripts

3. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

4. **Build the solution**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

## Usage

### Main Features

**1. Create Transaction**
- Click **"Save Transaction"** to process a sale
- Receipt displays immediately after saving
- Transaction stored in database

**2. Generate Report**
- Click **"Generate Report"** (admin-only)
- View all transactions in ascending order
- See grand total (tally) at bottom

**3. Manage Users** (Admin)
- Click **"Manage Users"** to add/edit users
- Set user roles (Admin/Cashier)

**4. Start New Transaction**
- Click **"Add New Transaction"** to clear cart
- Begin fresh transaction

**5. Print**
- Click **Print** on Receipt or Report
- Professional formatted output

## Key Features Explained

### Receipt Format
- 40-character fixed-width display
- Monospace font (Courier New) for alignment
- Clear itemization with:
  - Product name, size, quantity
  - Unit price and total price
  - Grand total, amount tendered, change

### Report Format
- 55-character fixed-width display
- All transactions in chronological order
- Summary section with grand total (TALLY)
- Transaction count

### Professional Styling
- **Dark Teal Theme**: RGB(3, 53, 44)
- **Color-Coded Buttons**:
  - 🟢 Green: Action/Save (RGB 40, 167, 69)
  - 🔴 Red: Close/Logout (RGB 220, 53, 69)
  - 🟡 Yellow: Admin Actions (RGB 255, 193, 7)
  - 🔵 Blue: Generate Report (RGB 0, 123, 255)
  - ⚪ Gray: Add New Transaction (RGB 108, 117, 125)

## Architecture

### 3-Layer Architecture

```
┌─────────────────────────────────────┐
│   Presentation Layer (WinForms)     │
│  - Form1.cs (Main Interface)        │
│  - TransactionReceiptForm.cs        │
│  - AllOrdersReportForm.cs           │
└────────────────┬────────────────────┘
                 │
┌────────────────▼────────────────────┐
│   Business Logic Layer (Services)   │
│  - ReportService                    │
│  - AuthenticationService            │
│  - Data Transformation (DTOs)       │
└────────────────┬────────────────────┘
                 │
┌────────────────▼────────────────────┐
│   Data Access Layer (Repositories)  │
│  - TransactionRepository            │
│  - UserRepository                   │
│  - ProductRepository                │
└────────────────┬────────────────────┘
                 │
┌────────────────▼────────────────────┐
│   Data Storage (MySQL Database)     │
└─────────────────────────────────────┘
```

### Design Patterns Used

1. **Repository Pattern**: Abstraction for data access
2. **Service Layer Pattern**: Business logic separation
3. **DTO Pattern**: Data transfer between layers
4. **Dependency Injection**: Constructor-based DI
5. **Async/Await**: Non-blocking database operations

## Development Guidelines

### Code Style
- Follow C# naming conventions (PascalCase for classes, camelCase for variables)
- Use async/await for all database operations
- Include try-catch blocks for error handling
- Pre-format data in Service layer, not UI layer

### Best Practices
- Keep repository methods focused on data access
- Use DTOs for cross-layer communication
- Validate input before database operations
- Use StringBuilder for string concatenation
- Maintain fixed-width formatting for reports (40 chars for receipt, 55 for report)

## Testing

Run tests with:
```bash
dotnet test
```

## Troubleshooting

### Build Lock Errors
If you get "executable is in use" errors:
```powershell
# Kill running StarBuko processes
Get-Process StarBuko -ErrorAction SilentlyContinue | Stop-Process -Force
```

### Database Connection Issues
- Verify MySQL is running: `mysql --version`
- Check credentials in `appsettings.json`
- Ensure database `StarBuko` exists
- Verify user has proper permissions

### Missing Columns in Reports
- Check that ReportService fetches all required fields
- Verify DTO models have matching properties
- Ensure database table columns exist

## Performance Optimizations

- Async operations prevent UI freezing
- Pre-formatted data in service layer reduces UI processing
- Fixed-width formatting calculated once, not per-row
- Efficient DataSet usage for reporting

## Future Enhancements

- [ ] Export reports to PDF/Excel
- [ ] Advanced filtering and date range reports
- [ ] Inventory management
- [ ] Dashboard with sales analytics
- [ ] Multi-user concurrent transactions
- [ ] Backup/restore functionality
- [ ] Barcode scanning support

## License

This project is open source. Feel free to use and modify for your needs.

## Author

Created with ❤️ for efficient Point of Sale operations.

---

## Documentation

For detailed implementation guides and SDLC explanation, see:
- `SDLC_IMPLEMENTATION_GUIDE.md` - Complete SDLC theory
- `QUICK_REPLICATION_GUIDE.md` - Step-by-step pattern replication
- `ARCHITECTURE_DIAGRAMS.md` - Visual architecture diagrams

## Support

For issues, questions, or suggestions, please open an issue on GitHub.

---

**Status**: ✅ Production Ready | **Version**: 1.0.0 | **Last Updated**: 2024
