# Watch Dog

Watch Dog is a recovery plugin for **Skua** and **VibeSkua**. It helps accounts recover from stuck logins, disconnects, stalled scripts, repeated quest errors, and rooms that fail to load. After reconnecting, it can resume the script that was running.

**Latest stable release · v1.0.6**

[Download WatchDog.dll](https://github.com/Aeoniian/Watch-Dog/releases/download/v1.0.6/WatchDog.dll) · [Release notes and checksum](https://github.com/Aeoniian/Watch-Dog/releases/tag/v1.0.6) · [Changelog](CHANGELOG.md)

## What’s new in v1.0.6

- Your own successful damage to monsters counts as script progress. Other players’ hits, healing, and failed attacks leave the stall timer alone.
- Paused scripts get a fresh stall timer when resumed. If the client’s built-in script watchdog is active, it handles stall recovery.
- Recovery waits while the client is already relogging. Watch Dog runs one recovery at a time.
- Empty-room recovery tracks attempts per room and checks again before moving the character.

## Install or update

1. Close Skua or VibeSkua.
2. Download `WatchDog.dll` and place it in the appropriate folder. Replace the old DLL if you already have the plugin.
   - **Skua** `%APPDATA%\Skua\plugins`
   - **VibeSkua** `%APPDATA%\VibeSkua\plugins`
3. Restart the client. Open **Plugins → View Plugins → Watch Dog → Options** to configure recovery.

The same DLL supports **Skua 1.4.5 or newer** and **VibeSkua 2.x**. **VibeSkuffle already includes its own Watch Dog.** The standalone plugin stays inactive when loaded inside VibeSkuffle.

## What Watch Dog does

### Login and connection recovery

| When this happens | What Watch Dog does |
|---|---|
| Login stalls on authentication, server connection, or character loading | Resets the login screen and retries after 20 seconds, or 60 seconds when VibeSkua’s Auto Relogin is active. It avoids the stalled server for 3 minutes. Retries slow to once a minute after six stalls and once every 10 minutes after twelve. |
| An account gets kicked or sits logged out | Tries to log back in after 3 minutes. By default this applies to accounts that had a script running. Watch Dog respects manual logout and server changes it detects. |
| “Communication with server has been lost” stays on screen | Tries to reconnect after 1 minute, or 2 minutes when VibeSkua’s Auto Relogin is active. |
| The account reconnects | Prefers the previous server when available. It can restart the previous script with saved options and verify that it runs, with up to three attempts. With no script to restart, it can return to the previous room so ButlerV5 followers can find it again. |

### Script, quest, and room recovery

- **Stalled scripts.** Relogs after 15 minutes without progress by default, with at most one stall relog every 20 minutes. Kills, drops, quest progress, gold, movement, and your own successful damage to monsters count as progress.
- **Repeated “Missing Quest Progress” errors.** Relogs when the error occurs five times in two minutes or the same quest is refused ten times while a script is running.
- **Repeated “One Time Quest Only” errors.** Relogs after eight responses in one minute. If the error returns, the standalone plugin can relog again.
- **Empty or partially loaded rooms.** When a script is running and the character is unloaded or the map has no monsters, Watch Dog checks again after the configured wait of 90 seconds by default. It tries up to two jumps to the current cell. A third attempt rejoins the room if the character is still unloaded.

### Rescue Allies

Open **Plugins → Rescue Allies** to see live status for participating accounts on the same PC. From the **Accounts** tab, you can request help for an account currently in game or change its helper eligibility. The shared rescue switch is off by default, and each account keeps its own helper preference.

- **Request help automatically.** A scripted account can ask after 10 deaths or 15 minutes from the first death by default. The timer requires repeated deaths without a kill. The request can stay active through death and respawn while the account remains on the same map.
- **Send eligible helpers.** Accounts on the same PC and server can join the requester’s room and cell. Idle accounts can help, and manual Auto Attack or Hunt is left alone. Helpers can use their configured CoreBots Boss class, skill mode, and gear. A helper that dies returns to the requester’s current cell after respawning while the call is still active.
- **Restore helpers when the call ends.** Watch Dog stops the helper’s attack, clears its target, and requests combat exit before restoring the previous location, equipment, skill setup, borrowed quest progress, and script state. Hosts with pause support can resume the same script run. Older hosts can restart a previously running script. Manual stop, script changes, logout, and account or server changes take priority.
- **Tune when helpers stop and can return.** The default helper limit is 5 deaths without a kill. The default hold limit is 30 minutes without a kill or requester death. The optional cooldown before helping the same account again defaults to 10 minutes. Shared settings apply immediately across participating clients.

The rescue window includes **Accounts**, **Rescue Allies**, **Rescue Settings**, and **Watch Dog Log**. On hosts without tabbed controls, Watch Dog uses the available native options dialogs. Rescue preferences are saved to `%APPDATA%\Skua\WatchDog\rescue-settings.json`.

### Activity log and client recovery

The **Watch Dog Log** shows recent activity and refreshes while open. You can start, stop, or clear logging and select and copy the log text. The standalone plugin runs inside Skua or VibeSkua and depends on the client staying responsive. VibeSkuffle’s built-in Watch Dog also handles client-level recovery.

## Settings

**Plugins → View Plugins → Watch Dog → Options** for ordinary recovery settings, saved per client folder.
Rescue controls are under **Plugins → Rescue Allies** and share their own settings across updated clients.

| Option | Default | Details |
|---|---|---|
| Enable Watch Dog | on | Everything on or off. |
| Fix stuck logins | on | Waits 20 seconds, or 60 seconds with VibeSkua Auto Relogin active. |
| Log back in after 3 minutes logged out | on | |
| ...only when a script was running | on | Turn off to always stay logged in. |
| Fix "Communication with server has been lost" | on | |
| Relog a script that does nothing (minutes, 0 = off) | 15 | |
| Fix a room that never loaded (seconds, 0 = off) | 90 | Tracks recovery attempts per room. |
| Relog on "Missing Quest Progress" spam | on | |
| Relog on "One Time Quest Only" spam | on | |
| Start the script again after a relog | on | |
| Go back to the same room after a relog | on | |
| Rescue Allies - all accounts | off | Plugins → Rescue Allies; shared live. |
| Allow selected account to rescue others | on | Accounts tab; saved per account. Excluded accounts can still receive help. |
| Rescue delay (minutes) | 15 | Rescue Settings tab; shared, range 1–120. |
| Deaths before requesting rescue | 10 | Rescue Settings tab; shared, range 1–100. |
| Helper deaths without a kill | 5 | Rescue Settings tab; shared, range 1–100; changes apply to active rescues. |
| Enable helper cooldown | on | Rescue Settings tab; shared live setting. |
| Cooldown between helping the same account (minutes) | 10 | Shared, range 1–30. The field appears when cooldown is enabled. |
| Rescue hold limit (minutes, 0 = unlimited) | 30 | Shared, range 0–240. |
| Use Boss class and gear | on | Uses the configured CoreBots Boss setup during rescue. |

When logging is on, activity is written to `watchdog.log` in `plugins\WatchDog` (time and account name, never
passwords). Logging starts on by default. Watch Dog keeps the account's login in memory only (never on disk), to fill in the login screen again.

---

## Building

Needs git and the .NET 10 SDK.

```
build.ps1        (Windows)
./build.sh       (Linux / macOS)
```

The output is `src/bin/Release/net10.0-windows/WatchDog.dll`. Watch Dog is compiled against Skua 1.4.5's interface
assemblies. The same DLL supports both Skua and VibeSkua.
Those assemblies aren't stored here: the build script downloads Skua at a fixed commit into `.deps` and builds them.

---

## Credits and license

- **[Skua](https://github.com/auqw/skua)** by the auqw team and contributors: SharpTheNightmare (Purple), d3lfs
  (slypy), wtffidy (Tato), BrenoHenrike, l0newolf12, blackarrow123, LordExelot, robmart and Lucas Correa.
- **[VibeSkua](https://github.com/NinjaXz/VibeSkua)** by NinjaXz, with wtffidy (Tato) and ArrowDev (BlackArrow).
- **ButlerV5** by l0newolf12 (lonewolf_12).
- Rescue Allies and the recovery logic come from [VibeSkuffle](https://github.com/Aeoniian/VibeSkuffle).
- Watch Dog itself is MIT licensed (see [LICENSE](LICENSE)).

Not affiliated with Artix Entertainment, Skua or VibeSkua. **Using bots breaks AQW's Terms of Service and can get
accounts banned. Use at your own risk.**
