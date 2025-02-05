using Zyklus.Managers;
using Zyklus.Player;

namespace MorePlayers.Utility
{
    public static class Players
    {
        public static int GetActivePlayers()
        {
            var active_players = 0;
            for (int player_index = 0; player_index < PlayerManager.sSingleton.pTotalPlayerCount; player_index++)
            {
                active_players |= (int)GetPlayerNumber(player_index);
            }
            return active_players;
        }

        public static PlayerNumber GetPlayerNumber(int player_index)
        {
            return player_index.ToPlayerNumber();
        }
    }
}
