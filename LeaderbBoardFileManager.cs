using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace уровни_дз
{
    internal class LeaderbBoardFileManager
    {

        public void ReadFileLeaderBord(List<PlayerProfile> leaderboard)
        {
            string path = @"C:\Users\user\source\repos\уровни_дз\уровни_дз\leaderboard.txt";

            if (!File.Exists(path))
            {
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(path);

                PlayerProfile currentEntry = null;

                foreach (string line in lines)
                {
                    if (line.Trim() == "---")
                    {
                        if (currentEntry != null)
                        {
                            leaderboard.Add(currentEntry);

                            currentEntry = null;
                        }
                        continue;
                    }

                    if (string.IsNullOrEmpty(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split(',');
                    
                    foreach (string part in parts)
                    {
                        string[] strings = part.Split(':');

                        if (strings.Length < 2)
                        {
                            continue;
                        }

                        string label = strings[0].Trim();
                        string value = strings[1].Trim();

                        if (label == "PlayerName")
                        {
                            currentEntry = new PlayerProfile();
                            currentEntry.PlayerName = value;
                        }
                        else if (currentEntry != null)
                        {
                            if (label == "Level")
                            {
                                if (int.TryParse(value, out int level))
                                {
                                    currentEntry.MaxLevel = level;
                                }
                            }
                            else if (label == "Score")
                            {
                                if (int.TryParse(value, out int score))
                                {
                                    currentEntry.Score = score;
                                }
                            }
                        }
                    }
                }
                if (currentEntry != null)
                {
                    leaderboard.Add(currentEntry);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении таблицы лидеров: {ex.Message}");
            }

        }

        public void SaveFileLeaderboard(List<PlayerProfile> leaderboard)
        {
            string path = @"C:\Users\user\source\repos\уровни_дз\уровни_дз\leaderboard.txt";

            List<string> allLines = new List<string>();

            List<PlayerProfile> sortedLeaderboard = new List<PlayerProfile>();

            for (int i = 0; i < leaderboard.Count; i++)
            {
                sortedLeaderboard.Add(leaderboard[i]);
            }

            sortedLeaderboard.Sort(CompareResults);

            for (int i = 0; i < sortedLeaderboard.Count; i++)
            {
                allLines.Add($"{sortedLeaderboard[i].PlayerName} | {sortedLeaderboard[i].MaxLevel} | {sortedLeaderboard[i].Score}");

                if (i < sortedLeaderboard.Count - 1)
                {
                    allLines.Add("---");
                }
            }

            File.WriteAllLines(path, allLines);
        }

        public int CompareResults(PlayerProfile first, PlayerProfile second)
        {
            if (first.MaxLevel > second.MaxLevel) return -1;
            if (first.MaxLevel < second.MaxLevel) return 1;

            if (first.Score > second.Score) return -1;
            if (first.Score < second.Score) return 1;

            return 0;
        }


        public void UpdateLeaderboard(List<PlayerProfile> leaderboard, PlayerProfile player) 
        {
            PlayerProfile existingEntry = null;

            for (int i = 0; i < leaderboard.Count; i++)
            {
                if (player.PlayerName == leaderboard[i].PlayerName)
                {
                    existingEntry = leaderboard[i];
                    break;
                }
            }

            if (existingEntry != null)
            {
                if (player.Score > existingEntry.Score)
                {
                    existingEntry.Score = player.Score;
                    existingEntry.MaxLevel = player.MaxLevel;
                }
            }
            else
            {
                PlayerProfile newPlayer = new PlayerProfile()
                {
                    PlayerName = player.PlayerName,
                    Score = player.Score,
                    MaxLevel = player.MaxLevel,
                };
                leaderboard.Add(newPlayer);
            }

            leaderboard.Sort(CompareResults);

            SaveFileLeaderboard(leaderboard);
        }


        public void DisplayLeaderboard(List<PlayerProfile> leaderboard)
        {
            string path = @"C:\Users\user\source\repos\уровни_дз\уровни_дз\leaderboard.txt";
            Console.WriteLine("Уровень сложности задания: 3\n");
            Console.WriteLine("=== Таблица лидеров ===");

            if (leaderboard.Count == 0)
            {
                Console.WriteLine("Нет данных");
            }
            else
            {
                List<PlayerProfile> sortedLeaderboard = new List<PlayerProfile>();

                for (int i = 0; i < leaderboard.Count; i++)
                {
                    sortedLeaderboard.Add(leaderboard[i]);
                }
                sortedLeaderboard.Sort(CompareResults);

                for (int i = 0;i < sortedLeaderboard.Count; i++)
                {
                    Console.WriteLine($"{sortedLeaderboard[i].PlayerName}   |   {sortedLeaderboard[i].MaxLevel}   |   {sortedLeaderboard[i].Score}");
                }
            }
        }
    }
}
