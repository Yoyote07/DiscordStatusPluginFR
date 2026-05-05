using DiscordStatusPlugin.Services;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using System;

namespace DiscordStatusPlugin
{
    /// <summary>
    /// Handlers des events EXILED.
    /// Chaque handler :
    ///   1. Met a jour les stats (StatsService)
    ///   2. Envoie le log Discord correspondant (DiscordBotService)
    ///   3. Rafraichit l'embed statut si necessaire
    /// Tout est fire-and-forget : on ne bloque jamais le thread EXILED.
    /// </summary>
    internal sealed class EventHandlers
    {
        private readonly DiscordBotService _bot;
        private readonly StatsService      _stats;

        private DateTime _roundStartTime = DateTime.UtcNow;

        public EventHandlers(DiscordBotService bot, StatsService stats)
        {
            _bot   = bot;
            _stats = stats;
        }

        // ── Abonnement ────────────────────────────────────────────────────────────

        public void Subscribe()
        {
            Exiled.Events.Handlers.Player.Verified  += OnPlayerVerified;
            Exiled.Events.Handlers.Player.Left       += OnPlayerLeft;
            Exiled.Events.Handlers.Player.Dying      += OnPlayerDying;
            Exiled.Events.Handlers.Player.Escaping   += OnPlayerEscaping;
            Exiled.Events.Handlers.Player.Handcuffing += OnHandcuffing;

            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
            Exiled.Events.Handlers.Server.RoundEnded   += OnRoundEnded;
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaiting;
        }

        public void Unsubscribe()
        {
            Exiled.Events.Handlers.Player.Verified  -= OnPlayerVerified;
            Exiled.Events.Handlers.Player.Left       -= OnPlayerLeft;
            Exiled.Events.Handlers.Player.Dying      -= OnPlayerDying;
            Exiled.Events.Handlers.Player.Escaping   -= OnPlayerEscaping;
            Exiled.Events.Handlers.Player.Handcuffing -= OnHandcuffing;

            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
            Exiled.Events.Handlers.Server.RoundEnded   -= OnRoundEnded;
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaiting;
        }

        // ── Handlers joueurs ──────────────────────────────────────────────────────

        private void OnPlayerVerified(VerifiedEventArgs ev)
        {
            _ = _bot.UpdateStatusEmbedAsync();
        }

        private void OnPlayerLeft(LeftEventArgs ev)
        {
            _ = _bot.UpdateStatusEmbedAsync();
            _stats.Save(); // Sauvegarde preventive au depart d'un joueur
        }

        private void OnPlayerDying(DyingEventArgs ev)
        {
            if (!ev.IsAllowed) return;

            // Mort
            _stats.RecordDeath(ev.Player);

            // Kill (si un attaquant distinct existe et n'est pas lui-meme)
            if (ev.Attacker != null && ev.Attacker != ev.Player)
            {
                _stats.RecordKill(ev.Attacker);
                _ = _bot.SendKillLogAsync(
                    ev.Attacker,
                    ev.Player,
                    ev.DamageHandler?.Type.ToString() ?? "Inconnu");
            }
        }

        private void OnPlayerEscaping(EscapingEventArgs ev)
        {
            if (!ev.IsAllowed) return;

            _stats.RecordEscape(ev.Player);
            _ = _bot.SendEscapeLogAsync(ev.Player, ev.NewRole.ToString());
            _ = _bot.UpdateStatusEmbedAsync();
        }

        private void OnHandcuffing(HandcuffingEventArgs ev)
        {
            if (!ev.IsAllowed) return;
            _ = _bot.SendArrestLogAsync(ev.Target, ev.Player);
        }

        // ── Handlers serveur ──────────────────────────────────────────────────────

        private void OnRoundStarted()
        {
            _roundStartTime = DateTime.UtcNow;
            _ = _bot.SendRoundStartLogAsync(
                Exiled.API.Features.Player.List.Count,
                GetCurrentMap());
            _ = _bot.UpdateStatusEmbedAsync();
        }

        private void OnRoundEnded(RoundEndedEventArgs ev)
        {
            _stats.RecordRoundPlayed();
            _stats.Save();

            TimeSpan duration = DateTime.UtcNow - _roundStartTime;
            _ = _bot.SendRoundEndLogAsync(
                ev.LeadingTeam,
                Exiled.API.Features.Player.List.Count,
                duration);
            _ = _bot.UpdateStatusEmbedAsync();
        }

        private void OnWaiting()
        {
            _ = _bot.UpdateStatusEmbedAsync();
        }

        // ── Helper ────────────────────────────────────────────────────────────────

        private static string? GetCurrentMap()
        {
            try { return GameCore.ConfigFile.ServerConfig?.GetString("level_name", null); }
            catch { return null; }
        }
    }
}
