# DiscordStatusPlugin v2 — Installation

## Structure des fichiers

```
DiscordStatusPlugin/
├── Plugin.cs
├── Config.cs
├── EventHandlers.cs
├── DiscordStatusPlugin.csproj
├── Models/
│   ├── PlayerStats.cs
│   └── CacheData.cs
└── Services/
    ├── DiscordBotService.cs
    ├── EmbedFactory.cs
    ├── JsonStorage.cs
    └── StatsService.cs
```

---

## Compilation

```bash
cd DiscordStatusPlugin/
dotnet restore
dotnet build --configuration Release
# DLL produite : bin/Release/net48/DiscordStatusPlugin.dll
```

Si les DLLs EXILED sont manquantes, remplacez dans le .csproj :
```xml
<PackageReference Include="EXILED" Version="8.*" ExcludeAssets="runtime" />
```
Par des références locales pointant vers :
- Windows : `%AppData%/EXILED/Plugins/dependencies/`
- Linux   : `~/.config/EXILED/Plugins/dependencies/`

---

## Installation

1. Copier `DiscordStatusPlugin.dll` dans :
   - Windows : `%AppData%/EXILED/Plugins/`
   - Linux   : `~/.config/EXILED/Plugins/`

2. Copier les DLLs Discord.Net depuis `bin/Release/net48/` vers le dossier `dependencies/` :
   - `Discord.Net.Core.dll`
   - `Discord.Net.Rest.dll`
   - `Discord.Net.WebSocket.dll`
   - `Newtonsoft.Json.dll`

---

## Configuration

Fichier auto-généré au premier démarrage :
- Windows : `%AppData%/EXILED/Configs/discord_status.yml`
- Linux   : `~/.config/EXILED/Configs/discord_status.yml`

```yaml
discord_status:
  is_enabled: true
  debug: false

  # Bot
  bot_token: "VOTRE_TOKEN_ICI"

  # Channels (0 = desactive)
  status_channel_id: 0      # Embed statut permanent
  log_channel_id: 0         # Logs events en live
  stats_channel_id: 0       # Leaderboard permanent

  # Serveur
  server_name_override: ""
  server_address: "play.monserveur.fr:7777"

  # Intervalles
  status_update_interval: 30    # secondes
  stats_update_interval: 120    # secondes

  # Comportement
  leaderboard_size: 10
  log_kills: true
  log_arrests: true
  log_escapes: true
  log_rounds: true
```

---

## Donnees persistees

Dossier : `~/.config/EXILED/DiscordStatus/`
- `stats.json`  — statistiques des joueurs (kills, morts, evasions)
- `cache.json`  — IDs des messages embeds pour eviter les doublons au restart

---

## Slash commands

Les commandes sont enregistrees globalement au demarrage du bot.
**Delai Discord : jusqu'a 1h** pour qu'elles apparaissent dans tous les serveurs.

| Commande | Description |
|----------|-------------|
| `/status` | Statut actuel du serveur (ephemere) |
| `/players` | Liste des joueurs connectes (ephemere) |
| `/leaderboard` | Classement kills + evasions (visible) |

---

## Creer un bot Discord

1. https://discord.com/developers/applications → New Application
2. Onglet Bot → Add Bot → copier le Token
3. Onglet OAuth2 → URL Generator :
   - Scopes : `bot`, `applications.commands`
   - Permissions : `Send Messages`, `Read Message History`, `Embed Links`, `View Channel`
4. Inviter le bot avec l'URL generee
5. Activer le Mode Developpeur Discord → clic droit sur un salon → Copier l'ID
