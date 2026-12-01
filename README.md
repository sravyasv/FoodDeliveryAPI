
# FoodDeliveryAPI

A role-based food delivery backend built using ASP.NET Core 8, C#, Entity Framework Core and MySQL.

The application manages the complete food delivery lifecycle, including restaurant discovery, menu management, cart operations, order processing, automated delivery partner assignment, delivery confirmation and customer feedback.

## Key Features

- JWT authentication and role-based authorization
- Location-based restaurant discovery
- Restaurant and menu management
- Shopping cart and checkout management
- Coupon management and discount calculation
- Order placement, cancellation and reordering
- Automated location-based delivery partner assignment
- Delivery partner reassignment on rejection or response timeout
- Automated order cancellation on restaurant response timeout
- OTP-based delivery confirmation
- Customer feedback and menu item ratings
- SMTP-based email notifications
- Support issue management
- Administrative audit logging
- Configurable platform settings

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| ASP.NET Core 8 | REST API development |
| Entity Framework Core | Object-relational mapping |
| MySQL | Relational database |
| Pomelo | MySQL database provider |
| JWT | Authentication and authorization |
| BCrypt | Password hashing |
| Swagger / OpenAPI | API documentation and testing |
| MailKit | Email communication |
| BackgroundService | Automated background processing |
| Git and GitHub | Version control |

## User Roles and Functionalities

### Customer

- Register and authenticate
- Discover restaurants based on location
- Browse restaurant menus
- Add, update and remove cart items
- Apply coupons and complete checkout
- Place and cancel orders
- View active orders and order history
- Reorder previous orders
- Submit feedback and menu item ratings
- Report support issues

### Restaurant Owner

- Register and manage restaurants
- Manage cuisines and menu items
- Update menu item availability
- Accept or reject incoming orders
- Update order preparation status
- View order history and customer feedback
- Report order-related issues

### Delivery Partner

- Register and manage availability
- View assigned delivery requests
- Accept or reject delivery assignments
- Update pickup and delivery status
- Confirm delivery using OTP
- Report delivery-related issues

### Admin

- Manage users, restaurants and delivery partners
- Approve or reject registration requests
- Monitor orders and delivery assignments
- Manage coupons and platform settings
- Manually assign delivery partners
- Activate or suspend users
- Manage and resolve support issues
- Monitor administrative audit logs

## Automated Delivery Partner Assignment

One of the core features of this application is automated delivery partner allocation based on geographic proximity and availability.

The application uses the Haversine formula to calculate the geographic distance between restaurants and delivery partners using latitude and longitude.

### Assignment Workflow

1. Retrieve approved and available delivery partners.
2. Exclude partners who previously rejected or failed to respond to the same order.
3. Calculate the distance between the restaurant and eligible delivery partners.
4. Filter delivery partners using the configured assignment radius.
5. Select the nearest eligible delivery partner.
6. Create a delivery assignment with a configurable response deadline.
7. Attempt reassignment when the delivery partner rejects the request or fails to respond within the deadline.

This approach automates delivery allocation and reduces the need for manual intervention.

## Background Processing

The application uses hosted background services to manage time-sensitive operations.

### DeliveryAssignmentTimeoutService

- Monitors pending delivery assignments.
- Detects assignments that exceed their response deadline.
- Marks expired assignments and attempts reassignment.

### RestaurantOrderTimeoutService

- Monitors orders awaiting restaurant confirmation.
- Automatically cancels orders that exceed the configured restaurant response deadline.

## Application Architecture

The application follows a controller-based REST API architecture with dedicated services, request DTOs, database entities and Entity Framework Core for database access.

```text
Client / Swagger
       |
       v
ASP.NET Core REST API
       |
       v
Authentication & Authorization
       |
       v
Controllers
       |
       +--------------------+
       |                    |
       v                    v
Application Services    Background Services
       |                    |
       +--------------------+
       |
       v
Entity Framework Core
       |
       v
     MySQL
```

## Project Structure

```text
FoodDeliveryAPI/
|
|-- Controllers/
|-- DTOs/
|-- Data/
|   |-- FoodDeliveryDbContext.cs
|-- Enums/
|-- Filters/
|-- Models/
|-- Properties/
|-- Services/
|   |-- Interfaces/
|   |-- AuditLogService.cs
|   |-- DeliveryAssignmentService.cs
|   |-- DeliveryAssignmentTimeoutService.cs
|   |-- EmailServices.cs
|   |-- JwtService.cs
|   |-- NotificationService.cs
|   |-- RestaurantOrderTimeoutService.cs
|-- Utilities/
|-- Program.cs
|-- appsettings.json
|-- FoodDeliveryAPI.csproj
|-- FoodDeliveryAPI.http
|-- fooddelivery_schema.sql
|-- .gitignore
|-- README.md
```

## Database Design

The application uses a MySQL relational database consisting of 20 tables.

The database supports the following entities and workflows:

