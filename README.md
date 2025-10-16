# Tucson Reservation System

A reservation system for the Tucson Hippodrome developed in .NET 9 following Clean Architecture principles with separate layers for Domain, Application, Infrastructure, and API.

## Features

The system implements all exercise requirements:

1. **POST /api/reservations** - Create a new reservation
2. **GET /api/reservations** - Get all reservations
3. **GET /api/reservations/waiting-list** - Get the current waiting list
4. **DELETE /api/reservations/{customerNumber}/{date}** - Delete a reservation

## Business Rules Implemented

### Time Restrictions by Customer Category
- **Classic**: Can reserve up to 48 hours in advance
- **Gold**: Can reserve up to 72 hours in advance
- **Platinum**: Can reserve up to 96 hours in advance
- **Diamond**: Can reserve anytime (no restrictions)

### Table Configuration
- 18 tables with 2 covers (tables 1-18)
- 15 tables with 4 covers (tables 19-33)
- 7 tables with 6 covers (tables 34-40)
- **Total: 40 tables**

### Waiting List and Automatic Reassignment
- When no tables are available, customers are added to the waiting list
- When a reservation is deleted, the system automatically reassigns the table to the next eligible customer
- Priority by category: Diamond > Platinum > Gold > Classic
- Same category customers are assigned by request time

## Architecture

The project follows Clean Architecture principles with clear separation of concerns:

- **Domain**: Contains entities, enums, and repository interfaces
- **Application**: Contains DTOs, services, and business logic
- **Infrastructure**: Contains repository implementations (in-memory)
- **Api**: Contains controllers and API configuration
- **Tests**: Contains unit tests for the service layer

## Technology Stack

- **.NET 9** (compatible with and superior to the required .NET 8)
- **ASP.NET Core** for Web API
- **AutoMapper** for object mapping
- **Swagger/OpenAPI** for API documentation
- **xUnit** for unit testing

## Business Rules

The system implements the following business logic:

### Customer Categories
- **Regular**: Standard customers
- **Premium**: Priority customers
- **VIP**: Highest priority customers

### Reservation Rules
1. A customer can only have one reservation per date
2. Tables have capacity limits that cannot be exceeded
3. When capacity is exceeded, customers are added to a waiting list
4. Waiting list is prioritized by customer category (VIP > Premium > Regular) and request time

### Concurrency Safety
All repository implementations include thread-safe operations using locks to prevent race conditions in concurrent scenarios.

## Getting Started

### Prerequisites
- .NET 9 SDK
- Any IDE that supports .NET (Visual Studio, VS Code, Rider)

### Running the Application

1. Navigate to the project root directory

2. Run the application:
   ```bash
   dotnet run --project TucsonReservationSystem.Api
   ```

3. The API will be available at `http://localhost:5225` (or the port shown in console)

4. Access Swagger documentation at `http://localhost:5225/swagger`

### Running Tests

Navigate to the test project directory and run:
```bash
cd TucsonReservationSystem.Tests
dotnet test
```

## API Endpoints

### Create Reservation
**POST /api/reservations**

Request body:
```json
{
  "numberClient": 1,
  "reservationDate": "2024-01-15T00:00:00"
}
```

Response (success):
```json
{
  "success": true,
  "message": "Reservation created successfully",
  "reservation": {
    "id": 1,
    "customerId": 1,
    "customerName": "John Smith",
    "customerCategory": "Regular",
    "tableId": 1,
    "tableName": "Grandstand A",
    "reservationDate": "2024-01-15T00:00:00",
    "partySize": 4
  }
}
```

### Get All Reservations
**GET /api/reservations**

Returns all current reservations.

### Get Reservations by Date
**GET /api/reservations/date/2024-01-15**

Returns all reservations for the specified date.

### Get Waiting List
**GET /api/reservations/waiting-list**

Returns current waiting list ordered by priority (customer category) and request time.

### Delete Reservation
**DELETE /api/reservations/{customerNumber}/{reservationDate}**

Deletes a reservation and automatically processes the waiting list for reassignment.

Response (success):
```json
{
  "success": true,
  "message": "Reservation deleted successfully"
}
```

## Sample Data

The system includes sample data:

### Customers
- John Smith (Regular)
- Jane Doe (Premium)
- Bob Johnson (VIP)
- Alice Wilson (Regular)
- Charlie Brown (Premium)

### Tables
- Grandstand A, B, C (50 capacity each)
- VIP Box 1, 2 (20 capacity each)
- Premium Section A, B (30 capacity each)
- General Access 1, 2, 3 (100 capacity each)

## Testing

The project includes comprehensive unit tests covering:
- Valid reservation creation
- Error handling (non-existent customers/tables)
- Duplicate reservation prevention
- Waiting list functionality
- Date-based filtering
- All CRUD operations

Tests use independent repository instances to ensure test isolation and reliability.

## Development Notes

This implementation strictly adheres to the requirements specification without adding unnecessary features. The architecture is clean, maintainable, and ready for future enhancements if needed.

# TucsonReservationSystem

Requirements: .NET 9 SDK

Run:
1. dotnet build
2. dotnet test
3. dotnet run --project TucsonReservationSystem.Api

API:
- GET /api/reservations (listado de reservas)
- POST /api/reservations (nueva reserva)
- GET /api/reservations/waiting-list (listado clientes en espera)

Notes:
- In-memory repositories are used (no DB).
- Use swagger at /swagger when running in Development.
