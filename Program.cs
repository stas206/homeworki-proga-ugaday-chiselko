using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace уровни_дз
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя игрока:");

            string name = Console.ReadLine();


            List<PlayerProfile> playerProfiles = new List<PlayerProfile>();

            PlayersFileManager playersFileManager = new PlayersFileManager();

            playersFileManager.ReadFilePlayers(playerProfiles);

            PlayerProfile player = playersFileManager.CheckPlayer(playerProfiles, name);


            GuessNumber game = new GuessNumber();

            game.Start(player, playerProfiles);
        }
    }
}
