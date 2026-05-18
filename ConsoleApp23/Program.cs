using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ArenaGame
{
    class Program
    {
        static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FantasyDB;Integrated Security=True;";

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            EnsureBattleTables();

            Console.WriteLine("=== АРЕНА ГЕРОЕВ ===");
            while (true)
            {
                Console.WriteLine("\n1. Показать героев");
                Console.WriteLine("2. Начать бой");
                Console.WriteLine("3. Выход");
                Console.Write("Выбор: ");
                var choice = Console.ReadLine();

                if (choice == "1") ShowHeroes();
                else if (choice == "2") StartBattleMenu();
                else if (choice == "3") break;
                else Console.WriteLine("Неверный выбор!");
            }
        }

 
        static void EnsureBattleTables()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                IF OBJECT_ID('Battles') IS NULL
                CREATE TABLE Battles(
                    BattleId INT IDENTITY PRIMARY KEY,
                    Hero1Id INT,
                    Hero2Id INT,
                    WinnerId INT NULL,
                    StartedAt DATETIME,
                    EndedAt DATETIME
                );
                IF OBJECT_ID('BattleLog') IS NULL
                CREATE TABLE BattleLog(
                    LogId INT IDENTITY PRIMARY KEY,
                    BattleId INT,
                    TurnNumber INT,
                    ActorHeroId INT,
                    Action NVARCHAR(100),
                    Value NVARCHAR(200),
                    CreatedAt DATETIME DEFAULT GETDATE()
                );";
                new SqlCommand(sql, conn).ExecuteNonQuery();
            }
        }

        class Hero
        {
            public int Id;
            public string Name;
            public string Race;
            public int Level;
            public int Power;
            public int HP => Level * 10 + Power;
        }

        static List<Hero> GetHeroes()
        {
            var heroes = new List<Hero>();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Name, Race, Level, Power FROM Heroes", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        heroes.Add(new Hero
                        {
                            Id = (int)r["Id"],
                            Name = (string)r["Name"],
                            Race = (string)r["Race"],
                            Level = (int)r["Level"],
                            Power = (int)r["Power"]
                        });
                    }
                }
            }
            return heroes;
        }

        static void ShowHeroes()
        {
            Console.WriteLine("\n=== Герои ===");
            foreach (var h in GetHeroes())
                Console.WriteLine($"{h.Id}. {h.Name} ({h.Race}) — Уровень {h.Level}, Сила {h.Power}");
        }

        static Hero LoadHero(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Id, Name, Race, Level, Power FROM Heroes WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Hero
                        {
                            Id = (int)r["Id"],
                            Name = (string)r["Name"],
                            Race = (string)r["Race"],
                            Level = (int)r["Level"],
                            Power = (int)r["Power"]
                        };
                    }
                }
            }
            return null;
        }
        static void HeroItems()
        {
            string sql = " SELECT Race, COUNT(*) AS Count FROM Heroes GROUP BY Race";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                int cnt = (int)cmd.ExecuteScalar();
                Console.WriteLine($"всего героев: {cnt}");
            }
        }
        int CalcDamage(Hero attacker)
        {
            var rnd = new Random();
            int min = Math.Max(1, attacker.Power / 2);
            int max = Math.Max(min, attacker.Power);
            return rnd.Next(min, max + 1);
        }
        static void HeroHP()
        {

            Console.Write("id Heroes: "); var id = Console.ReadLine();
            Console.Write("новый HP: "); var hp = int.Parse(Console.ReadLine());
            Console.Write(" новая сила: "); var pow = Console.ReadLine();

            string sql = "UPDATE Heroes SET HP = Level*10 + Power WHERE Id = @id;";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@lvl", hp);
                cmd.Parameters.AddWithValue("@pow", pow);
                cmd.Parameters.AddWithValue("@id", id);
            }
        }
        static void GetHeroItems()
        {
            Console.Write("Введите ID Heroes: ");
            int id = int.Parse(Console.ReadLine());

            string sql = "SELECT h.Name, i.ItemName, hi.Quantity FROM HeroItems hiJOIN Heroes h ON hi.HeroId = h.IdJOIN Items i ON hi.ItemId = i.IdWHERE h.Id = @id";


            using (var conn = new SqlConnection((connectionString)))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n           оружия  Heroes:");
                    while (reader.Read())
                        Console.WriteLine($"{reader["Name"]} {reader["ItemName"]}  { reader["Quantity"]} ({ reader["HeroItems"]})");
                }
            }
        }
        static void AddHero()
        {
            Console.Write("введите имя: "); var name = Console.ReadLine();
            Console.Write("раса: "); var race = Console.ReadLine();
            Console.Write("уровень: "); var lvl = int.Parse(Console.ReadLine());
            Console.Write("сила: "); var pow = Console.ReadLine();
            string sql = "INSERT INTO Students (HeroName,HeroRace , HeroLevel,HeroPower) VALUES (@name, @race, @lvl, @pow.)";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@race", race);
                cmd.Parameters.AddWithValue("@lvl", lvl);
                cmd.Parameters.AddWithValue("@pow", pow);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine("     герой  добавлен.");
        }

        static void DeleteHero()
        {
            Console.Write("ID героя для удаления: ");
            int id = int.Parse(Console.ReadLine());
            string sql = "DELETE FROM Heroes WHERE Id=@id";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine(" герой удалён.");
        }
        static void StartBattleMenu()
        {
            ShowHeroes();
            Console.Write("\nВведите ID своего героя: ");
            if (!int.TryParse(Console.ReadLine(), out int heroId)) return;

            Console.Write("Введите ID противника: ");
            if (!int.TryParse(Console.ReadLine(), out int enemyId)) return;

            var hero = LoadHero(heroId);
            var enemy = LoadHero(enemyId);
            if (hero == null || enemy == null)
            {
                Console.WriteLine("Некорректные ID!");
                return;
            }

            StartBattle(hero, enemy);
        }

        static void StartBattle(Hero player, Hero enemy)
        {
            int playerHP = player.HP;
            int enemyHP = enemy.HP;
            int turn = 1;
            int battleId = InsertBattle(player.Id, enemy.Id);

            Console.WriteLine($"\n⚔️  Бой начинается! {player.Name} против {enemy.Name}\n");

            var rnd = new Random();
            while (playerHP > 0 && enemyHP > 0)
            {
                Console.WriteLine($"\n--- Ход {turn} ---");
                Console.WriteLine($"{player.Name}: {playerHP} HP | {enemy.Name}: {enemyHP} HP");
                Console.WriteLine("1. Атаковать");
                Console.WriteLine("2. Использовать предмет");
                Console.WriteLine("3. Сдаться");
                Console.Write("Выбор: ");
                string action = Console.ReadLine();

                if (action == "1")
                {
                    int dmg = rnd.Next(player.Power / 2, player.Power + 1);
                    enemyHP -= dmg;
                    Console.WriteLine($"{player.Name} наносит {dmg} урона!");
                    LogTurn(battleId, turn, player.Id, "Attack", $"Damage={dmg}");
                }
                else if (action == "2")
                {
                    Console.WriteLine("Вы используете кольцо силы и лечитесь на 10 HP!");
                    playerHP += 10;
                    LogTurn(battleId, turn, player.Id, "UseItem", "RingOfPower +10HP");
                }
                else if (action == "3")
                {
                    Console.WriteLine($"{player.Name} сдаётся!");
                    LogTurn(battleId, turn, player.Id, "Retreat", "-");
                    UpdateBattle(battleId, enemy.Id);
                    return;
                }
                else
                {
                    Console.WriteLine("Неизвестное действие!");
                    continue;
                }

                if (enemyHP <= 0) break;

                int enemyDmg = rnd.Next(enemy.Power / 2, enemy.Power + 1);
                playerHP -= enemyDmg;
                Console.WriteLine($"{enemy.Name} атакует и наносит {enemyDmg} урона!");
                LogTurn(battleId, turn, enemy.Id, "Attack", $"Damage={enemyDmg}");

                turn++;
            }

            int winnerId = playerHP > 0 ? player.Id : enemy.Id;
            UpdateBattle(battleId, winnerId);
            Console.WriteLine($"\n🏆 Победитель: {(playerHP > 0 ? player.Name : enemy.Name)}!");
        }

        static int InsertBattle(int hero1Id, int hero2Id)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Battles (Hero1Id, Hero2Id, StartedAt) VALUES (@h1,@h2,GETDATE()); SELECT SCOPE_IDENTITY();", conn);
                cmd.Parameters.AddWithValue("@h1", hero1Id);
                cmd.Parameters.AddWithValue("@h2", hero2Id);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        static void UpdateBattle(int battleId, int winnerId)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Battles SET WinnerId=@w, EndedAt=GETDATE() WHERE BattleId=@b", conn);
                cmd.Parameters.AddWithValue("@w", winnerId);
                cmd.Parameters.AddWithValue("@b", battleId);
                cmd.ExecuteNonQuery();
            }
        }

        static void LogTurn(int battleId, int turn, int actorId, string action, string value)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO BattleLog (BattleId, TurnNumber, ActorHeroId, Action, Value) VALUES (@b,@t,@a,@act,@val)", conn);
                cmd.Parameters.AddWithValue("@b", battleId);
                cmd.Parameters.AddWithValue("@t", turn);
                cmd.Parameters.AddWithValue("@a", actorId);
                cmd.Parameters.AddWithValue("@act", action);
                cmd.Parameters.AddWithValue("@val", value);
                cmd.ExecuteNonQuery();
            }
        }
    }
}