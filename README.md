# 2C2P Technical Assignment

This document provides instructions on how to set up and run the complete application, including the database, the C# backend API, and the Angular frontend.

---

## 🛠️ Prerequisites

Before you begin, you will need to install the following software on your machine:

1.  **Visual Studio 2022:**
    * Required for the .NET 8 backend.
    * Download from: [visualstudio.microsoft.com](https://visualstudio.microsoft.com/downloads/)
    * During installation, make sure to include the **ASP.NET and web development** workload.

2.  **.NET 8 SDK:**
    * The software development kit for the backend.
    * Download from: [dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

3.  **SQL Server 2019 Express:**
    * The database server.
    * Download from: [Microsoft SQL Server 2019 Express](https://www.microsoft.com/en-us/download/details.aspx?id=101064)

4.  **SQL Server Management Studio (SSMS):**
    * The tool used to manage the database.
    * Download from: [Download SSMS](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

5.  **Node.js (LTS):**
    * Required to run the Angular application.
    * Download from: [nodejs.org](https://nodejs.org/)

6.  **Angular CLI (v20):**
    * This project uses **Angular 20**.
    * Install the Angular CLI globally from your terminal after installing Node.js:
        ```bash
        npm install -g @angular/cli
        ```

---

## 1. 🗄️ Database Setup

1.  **Install SQL Server Express:**
    * Run the installer you downloaded.
    * Select the **Basic** installation type.
    * Once installation is complete, **copy the connection string** provided on the final screen and save it to a notepad. You will need this for the API.

2.  **Connect to SSMS:**
    * Open **SQL Server Management Studio (SSMS)**.
    * A "Connect to Server" dialog will appear.
    * In the **Connection Properties** tab, check the **"Trust Server Certificate"** box.
    * In the **Connection String** tab, paste the connection string you copied during setup.
    * Click **Apply**, then **Connect**.

3.  **Create the Database:**
    * In the **Object Explorer** panel, expand your server.
    * Right-click the **Databases** folder and select **New Database...**
    * Enter `2C2P` for the **Database name** and click **OK**.

4.  **Run the SQL Scripts:**
    * Right-click the `2C2P` database in the Object Explorer and select **New Query**.
    * Open the `table-set-up.sql` file located in the `/API/Resources/` folder of this repository.
    * Copy the contents of the file, paste it into the new query window in SSMS, and click **Execute**.
    * Repeat this process for the `initialize-data.sql` file (also in `/API/Resources/`) to populate the tables with initial data.

---

## 2. 🖥️ C# Backend Setup (API)

1.  **Open the Solution:**
    * Navigate to the `/API/` folder and open the `2C2P.sln` (or your solution file) in **Visual Studio 2022**.

2.  **Update Connection String:**
    * In the **Solution Explorer**, find the `Invoice` project.
    * Open the `launchSettings.json` file.
    * Find the placeholder connection string and replace it with the one you copied during the SQL Server setup.

3.  **Run the Application:**
    * Press the green "Start" button (or `F5`) in Visual Studio to build and run the application in debug mode.
    * A browser or console window will open, indicating the API is running.

---

## 3. 🌐 Angular Frontend Setup (Web)

1.  **Navigate to Folder:**
    * Open a new terminal (like PowerShell or Command Prompt).
    * Navigate to the web project folder:
        ```bash
        cd Web/web-2c2p
        ```

2.  **Install Dependencies:**
    * Run the following command to install all the required Node.js packages:
        ```bash
        npm install
        ```

3.  **Run the Application:**
    * Once the installation is complete, start the local development server:
        ```bash
        ng serve
        ```

4.  **Open in Browser:**
    * Open your web browser and go to:
        ```
        http://localhost:4200
        ```
    * The application should now be running and connected to your local backend.

---

## 4. 📝 Notes

### Log Files
* The C# application will generate log files. These can be found in the following directory:
    ```
    C:/2c2p-assignment/logs
    ```

### Test Files
* Sample `.csv` and `.xml` files for testing the upload feature are located in the repository at:
    ```
    /Resources/test data
    ```
