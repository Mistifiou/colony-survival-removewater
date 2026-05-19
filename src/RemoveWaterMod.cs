using System.Collections.Generic;
using System.Diagnostics;
using Pipliz;
using BlockTypes;

namespace RemoveWater
{
    // Classe utilitaire statique pure : pas de callback, juste un namespace logique pour RemoveImmediate.
    [ModLoader.ModManager]
    public static class RemoveWaterMod
    {
        /// <summary>
        /// Supprime synchronement tous les blocs d'eau de la liste en 2 passes max.
        /// Passe 1 : toutes les positions.
        /// Passe 2 : uniquement celles dont le chunk n'etait pas pret (ChunkNotReady).
        /// Les echecs residuels de la passe 2 sont comptabilises dans 'failed'.
        /// </summary>
        public static (int removed, int failed, long elapsedMs) RemoveImmediate(
            Players.Player player,
            IReadOnlyCollection<Vector3Int> positions)
        {
            var sw = Stopwatch.StartNew();

            int removed = 0;
            int failed  = 0;
            var retry   = new List<Vector3Int>();

            ushort air = BuiltinBlocks.Indices.air;
            var origin = new BlockChangeRequestOrigin(player);

            // Passe 1 : tentative sur toutes les positions.
            foreach (var pos in positions)
            {
                var result = ServerManager.TryChangeBlock(pos, air, origin);
                if (result == EServerChangeBlockResult.Success)
                    removed++;
                else if (result == EServerChangeBlockResult.ChunkNotReady)
                    retry.Add(pos);
                else
                    failed++; // CancelledByCallback ou autre — on ne relance pas.
            }

            // Passe 2 : relance unique sur les chunks pas encore prets.
            foreach (var pos in retry)
            {
                var result = ServerManager.TryChangeBlock(pos, air, origin);
                if (result == EServerChangeBlockResult.Success)
                    removed++;
                else
                    failed++; // ChunkNotReady persistant ou autre echec.
            }

            sw.Stop();
            return (removed, failed, sw.ElapsedMilliseconds);
        }
    }
}
