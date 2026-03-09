using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace уровни_дз
{
    internal class GuessNumber
    {

        public void RandomNumber(int level, PlayerProfile player, List<PlayerProfile> playerProfiles)
        {
            Random random = new Random();
            int guessDigit;
            int maxRange;

            PlayersFileManager playersFileManager = new PlayersFileManager();

            if (level == 1)
            {
                guessDigit = random.Next(1, 11);

                maxRange = 10;
            }
            else if (level == 2)
            {
                guessDigit = random.Next(1, 51);

                maxRange = 50;
            }
            else if (level == 3)
            {
                guessDigit = random.Next(1, 101);

                maxRange = 100;
            }
            else if (level == 4)
            {
                guessDigit = random.Next(1, 251);

                maxRange = 250;
            }
            else
            {
                guessDigit = random.Next(1, 1001);

                maxRange = 1000;
            }

            Console.WriteLine($"~~~ Уровень {level} ~~~");
            Console.WriteLine("Настало время угадывать!");
            Console.WriteLine($"Введите число от 1 до {maxRange}");

            while (true)
            {
                string dig = Console.ReadLine();
                if (int.TryParse(dig, out int playerDigit))
                {
                    if (playerDigit > guessDigit)
                    {
                        Console.WriteLine("Меньше");
                    }
                    else if (playerDigit < guessDigit)
                    {
                        Console.WriteLine("Больше");
                    }
                    else
                    {
                        Console.WriteLine("Вы угадали! Поздравляю :)");

                        player.Score += level * level * 10;

                        if (level == player.MaxLevel && player.MaxLevel < 5)
                        {
                            player.MaxLevel += 1;
                        }

                        Console.WriteLine($"Текущие данные: Игрок - {player.PlayerName}, Макс.уровень - {player.MaxLevel}, Счет - {player.Score}");

                        playersFileManager.SaveFilePlayers(playerProfiles);

                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Некорректный ввод, попробуйте еще раз");
                }
            }
        }

        public void Start(PlayerProfile player, List<PlayerProfile> playerProfiles)
        {
            Console.WriteLine($"{player.PlayerName}, добро пожаловать в игру ~Угадай Число~");
            Console.WriteLine("Попробуй угадать какое число я загадал ;)\n");

            int level = ChooseLevel(player);
            RandomNumber(level, player, playerProfiles);

            List<PlayerProfile> leaderboard = new List<PlayerProfile>();
            LeaderbBoardFileManager leaderboardFileManager = new LeaderbBoardFileManager();
            leaderboardFileManager.ReadFileLeaderBord(leaderboard);

            while (true)
            {
                Console.WriteLine("1 - Выбрать уровень, 2 - Выйти");

                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    if (choice == 1)
                    {
                        level = ChooseLevel(player);
                        RandomNumber(level, player, playerProfiles);
                    }
                    else if (choice == 2)
                    {
                        leaderboardFileManager.UpdateLeaderboard(leaderboard, player);

                        Console.WriteLine("Конец игры ;)");

                        leaderboardFileManager.DisplayLeaderboard(playerProfiles);

                        break;
                    }
                    else
                    {
                        Console.WriteLine("Некорректный ввод, попробуйте еще раз");
                    }
                }
                else
                {
                    Console.WriteLine("Некорректный ввод, попробуйте еще раз");
                }
            }
        }

        public int ChooseLevel(PlayerProfile player)
        {
            while (true)
            {
                if (player.MaxLevel == 1)
                {
                    Console.WriteLine("Доступные уровни: 1");
                    Console.WriteLine("Введите уровень (1)");
                }
                else
                {
                    Console.WriteLine($"Доступные уровни: 1 - {player.MaxLevel}");
                    Console.WriteLine($"Введите уровень (1, {player.MaxLevel})");
                }

                string ans = Console.ReadLine();
                if (int.TryParse(ans, out int choice))
                {
                    if (choice >= 1 && choice <= player.MaxLevel)
                    {
                        return choice;
                    }
                    else
                    {
                        Console.WriteLine("Некорректный ввод, попробуйте еще раз");
                    }
                }
            }
        }
    }
}
