using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ПО_для_управления_заказами_и_учета_продукции.Modules;

namespace ПО_для_управления_заказами_и_учета_продукции.DbContext // DBConnect
{
    public class DbContext
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True";
        private string databaseName = "CafeManagementDB";

        public void CreateDatabase()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Создание БД
                    string createDbQuery = $@"
                    IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{databaseName}')
                    BEGIN 
                    CREATE DATABASE [{databaseName}]
                    PRINT 'База данных {databaseName} создана'
                    END
                    ELSE
                    PRINT 'База данных {databaseName} уже существует'";

                    using (SqlCommand command = new SqlCommand(createDbQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // переключение на созданную БД
                    connection.ChangeDatabase(databaseName);


                    // Создание таблицы Categories
                    string createCategoriesTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
                    CREATE TABLE Categories (
                    CategoryId INT PRIMARY KEY IDENTITY(1,1),
                    CategoryName NVARCHAR(100))";

                    using (SqlCommand command = new SqlCommand(createCategoriesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }


                    // Создание таблицы Clients
                    string createClientsTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clients' AND xtype='U')
                    CREATE TABLE Clients (
                    ClientId INT PRIMARY KEY IDENTITY(1,1),
                    Name NVARCHAR(100),
                    Surname NVARCHAR(100),
                    Phone NVARCHAR(20),
                    Email NVARCHAR(100),
                    Registration_Date DATETIME DEFAULT GETDATE(),
                    Status NVARCHAR(100)
                    )";

                    using (SqlCommand command = new SqlCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }


                    // Создание таблицы Employees
                    string createEmployeesTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employees' AND xtype='U')
                    CREATE TABLE Employees (
                    EmployeesId INT PRIMARY KEY IDENTITY(1,1),
                    FirstName NVARCHAR(100),
                    LastName NVARCHAR(100),
                    RoleId INT,
                    Phone NVARCHAR(20),
                    Email NVARCHAR(100),
                    HireDate DATETIME DEFAULT GETDATE(),
                    Salary decimal,
                    FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE SET NUll
                    )";

                    using (SqlCommand command = new SqlCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }


                    // Создание таблицы Menu
                    string createMenuTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Menu' AND xtype='U')
                    CREATE TABLE Menu (
                    ProductId INT PRIMARY KEY IDENTITY(1,1),
                    Name NVARCHAR(100),
                    CategoryId INT,
                    Price DECIMAL,
                    Cost INT,
                    Stock INT,
                    Portion INT,
                    FOREIGN KEY (CategoryId) REFERENCES Categorys(Id) ON DELETE SET NUll
                    )";

                    using (SqlCommand command = new SqlCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Создание таблицы Orders        
                    string createOrdersTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' AND xtype='U')
                    CREATE TABLE Orders (
                    OrderId INT PRIMARY KEY  IDENTITY(1,1),
                    ClientId INT,
                    OrderDate DATETIME DEFAULT GETDATE(),
                    TotalAmount decimal,
                    Status NVARCHAR(50),
                    Notes NVARCHAR(150),
                    FOREIGN KEY (ClientId) REFERENCES Clients(Id) ON DELETE SET NUll
                    )";

                    using (SqlCommand command = new SqlCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }


                    // Создание таблицы OrderItems   
                    string createOrderItemsTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='OrderItems' AND xtype='U')
                    CREATE TABLE OrderItems (
                    OrderItemId INT PRIMARY KEY IDENTITY(1,1),
                    OrderId INT,
                    ProductId INT,
                    Quantity INT,
                    Price decimal(100),
                    FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE SET NUll
                    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE SET NUll
                    )";

                    using (SqlCommand command = new SqlCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Создание таблицы Users 
                    string createUsersTable = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                    CREATE TABLE Users (
                    Id INT PRIMARY KEY IDENTITY(1,1),
                    Username NVARCHAR(100),
                    Password NVARCHAR(100),
                    Role NVARCHAR(100)
                    )";

                    using (SqlCommand command = new SqlCommand(createClientsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Вставка тестовых данных
                    InsertSampleData(connection);

                    MessageBox.Show("База данных и таблицы успешно созданы!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Тестовые категории
        private void InsertSampleData(SqlConnection connection)
        {
            string insertCategories = @"
                    IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Кофе')
                    INSERT INTO Categories (Name) VALUES
                    ('Первое')
                    ('Завтраки'),
                    ('Выпечка'),
                    ('Десерты'),
                    ('Кофе'),
                    ('Чай'),
                    ('Холодные напитки')
                    ";

            using (SqlCommand command = new SqlCommand(insertCategories, connection))
            {
                command.ExecuteNonQuery(); 
            }

            //Тестовые клиенты
            string insertClients = @"
                     IF NOT EXISTS (SELECT * FROM Clients WHERE Name = 'Алексей')
                     INSERT INTO Clients (Name, Surname, Phone, Email, Registration_Date, Status) VALUES
                     ('Алексей', 'Иванов', '+78888888888', 'alex99@gmail.com', '2025-10-10', 'VIP'),
                     ('Данил', 'Данилов', '+77777777777', 'alex999@gmail.com', '2025-10-10', 'VIP'),
                     ('Дмитрий', 'Иванов', '+79999999999', 'alex999@gmail.com', '2025-10-10', 'VIP'),
                     ('Олег', 'Иванов', '+70000000000', 'alex999@gmail.com', '2025-10-10', 'VIP'),
                     ('Михаил', 'Иванов', '+76666666666', 'alex999@gmail.com', '2025-10-10', 'VIP'),
                     ('Кирилл', 'Иванов', '+75555555555', 'alex999@gmail.com', '2025-10-10', 'VIP'),
                     ('Максим', 'Иванов', '+73333333333', 'alex999@gmail.com', '2025-10-10', 'VIP'),
                     ";

            using (SqlCommand command = new SqlCommand(insertClients, connection))
            {
                command.ExecuteNonQuery();
            }

            //Тестовые работники
            string insertEmployees = @"
                    IF NOT EXISTS (SELECT * FROM Employees WHERE FirstName = 'Данил')
                    INSERT INTO Employees (FirstName, LastName, RoleID, Phone, Email, HireDate, Salary) VALUES
                    ('Данил', 'Зябкин',  '1', '+72374293432', 'ewirsdf@gmail.com', '2024-12-12', '40000')
                    ('Мария', 'Иванова',  '2', '+78888888888', 'maria@gmail.com', '2024-12-12', '60000')
                    ('дадада', 'Данилов',  '3', '+78237823434', 'dkfjkjdsf@gmail.com', '2024-12-12', '50000')
                    ('Валерия', 'Сидр',  '4', '+72348224444', 'gjhjgh@gmail.com', '2024-12-12', '63000')
                    ('ееееее', 'Кашин',  '5', '+72343242434', 'zzzzzzf@gmail.com', '2024-12-12', '70000')
                    ('Ксения', 'Сидорова',  '6', '+79923132276', 'qeqwe@gmail.com', '2024-12-12', '65000')
                    ('Данил', 'Дачкин',  '7', '+73663636374', 'dkfjkjdsf@gmail.com', '2024-12-12', '72000')
                    ";

            using (SqlCommand command = new SqlCommand(insertEmployees, connection))
            {
                command.ExecuteNonQuery();
            }
  
            //Тестове Меню
            string insertMenu = @"
                    IF NOT EXISTS (SELECT * FROM Menu WHERE Name = 'Суп')
                    INSERT INTO Menu (Name, CategoryId, Price, Cost, Stock, Portion) VALUES
                    ('Суп', '1', '150', '', '', '')
                    ('Борщ', '1', '150', '', '', '')
                    ('Хлеб', '3', '40', '', '', '')
                    ";

            using (SqlCommand command = new SqlCommand(insertMenu, connection))
            {
                command.ExecuteNonQuery();
            }

            //Тестове Orders
            string insertOrders = @"
                    IF NOT EXISTS (SELECT * FROM Orders WHERE ClientId = '1')
                    INSERT INTO Orders (ClientId, OrderDate, TotalAmount, Status, Notes) VALUES
                    ('1', '1', '300', 'Частый_клиент', 'Обычный')
                    ('2', '2', '300', 'Частый_клиент', 'Накаченный')
                    ('3', '3', '500', 'VIP', 'Храмой')
                    ";

            using (SqlCommand command = new SqlCommand(insertMenu, connection))
            {
                command.ExecuteNonQuery();
            }

            //Тестове OrderItems
            string insertOrderItems = @"
                    IF NOT EXISTS (SELECT * FROM OrderItems WHERE OrderId = '1')
                    INSERT INTO OrderItems (OrderId, ProductId, Quantity, Price) VALUES
                    ('1', '1', '2', '150')
                    ('2', '2', '2', '150')
                    ('3', '3', '2', '150')
                    ";

            using (SqlCommand command = new SqlCommand(insertMenu, connection))
            {
                command.ExecuteNonQuery();
            }

            //Тестовые пользователи
            string insertUsers = @"
                    IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'Директор')
                    INSERT INTO Users (Username, Password, Role) VALUES
                    ('Директор', '1234', 'Директор')
                    ('Официант', '1234', 'Официант')
                    ('Повар', '1234', 'Повар'),
                    ('Менеджер', '1234', 'Менеджер')
                    ";

            using (SqlCommand command = new SqlCommand(insertMenu, connection))
            {
                command.ExecuteNonQuery();
            }
        }


        // Тестовое соединение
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
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}