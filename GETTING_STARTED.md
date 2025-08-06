# Getting Started

1. **Enter to Project Directory**
	
    - Enter to project directory in your local machine:
    	```bash
		cd path/to/project/LanCustomTemplate_MM_API_DOTNET
		```

2. **Understand the Project Structure**
	
    - Familiarize yourself with the folder structure outlined in the documentation.
	- Focus on the `/LanCustomTemplate_MM_API_DOTNET` directory, which contains all domain modules and shared components.

3. **Set Up the Development Environment**
	
    - Install the required tools and dependencies:
		- A database system (e.g., SQL Server, PostgreSQL).
		- Redis (if caching is enabled).
    - Run the following commands to restore dependencies:
    	```bash
		dotnet restore
		```

4. **Run the Application**
	
    - Start the application locally:
    	```bash
		dotnet watch --project path/to/project/WebAPI/WebAPI.csproj
		```
    - Access the API documentation at `http://localhost:5184/api/docs/v1`.

5. **Database Migration**
    
    - Create database migration files:
        ```shell
        ./addmigration.sh <MODULE_NAME> <MIGRATION_NAME>
        ```
    - Remove database migration file:
        ```shell
        dotnet ef migrations remove --project path/to/project/Sources/Module/<MODULE_NAME>Module/<MODULE_NAME>Module.csproj
        ```

6. **Create Database**
	
    - Apply database migrations to set up the schema:
        ```bash
		./migrateall.sh
		```
