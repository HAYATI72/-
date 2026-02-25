using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace ПО_для_управления_заказами_и_учета_продукции.DbContext
{
    // Ручной инициализатор БД (оставлен для совместимости с текущими формами)
    public class DbContext
    {
        private readonly string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";
        private readonly string databaseName = "CafeManagementDB";

        public void CreateDatabase()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string createDbQuery = $@"
IF DB_ID('{databaseName}') IS NULL
BEGIN
    CREATE DATABASE [{databaseName}]
END";

                    using (SqlCommand command = new SqlCommand(createDbQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    connection.ChangeDatabase(databaseName);

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.Categories', 'U') IS NULL
CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
)");

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.Clients', 'U') IS NULL
CREATE TABLE dbo.Clients (
    ClientId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Surname NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Registration_Date DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(100) NOT NULL
)");

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.Employees', 'U') IS NULL
CREATE TABLE dbo.Employees (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    RoleId INT NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    HireDate DATETIME NOT NULL DEFAULT GETDATE(),
    Salary DECIMAL(18,2) NOT NULL
)");

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.Menu', 'U') IS NULL
CREATE TABLE dbo.Menu (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CategoryId INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Cost DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    Portion INT NOT NULL,
    CONSTRAINT FK_Menu_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId)
)");

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.Orders', 'U') IS NULL
CREATE TABLE dbo.Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    ClientId INT NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    Notes NVARCHAR(150) NULL,
    CONSTRAINT FK_Orders_Clients FOREIGN KEY (ClientId) REFERENCES dbo.Clients(ClientId)
)");

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
CREATE TABLE dbo.OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId),
    CONSTRAINT FK_OrderItems_Menu FOREIGN KEY (ProductId) REFERENCES dbo.Menu(ProductId)
)");

                    ExecuteNonQuery(connection, @"
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(100) NOT NULL
)");

                    InsertSampleData(connection);
                    MessageBox.Show("База данных и таблицы успешно созданы!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ExecuteNonQuery(SqlConnection connection, string sql)
        {
            using var command = new SqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }

        private void InsertSampleData(SqlConnection connection)
        {
            ExecuteNonQuery(connection, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
INSERT INTO dbo.Categories (CategoryName)
VALUES
(N'Первое'),
(N'Завтраки'),
(N'Выпечка'),
(N'Десерты'),
(N'Кофе'),
(N'Чай'),
(N'Холодные напитки')");

            ExecuteNonQuery(connection, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Clients)
INSERT INTO dbo.Clients (Name, Surname, Phone, Email, Registration_Date, Status)
VALUES
(N'Алексей', N'Иванов', N'+78888888888', N'alex99@gmail.com', '2025-10-10', N'VIP'),
(N'Данил', N'Данилов', N'+77777777777', N'alex999@gmail.com', '2025-10-10', N'VIP'),
(N'Дмитрий', N'Иванов', N'+79999999999', N'alex1000@gmail.com', '2025-10-10', N'Обычный')");

            ExecuteNonQuery(connection, @"
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
INSERT INTO dbo.Users (Username, Password, Role)
VALUES
(N'Директор', N'1234', N'Директор'),
(N'Официант', N'1234', N'Официант'),
(N'Повар', N'1234', N'Повар'),
(N'Менеджер', N'1234', N'Менеджер')");
        }

        public void TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    MessageBox.Show("Подключение к SQL Server успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
