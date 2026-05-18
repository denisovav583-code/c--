using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace ConsoleApp21
{
    class Program
    {
        static string masterConn = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";
        static string dbConn = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FantasyDB;Integrated Security=True";

        static void Main(string[] args)
        {
            Console.WriteLine("===        Fantasy Battle Arena        ===");
            Console.WriteLine("1. Показать всех героев");
            Console.WriteLine("2. Выбрать героя и начать бой ");
            Console.WriteLine("3. Выход");
            switch (Console.ReadLine())
            {
                case "1": ShowHeroes(); break;
                case "2": SelectHero(); break;
                case "3": return;
            }


            // TODO: 1. Загрузить героев из базы и показать список 
            // (вызови метод GetHeroes()) 

            // TODO: 2. Предложить выбрать двух героев — игрока и противника

            // TODO: 3. Загрузить предметы для каждого героя (метод  GetHeroItems)

            // TODO: 4. Рассчитать силу атаки и защиты 

            // TODO: 5. Запустить бой (метод Battle) 

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        //            Получаем список героев 
        static List<Hero> GetHeroes()
        {
            List<Hero> heroes = new List<Hero>();

            using (var conn = new SqlConnection(dbConn))
            {
                conn.Open();
                string sql = "SELECT Id, Name, Race, Level FROM Heroes";

                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        heroes.Add(new Hero
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Race = reader.GetString(2),
                            Level = reader.GetInt32(3)
                        });
                    }
                }
            }

            return heroes;
        }
        static void EnsureBattleTables()
        {
            using (var conn = new SqlConnection(masterConn))
            {
                conn.Open();
                string createDb = "IF DB_ID('FantasyDB') IS NULL CREATE DATABASE FantasyDB;";
                new SqlCommand(createDb, conn).ExecuteNonQuery();
            }

            using (var conn = new SqlConnection(dbConn))
            {
                conn.Open();

                string createBattles = @"IF OBJECT_ID('Battles')
                 IS NULLCREATE TABLE Battles(BattleId INT IDENTITY PRIMARY KEY,
                 Hero1Id INT,Hero2Id INT,WinnerId INT NULL
                StartedAt DATETIME,EndedAt DATETIME);";

                string createBattleLog = @" IF OBJECT_ID('BattleLog') IS NULL
                 CREATE TABLE BattleLog(
                 LogId INT IDENTITY PRIMARY KEY,
                 BattleId INT,
                 TurnNumber INT,
                 ActorHeroId INT,
                 Action NVARCHAR(100),
                Value NVARCHAR(200),
                 CreatedAt DATETIME DEFAULT GETDATE());";



                new SqlCommand(createBattles, conn).ExecuteNonQuery();
                new SqlCommand(createBattleLog, conn).ExecuteNonQuery();

            }

        }
        //        Загрузка предметов героя 
        static void HeroLoadHero()
        {
            Console.Write("Введите ID героя: ");
            int id = int.Parse(Console.ReadLine());

            string sql = "UPDATE Heroes SET Level*10 + Power Id = @id";
            using (var conn = new SqlConnection(dbConn))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows > 0 ? "⚔️ Герой стал сильнее!" : "❌ Герой не найден.");
            }
        }
        static void ShowHeroes()
        {
            using (var conn = new SqlConnection(dbConn))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Name, Race, Level, Power FROM Heroes WHERE Id = @id.", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\nID | Name       | Race     | Level | Power");
                    Console.WriteLine("----------------------------------------------");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Id"],-2} | {reader["Name"],-10} | {reader["Race"],-8} | {reader["Level"],5} | {reader["Power"],5}");
                    }
                }
            }

        }
        static List<Item> GetHeroItems(int heroId)
        {
            List<Item> items = new List<Item>();
            Console.Write("Введите ID Heroes: ");
            int id = int.Parse(Console.ReadLine());

           
            string sql = "@SELECT i.ItemName, i.Type, hi.Quantity  FROM HeroItems hi JOIN Items i ON i.Id = hi.ItemId WHERE hi.HeroId = @id; ";
            using (var conn = new SqlConnection((masterConn)))
            using (var cmd = new SqlCommand(sql, conn))
            {
               
                   
               
                    cmd.Parameters.AddWithValue("@id", heroId);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new Item
                            {
                                Name = reader.GetString(0),
                                Type = reader.GetString(1),
                                Quantity = reader.GetInt32(2)
                            });
                          Console.WriteLine($"{reader["Name"]} {reader["ItemName"]}  { reader["Quantity"]} ({ reader["HeroItems"]})");
                }
                        }
                    }
                
            }

            return items;
        }
        static void SelectHero()
        {
            using (var conn = new SqlConnection(dbConn))
            {
                conn.Open();

                string seedHeroes = @"
                IF NOT EXISTS (SELECT * FROM Heroes)
                INSERT INTO Heroes (Name, Race, Level, Power)
                VALUES ('Aragorn','Human',10,85),
                       ('Legolas','Elf',9,75),
                       ('Gimli','Dwarf',8,80);";
                new SqlCommand(seedHeroes, conn).ExecuteNonQuery();

                string seedItems = @"
                IF NOT EXISTS (SELECT * FROM Items)
                INSERT INTO Items (ItemName, Type)
                VALUES ('Sword','Weapon'),('Shield','Armor'),('Ring of Power','Artifact');";
                new SqlCommand(seedItems, conn).ExecuteNonQuery();

                string seedHeroItems = @"
                IF NOT EXISTS (SELECT * FROM HeroItems)
                BEGIN
                    INSERT INTO HeroItems (HeroId, ItemId, Quantity)
                    VALUES (1,1,2),(1,2,1),(2,3,1);
                END";
                new SqlCommand(seedHeroItems, conn).ExecuteNonQuery();
            }

            Console.WriteLine("✅ Первичные данные загружены.");
        }

        //               Расчёт силы героя 
        static int CalculatePower(List<Item> items)
        {
            int power = 10; // базовая сила 

            foreach (var item in items)
            {
                // TODO: Придумай правила: 
                // Weapon = +5 к атаке, Armor = +3 к защите, Artifact = +7 универсально
                // Используй item.Type, item.Quantity 
            }

            return power;
        }

        //        Бой между героями 
        static void Battle(Hero hero1, List<Item> items1, Hero hero2, List<Item> items2)
        {
            Console.WriteLine($"\n       {hero1.Name} VS {hero2.Name}       ");

            int power1 = CalculatePower(items1);
            int power2 = CalculatePower(items2);

            // TODO: Реализуй несколько раундов боя (например, 3) 
            // Каждый раунд герои наносят урон, зависящий от силы уровня.
            // Побеждает тот, кто выживает. 

            // Подсказка: 
            // for (int round = 1; round <= 3; round++) { ... } 
            // Используй Random для случайных колебаний силы удара. 

            Console.WriteLine("\n      Победитель: ??? (выведи имя героя)");
        }

        static void ShowHeroItems()
        {
            Console.Write("Введите ID героя: ");
            int id = int.Parse(Console.ReadLine());

            string sql = @"
                SELECT h.Name, i.ItemName, hi.Quantity
                FROM HeroItems hi
                JOIN Heroes h ON h.Id = hi.HeroId
                JOIN Items i ON i.Id = hi.ItemId
                WHERE h.Id = @id;";

            using (var conn = new SqlConnection(masterConn))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        Console.WriteLine("❌ У героя нет предметов или неверный ID.");
                        return;
                    }

                    string heroName = "";
                    Console.WriteLine("\n🎒 Предметы героя:");
                    while (reader.Read())
                    {
                        heroName = reader["Name"].ToString();
                        Console.WriteLine($"- {reader["ItemName"]} ({reader["Quantity"]} шт.)");
                    }
                    Console.WriteLine($"({heroName})");
                }
            }
        }
    }
    //       Классы-модели 
    class Hero
    {
        public int Id;
        public string Name;
        public string Race;
        public int Level;
    }

    class Item
    {
        public string Name;
        public string Type;
        public int Quantity;
    }
} 
 
    