using Microsoft.Data.Sqlite;
using LibraryApp.Services;

namespace LibraryApp.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();

        Execute(connection, @"
            CREATE TABLE IF NOT EXISTS Roles (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                PasswordSalt TEXT NOT NULL,
                FullName TEXT NOT NULL,
                RoleId INTEGER NOT NULL,
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY (RoleId) REFERENCES Roles(Id)
            );
            CREATE TABLE IF NOT EXISTS LoginAttempts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserLogin TEXT NOT NULL,
                IsSuccess INTEGER NOT NULL,
                Message TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS ActionLogs (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserLogin TEXT NOT NULL,
                ActionType TEXT NOT NULL,
                EntityName TEXT NOT NULL,
                EntityId TEXT NOT NULL,
                Details TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );
        ");

        Execute(connection, @"
            CREATE TABLE IF NOT EXISTS Genres (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS Publishers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS Authors (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS Books (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Isbn TEXT NOT NULL UNIQUE,
                YearPublished INTEGER NOT NULL,
                Quantity INTEGER NOT NULL DEFAULT 1,
                AvailableQuantity INTEGER NOT NULL DEFAULT 1,
                GenreId INTEGER,
                PublisherId INTEGER,
                FOREIGN KEY (GenreId) REFERENCES Genres(Id),
                FOREIGN KEY (PublisherId) REFERENCES Publishers(Id)
            );
            CREATE TABLE IF NOT EXISTS BookAuthors (
                BookId INTEGER,
                AuthorId INTEGER,
                PRIMARY KEY (BookId, AuthorId),
                FOREIGN KEY (BookId) REFERENCES Books(Id) ON DELETE CASCADE,
                FOREIGN KEY (AuthorId) REFERENCES Authors(Id)
            );
            CREATE TABLE IF NOT EXISTS Readers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                LibraryCardNumber TEXT NOT NULL UNIQUE,
                Phone TEXT,
                Email TEXT,
                RegistrationDate TEXT NOT NULL,
                IsActive INTEGER NOT NULL DEFAULT 1
            );
            CREATE TABLE IF NOT EXISTS Loans (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                BookId INTEGER NOT NULL,
                ReaderId INTEGER NOT NULL,
                LoanDate TEXT NOT NULL,
                DueDate TEXT NOT NULL,
                ReturnDate TEXT,
                Status TEXT NOT NULL DEFAULT 'Выдана',
                FOREIGN KEY (BookId) REFERENCES Books(Id),
                FOREIGN KEY (ReaderId) REFERENCES Readers(Id)
            );
            CREATE TABLE IF NOT EXISTS Fines (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                LoanId INTEGER NOT NULL,
                Amount REAL NOT NULL,
                IsPaid INTEGER NOT NULL DEFAULT 0,
                PaymentDate TEXT,
                FOREIGN KEY (LoanId) REFERENCES Loans(Id)
            );
        ");

        Execute(connection, "INSERT OR IGNORE INTO Roles (Id, Name) VALUES (1, 'admin'), (2, 'operator'), (3, 'user');");

        var adminSalt = PasswordHasher.GenerateSalt();
        var adminHash = PasswordHasher.HashPassword("admin123", adminSalt);
        Execute(connection, $@"INSERT OR IGNORE INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
            VALUES ('admin', '{adminHash}', '{adminSalt}', 'Администратор', 1, 1, '{DateTime.Now:yyyy-MM-dd HH:mm:ss}');");

        var operSalt = PasswordHasher.GenerateSalt();
        var operHash = PasswordHasher.HashPassword("oper123", operSalt);
        Execute(connection, $@"INSERT OR IGNORE INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
            VALUES ('operator', '{operHash}', '{operSalt}', 'Оператор', 2, 1, '{DateTime.Now:yyyy-MM-dd HH:mm:ss}');");

        var userSalt = PasswordHasher.GenerateSalt();
        var userHash = PasswordHasher.HashPassword("user123", userSalt);
        Execute(connection, $@"INSERT OR IGNORE INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
            VALUES ('user', '{userHash}', '{userSalt}', 'Читатель', 3, 1, '{DateTime.Now:yyyy-MM-dd HH:mm:ss}');");

        Execute(connection, "INSERT OR IGNORE INTO Genres (Id, Name) VALUES (1, 'Роман'), (2, 'Детектив'), (3, 'Фантастика');");
        Execute(connection, "INSERT OR IGNORE INTO Publishers (Id, Name) VALUES (1, 'Эксмо'), (2, 'АСТ'), (3, 'Питер');");
        Execute(connection, "INSERT OR IGNORE INTO Authors (Id, FullName) VALUES (1, 'Лев Толстой'), (2, 'Агата Кристи'), (3, 'Артур Кларк');");

        Execute(connection, "INSERT OR IGNORE INTO Books (Id, Title, Isbn, YearPublished, Quantity, AvailableQuantity, GenreId, PublisherId) VALUES (1, 'Война и мир', '978-5-17-118888-1', 1869, 5, 5, 1, 1);");
        Execute(connection, "INSERT OR IGNORE INTO BookAuthors (BookId, AuthorId) VALUES (1, 1);");
        Execute(connection, "INSERT OR IGNORE INTO Books (Id, Title, Isbn, YearPublished, Quantity, AvailableQuantity, GenreId, PublisherId) VALUES (2, 'Убийство в Восточном экспрессе', '978-5-04-091231-1', 1934, 3, 3, 2, 2);");
        Execute(connection, "INSERT OR IGNORE INTO BookAuthors (BookId, AuthorId) VALUES (2, 2);");

        Execute(connection, $@"INSERT OR IGNORE INTO Readers (Id, FullName, LibraryCardNumber, Phone, Email, RegistrationDate, IsActive)
            VALUES (1, 'Иванов Иван', 'LIB001', '+71234567890', 'ivan@lib.ru', '{DateTime.Now:yyyy-MM-dd}', 1);");
        Execute(connection, $@"INSERT OR IGNORE INTO Readers (Id, FullName, LibraryCardNumber, Phone, Email, RegistrationDate, IsActive)
            VALUES (2, 'Петрова Мария', 'LIB002', '+79876543210', 'maria@lib.ru', '{DateTime.Now:yyyy-MM-dd}', 1);");

        Execute(connection, $@"INSERT OR IGNORE INTO Loans (Id, BookId, ReaderId, LoanDate, DueDate, Status)
            VALUES (1, 1, 1, '{DateTime.Now:yyyy-MM-dd}', '{DateTime.Now.AddDays(14):yyyy-MM-dd}', 'Выдана');");
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}