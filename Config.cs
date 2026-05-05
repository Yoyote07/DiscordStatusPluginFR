using Exiled.API.Interfaces;
using System.ComponentModel;

namespace DiscordStatusPlugin
{
    public sealed class Config : IConfig
    {
        [Description("Activer ou desactiver le plugin.")]
        public bool IsEnabled { get; set; } = true;

        [Description("Activer les logs de debug.")]
        public bool Debug { get; set; } = false;

        // ── Bot ──────────────────────────────────────────────────────────────────

        [Description("Token du bot Discord. OBLIGATOIRE.")]
        public string BotToken { get; set; } = "VOTRE_TOKEN_ICI";

        // ── Channels ─────────────────────────────────────────────────────────────

        [Description("ID du salon pour l'embed de statut serveur.")]
        public ulong StatusChannelId { get; set; } = 0;

        [Description("ID du salon pour les logs d'events en live. 0 = desactive.")]
        public ulong LogChannelId { get; set; } = 0;

        [Description("ID du salon pour le leaderboard. 0 = desactive.")]
        public ulong StatsChannelId { get; set; } = 0;

        // ── Serveur ──────────────────────────────────────────────────────────────

        [Description("Nom affiche dans les embeds. Vide = nom EXILED automatique.")]
        public string ServerNameOverride { get; set; } = "";

        [Description("IP affichee dans l'embed de statut (ex: play.monserveur.fr:7777).")]
        public string ServerAddress { get; set; } = "non configuree";

        // ── Intervalles ───────────────────────────────────────────────────────────

        [Description("Intervalle de mise a jour de l'embed statut en secondes (min 15).")]
        public int StatusUpdateInterval { get; set; } = 30;

        [Description("Intervalle de mise a jour du leaderboard en secondes (min 60).")]
        public int StatsUpdateInterval { get; set; } = 120;

        // ── Comportement ─────────────────────────────────────────────────────────

        [Description("Nombre de joueurs affiches dans le leaderboard.")]
        public int LeaderboardSize { get; set; } = 10;

        [Description("Loguer les kills dans le channel de logs.")]
        public bool LogKills { get; set; } = true;

        [Description("Loguer les arrests (arrestations) dans le channel de logs.")]
        public bool LogArrests { get; set; } = true;

        [Description("Loguer les escapes (evasions) dans le channel de logs.")]
        public bool LogEscapes { get; set; } = true;

        [Description("Loguer les debuts et fins de round.")]
        public bool LogRounds { get; set; } = true;
    }
}
