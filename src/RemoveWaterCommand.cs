using System.Collections.Generic;
using Chatting;
using Pipliz;
using BlockEntities.Implementations;

namespace RemoveWater
{
    [ChatCommandAutoLoader]
    public class RemoveWaterCommand : IChatCommand
    {
        private const int MAX_POSITIONS_HARDCAP = 250_000;

        public bool TryDoCommand(Players.Player player, string chat, List<string> splits)
        {
            if (!chat.Trim().ToLowerInvariant().StartsWith("//removewater"))
                return false;

            // Returning true from here on tells the dispatcher we own this command.
            // In 0.9.0, player == null already covers the server console case.
            if (player == null)
                return true;

            Colony colony = player.ActiveColony;
            if (colony == null)
            {
                Chat.Send(player, "<color=orange>Pas de colonie active.</color>");
                return true;
            }

            int r = ServerManager.ServerSettings.Colony.ExclusiveRadius;
            var positions = new HashSet<Vector3Int>();
            ushort waterIndex = BlockTypes.BuiltinBlocks.Indices.water;

            // colony.Banners est un StructList Pipliz (pas IEnumerable), on itere par index.
            var banners = colony.Banners;
            for (int i = 0; i < banners.Count; i++)
            {
                BannerTracker.Banner banner = banners.GetAt(i);
                Vector3Int center = banner.Position;

                for (int dx = -r; dx <= r; dx++)
                for (int dy = -r; dy <= r; dy++)
                for (int dz = -r; dz <= r; dz++)
                {
                    Vector3Int pos = new Vector3Int(center.x + dx, center.y + dy, center.z + dz);
                    if (World.TryGetTypeAt(pos, out ushort t) && t == waterIndex)
                        positions.Add(pos);
                }
            }

            if (positions.Count == 0)
            {
                Chat.Send(player, "<color=green>Aucune eau trouvee dans la zone de la colonie.</color>");
                return true;
            }

            if (positions.Count > MAX_POSITIONS_HARDCAP)
            {
                Chat.Send(player, $"<color=orange>Trop de blocs a traiter ({positions.Count}). Operation annulee.</color>");
                return true;
            }

            // Note : ce message est envoye avant la suppression, mais sur le main thread tout est synchrone.
            // En pratique il n'est probablement pas visible avant la fin du tick — on le garde pour coherence.
            Chat.Send(player, $"<color=yellow>Suppression de {positions.Count} blocs d'eau...</color>");

            var (removed, failed, elapsedMs) = RemoveWaterMod.RemoveImmediate(player, positions);

            if (failed == 0)
                Chat.Send(player, $"<color=green>{removed} blocs d'eau supprimes en {elapsedMs} ms.</color>");
            else
                Chat.Send(player, $"<color=orange>{removed} blocs supprimes, {failed} echecs ({elapsedMs} ms).</color>");

            return true;
        }
    }
}
