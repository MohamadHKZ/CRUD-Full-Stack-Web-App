# CRUD Application

This project implements a Create, Read, Update, and Delete (CRUD) application for managing person and country data. It consists of a .NET backend and a frontend developed using HTML, CSS, and JavaScript.

## Features

### Person Management

-   **Create New Persons**: Functionality to add new person records, including details such as name, email, date of birth, gender, address, and country of residence.
-   **View All Persons**: Displays all registered persons in a tabular format.
-   **Update Person Details**: Allows modification of existing person records.
-   **Delete Persons**: Provides the ability to remove person records from the system.
-   **Search and Filter**: Supports searching and filtering of person records based on various criteria.
-   **Sorting**: Enables sorting of data within the person table by different columns.

### Country Management

-   **Pre-defined Countries**: The application utilizes a pre-defined list of countries for association with person records.

### User Interface (UI)

-   **Responsive Design**: The frontend is designed to be responsive, adapting to various device screen sizes.
-   **Dynamic Content Loading**: Content is loaded dynamically to enhance user interaction.
-   **Modular Components**: The frontend is structured using modular components for improved maintainability and reusability.

## Technical Methodology and Technologies

### Backend

-   **.NET 8.0**: The backend is developed using .NET 8.0.
-   **ASP.NET Core Web API**: RESTful APIs are implemented using ASP.NET Core to handle data operations.
-   **Entity Framework Core**: Utilized for data persistence and database interactions, supporting SQL Server.
-   **SQL Server**: Employed as the primary database for storing person and country data.
-   **C#**: The backend logic is implemented in C#.
-   **Unit Testing**: Unit tests are included to ensure the reliability and correctness of backend services.

### Frontend

-   **HTML5**: Used for structuring the web pages.
-   **CSS3**: Applied for styling and responsive design.
-   **JavaScript (Vanilla JS)**: Powers interactive elements and dynamic content loading.
-   **Modular JavaScript**: Code is organized into reusable components. This frontend was intentionally developed without the use of a JavaScript framework to gain a deeper understanding of core web technologies and the challenges involved in building complex UIs from scratch.


## Project Structure

The project is organized into two main directories:

-   `CRUD Backend/`: Contains server-side code, including API endpoints, database models, services, and business logic.
    -   `CRUD/`: The main ASP.NET Core Web API project.
    -   `Entities/`: Defines database models and `DbContext` for Entity Framework Core.
    -   `ServiceContracts/`: Contains interfaces and DTOs for defining service contracts.
    -   `Services/`: Implements business logic and interacts with the database.

-   `CRUD Frontend/`: Contains client-side code, including HTML pages, CSS stylesheets, and JavaScript files.
    -   `Components/`: Reusable UI components.
    -   `css/`: Global stylesheets.
    -   `js/`: Core JavaScript files, including application logic and API interactions.
    -   `assets/`: Static assets such as fonts, icons, and images.

## Setup and Installation

To set up and run this project locally, follow these steps:

### Prerequisites

-   [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
-   [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express/LocalDB)
-   A code editor (e.g., Visual Studio Code, Visual Studio)

### Backend Setup

1.  **Navigate to the Backend Directory**:
    ```bash
    cd CRUD Backend/CRUD
    ```

2.  **Update Database Connection String**: Modify the `DefaultConnection` string in `appsettings.json` (or `appsettings.Development.json`) to point to your SQL Server instance.

    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=PeopleDb;Trusted_Connection=True;MultipleActiveResultSets=true"
      },
      "Logging": {
        "LogLevel": {
          "Default": "Information",
          "Microsoft.AspNetCore": "Warning"
        }
      },
      "AllowedHosts": "*"
    }
    ```

3.  **Apply Migrations and Update Database**: From the `CRUD Backend/CRUD` directory, execute the following command to create the database and tables:

    ```bash
    dotnet ef database update
    ```
    *Note: If `dotnet ef` is not recognized, install Entity Framework Core tools globally: `dotnet tool install --global dotnet-ef`.*

4.  **Run the Backend Application**:
    ```bash
    dotnet run
    ```
    The backend API will typically run on `https://localhost:7000` or `http://localhost:5000`.

### Frontend Setup

1.  **Navigate to the Frontend Directory**:
    ```bash
    cd CRUD Frontend
    ```

2.  **Open `index.html`**: Open the `index.html` file in a web browser (make sure to use live server so fetch can work). This frontend was developed using vanilla JavaScript, HTML, and CSS, without relying on any external frameworks or libraries. This approach was taken to gain a deeper understanding of core web technologies and the complexities involved in building user interfaces from scratch. Ensure the backend is running before accessing the frontend.

## Usage

After both the backend and frontend are operational:

1.  **Access the Frontend**: Open `CRUD Frontend/index.html` in your web browser.
2.  **Add New Persons**: Use the provided interface to add new person records.
3.  **View and Manage**: The table displays existing person records. Search, filter, update, and delete operations can be performed through the UI.



