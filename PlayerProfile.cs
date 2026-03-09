using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace уровни_дз
{
    internal class PlayerProfile
    {
        private string playerName;

        private int maxLevel;

        private int score;

        public string PlayerName
        {
            get { return playerName; }

            set { playerName = value; }
        }

        public int MaxLevel
        {
            get { return maxLevel; }

            set { maxLevel = value; }
        }

        public int Score
        {
            get { return score; }

            set { score = value; }
        }

        public PlayerProfile()
        {
        }


    }
}
