using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace уровни_дз
{
    internal class PlayersFileManager
    {
        public void ReadFilePlayers(List<PlayerProfile> playerProfiles)
        {
            string path = @"C:\Users\user\source\repos\уровни_дз\уровни_дз\players.txt";

            if (!File.Exists(path))
            {
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(path);

                PlayerProfile currentPlayer = null;

                foreach (string line in lines)
                {
                    if (line.Trim() == "---")
                    {
                        if (currentPlayer != null)
                        {
                            playerProfiles.Add(currentPlayer);

                            currentPlayer = null;
                        }

                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split(':');

                    if (parts.Length < 2)
                    {
                        continue;
                    }

                    string label = parts[0].Trim();
                    string value = parts[1].Trim();

                    if (label == "PlayerName")
                    {
                        currentPlayer = new PlayerProfile();

                        currentPlayer.PlayerName = value;
                    }
                    else if (currentPlayer != null)
                    {
                        if (label == "MaxLevel")
                        {
                            if (int.TryParse(value, out int level))
                            {
                                currentPlayer.MaxLevel = level;
                            }
                        }
                        else if (label == "Score")
                        {
                            if (int.TryParse(value, out int score))
                            {
                                currentPlayer.Score = score;
                            }
                        }
                    }
                }
                if (currentPlayer != null)
                {
                    playerProfiles.Add(currentPlayer);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
            }
        }

        public void SaveFilePlayers(List<PlayerProfile> playerProfiles)
        {
            string path = @"C:\Users\user\source\repos\уровни_дз\уровни_дз\players.txt";

            List<string> allLines = new List<string>();

            for (int i = 0; i < playerProfiles.Count; i++)
            {
                allLines.Add("PlayerName: " + playerProfiles[i].PlayerName);
                allLines.Add("MaxLevel: " + playerProfiles[i].MaxLevel.ToString());
                allLines.Add("Score: " + playerProfiles[i].Score.ToString());

                if (i < playerProfiles.Count - 1)
                {
                    allLines.Add("---");
                }
            }

            File.WriteAllLines(path, allLines);
        }


        public PlayerProfile CheckPlayer(List<PlayerProfile> playerProfiles, string name)
        {
            for (int i = 0; i < playerProfiles.Count; i++)
            {
                if (playerProfiles[i].PlayerName == name)
                {
                    return playerProfiles[i];
                }
            }

            PlayerProfile newPlayer = new PlayerProfile()
            {
                PlayerName = name,
                MaxLevel = 1,
                Score = 0
            };

            playerProfiles.Add(newPlayer);

            SaveFilePlayers(playerProfiles);

            return playerProfiles[playerProfiles.Count - 1];
        }
    }
}