- Users, admins, customers, restaurant owners and delivery partners
- Restaurants, cuisines and menu items
- Shopping carts and cart items
- Checkout, orders and order items
- Coupons and delivery assignments
- Feedback and menu item ratings
- Platform settings
- Support issues and audit logs

Database relationships and application-level database operations are managed through Entity Framework Core using `FoodDeliveryDbContext`.

The repository includes `fooddelivery_schema.sql` to simplify database initialization.

## Configurable Platform Settings

The application supports configurable business parameters stored in the database.

| Setting | Initial Value |
|---|---:|
| Restaurant search radius | 15 km |
| Delivery partner assignment radius | 5 km |
| Platform commission | 20% |
| Average delivery speed | 30 km/h |
| Base delivery fee | 20 |
| Delivery fee per km | 8 |
| Minimum delivery fee | 25 |
| Maximum delivery fee | 120 |
| Platform fee percentage | 2% |
| Delivery partner response timeout | 3 minutes |
| Minimum delivery time | 5 minutes |
| Restaurant response timeout | 5 minutes |

These initial values are included in the database initialization script.

## API Modules

| Controller | Responsibility |
|---|---|
| AuthController | User authentication and JWT generation |
| CustomersController | Customer, cart, checkout and order operations |
| RestaurantsController | Restaurant-related operations |
| RestaurantOwnersController | Restaurant management and order processing |
| DeliveryPartnersController | Delivery assignment and delivery operations |
| AdminController | Administrative operations and platform management |

The API endpoints can be explored and tested through Swagger when the application is running in the Development environment.

## Security Implementation

- JWT-based authentication
- Role-based endpoint authorization
- BCrypt password hashing and verification
- JWT signature, issuer, audience and lifetime validation
- Active-user validation using a custom action filter
- Sensitive configuration managed using .NET User Secrets
- Configuration placeholders instead of hardcoded credentials
- Git exclusion rules for local configuration and generated build files

## Getting Started

### Prerequisites

- .NET 8 SDK
- MySQL Server
- MySQL Workbench
- Git
- SMTP credentials for email functionality

### 1. Clone the Repository

```bash
git clone https://github.com/sravyasv/FoodDeliveryAPI.git
cd FoodDeliveryAPI
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Initialize the Database

1. Open MySQL Workbench and connect to your MySQL server.
2. Open the `fooddelivery_schema.sql` file included in this repository.
3. Execute the script on a fresh MySQL server or instance where the `fooddeliverydb` database does not already exist.

The SQL script includes:

- Database creation
- All 20 table definitions
- Primary keys and foreign key relationships
- Database constraints
- Initial platform configuration

The script does not include existing customer records, personal information or account credentials.

Additional user accounts and application data must be created before testing the respective workflows.

### 4. Configure User Secrets

Configure your MySQL connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=fooddeliverydb;User=YOUR_USERNAME;Password=YOUR_PASSWORD;"
```

Configure your JWT signing key:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_SECURE_RANDOM_SIGNING_KEY"
```

Use a securely generated random signing key of at least 32 bytes.

For email functionality, configure the following settings:

```bash
dotnet user-secrets set "EmailSettings:SenderEmail" "YOUR_EMAIL"
dotnet user-secrets set "EmailSettings:AppPassword" "YOUR_APP_PASSWORD"
dotnet user-secrets set "EmailSettings:NotificationEmail" "YOUR_NOTIFICATION_EMAIL"
```

Replace all placeholder values with your own configuration.

Never commit actual database credentials, JWT signing keys or email passwords to version control.

### 5. Run the Application

```bash
dotnet run --launch-profile https
```

### 6. Access Swagger

Open the HTTPS application URL displayed in the terminal and append `/swagger`.

Use Swagger to explore the available API endpoints.

For protected endpoints:

1. Authenticate using the login endpoint.
2. Copy the generated JWT token.
3. Use the Swagger Authorize option to provide the token.
4. Access endpoints permitted for the authenticated user role.

## Engineering Highlights

- Geographic distance calculation using the Haversine formula
- Automated delivery partner allocation and reassignment
- Configurable business rules and response deadlines
- Hosted background services for timeout management
- Multi-role authentication and authorization
- Dependency injection and service interfaces
- Relational database modelling
- Order lifecycle and business workflow management
- Administrative auditing and support issue resolution
- Secure configuration management
- Database initialization script for local setup

## Project Scope

This project focuses on backend development and food delivery business logic.

The repository contains the REST API and database initialization script. Swagger provides an interface for exploring and testing the API.

Email communication is implemented using SMTP, while internal application notifications are currently console-based.

The project does not include a dedicated frontend, live GPS tracking or an integrated payment gateway.

The database initialization script has been prepared for fresh installations but has not yet been independently tested on a clean MySQL instance.

## Author

**Sravya Sankranthi**

GitHub: [sravyasv](https://github.com/sravyasv)
