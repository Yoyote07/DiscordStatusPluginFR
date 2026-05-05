using DiscordStatusPlugin.Services;
using Exiled.API.Features;
using System;
using System.IO;

namespace DiscordStatusPlugin
{
    public sealed class Plugin : Plugin<Config>
    {
        // ── Metadonnees ───────────────────────────────────────────────────────────

        public override string  Name       => "DiscordStatusPlugin";
        public override string  Author     => "Yoyote";
        public override string  Prefix     => "discord_status";
        public override Version Version    => new Version(2, 0, 0);
        public override Version RequiredExiledVersion => new Version(8, 0, 0);

        public static Plugin Instance { get; private set; } = null!;

        // ── Services ──────────────────────────────────────────────────────────────

        internal DiscordBotService? Bot   { get; private set; }
        internal StatsService?      Stats { get; private set; }
        private  EventHandlers?     _handlers;

        /// <summary>
        /// Dossier de donnees du plugin (stats JSON, cache).
        /// Ex Linux : ~/.config/EXILED/DiscordStatus/
        /// </summary>
        private static string DataDirectory => Path.Combine(Paths.Configs, "DiscordStatus");

        // ── Cycle de vie EXILED ───────────────────────────────────────────────────

        public override void OnEnabled()
        {
            Instance = this;

            Log.Info($"[DiscordStatus] ── Demarrage v{Version} ──────────────────");

            // Creation du dossier de donnees
            if (!Directory.Exists(DataDirectory))
                Directory.CreateDirectory(DataDirectory);

            // Instanciation des services dans le bon ordre
            Stats    = new StatsService(DataDirectory);
            Bot      = new DiscordBotService(Config, Stats, DataDirectory);
            _handlers = new EventHandlers(Bot, Stats);

            // Abonnement aux events EXILED
            _handlers.Subscribe();

            // Demarrage du bot (async fire-and-forget securise)
            _ = StartBotSafeAsync();

            base.OnEnabled();
            Log.Info("[DiscordStatus] Plugin active. En attente de connexion Discord...");
        }

        public override void OnDisabled()
        {
            Log.Info("[DiscordStatus] Arret du plugin...");

            _handlers?.Unsubscribe();

            if (Bot != null)
            {
                try   { Bot.StopAsync().Wait(TimeSpan.FromSeconds(8)); }
                catch { /* Timeout acceptable */ }
                Bot.Dispose();
                Bot = null;
            }

            Stats   = null;
            _handlers = null;
            Instance  = null!;

            base.OnDisabled();
            Log.Info("[DiscordStatus] Plugin desactive.");
        }

        // ── Helper ────────────────────────────────────────────────────────────────

        private async System.Threading.Tasks.Task StartBotSafeAsync()
        {
            try
            {
                await Bot!.StartAsync();
            }
            catch (Exception ex)
            {
                Log.Error($"[DiscordStatus] Erreur fatale au demarrage du bot : {ex.Message}");
            }
        }
    }
}
