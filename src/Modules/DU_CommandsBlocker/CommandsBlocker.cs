
using System.Text.RegularExpressions;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Utils;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;
using Newtonsoft.Json;

namespace CommandsBlocker
{
    public partial class CommandsBlocker : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Commands Blocker";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.2";

        public class commandData
        {
            public required List<string> Roles { get; set; }
            public required string NoPermisionText { get; set; }
        }
        public Dictionary<string, commandData> commandsList = new();
        public Dictionary<int, List<ulong>> playerRoles = new();
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config)
        {
            Config = config;
        }

        public override void Load(bool hotReload)
        {
            AddCommandListener("say", OnPlayerSay, HookMode.Pre);
            AddCommandListener("say_team", OnPlayerSay, HookMode.Pre);
        }
        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
            RemoveCommandListener("say", OnPlayerSay, HookMode.Pre);
            RemoveCommandListener("say_team", OnPlayerSay, HookMode.Pre);
        }

        public void LoadBlockedCommands()
        {
            commandsList.Clear();

            string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_CommandsBlocker/DU_CommandsBlocker.json";
            if (File.Exists(filePath))
            {
                try
                {
                    var jsonData = File.ReadAllText(filePath);
                    dynamic deserializedJson = JsonConvert.DeserializeObject(jsonData)!;

                    var commands = deserializedJson["Blocked Commands"].ToObject<Dictionary<string, commandData>>();
                    if (commands != null)
                    {
                        commandsList = commands;
                        foreach (var cmd in commandsList)
                        {
                            AdminManager.SetCommandOverideState($"css_{cmd.Key}", true);
                            AdminManager.AddPermissionOverride($"css_{cmd.Key}", $"@du/cmdsblocker/{cmd.Key}");
                            AddCommandListener($"css_{cmd.Key}", OnPlayerSay_Console);
                        }
                    }

                    if (DiscordUtilities != null && DiscordUtilities.Debug())
                    {
                        DiscordUtilities.SendConsoleMessage($"A total of '{commandsList.Count()} Blocked Commands' have been loaded", MessageType.Debug);
                    }
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while loading the Blocked Commands configuration: '{ex.Message}'", MessageType.Error);
                    throw new Exception($"An error occurred while loading the Blocked Commands configuration: {ex.Message}");
                }
            }
        }

        public HookResult OnPlayerSay_Console(CCSPlayerController? player, CommandInfo info)
        {
            if (player == null || !player.IsValid || DiscordUtilities == null)
                return HookResult.Continue;

            var cmd = Regex.Replace(info.GetArg(0), "css_", "", RegexOptions.IgnoreCase);
            if (commandsList.TryGetValue(cmd, out var data))
            {
                var CommandRoles = data.Roles;
                if (!playerRoles.TryGetValue(player.Slot, out var roles))
                {
                    var message = ReplaceColors(Config.NotLinkedMessage);
                    player.PrintToChat(message);
                    return HookResult.Stop;
                }
                if (CommandRoles.Count > 0)
                {
                    bool requiredRole = roles.Any(item => CommandRoles.Contains(item.ToString()));
                    if (requiredRole)
                        return HookResult.Continue;
                    else
                    {
                        var message = data.NoPermisionText;
                        if (!string.IsNullOrEmpty(message))
                        {
                            message = ReplaceColors(message);
                            player.PrintToChat(message);
                        }
                        return HookResult.Stop;
                    }
                }
            }
            return HookResult.Stop;
        }

        private HookResult OnPlayerSay(CCSPlayerController? player, CommandInfo info)
        {
            if (player == null || !player.IsValid || DiscordUtilities == null)
                return HookResult.Continue;

            string msg = info.GetArg(1);
            if (msg.StartsWith('!') || msg.StartsWith('/'))
            {
                string cmd = msg.Substring(1);
                string[] cmds = cmd.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (cmds.Length > 0 && commandsList.TryGetValue(cmds[0], out var data))
                {
                    var CommandRoles = data.Roles;
                    if (!playerRoles.TryGetValue(player.Slot, out var roles))
                    {
                        var message = ReplaceColors(Config.NotLinkedMessage);
                        player.PrintToChat(message);
                        return HookResult.Handled;
                    }
                    if (CommandRoles.Count > 0)
                    {
                        bool requiredRole = roles.Any(item => CommandRoles.Contains(item.ToString()));

                        if (requiredRole)
                            return HookResult.Continue;
                        else
                        {
                            var message = data.NoPermisionText;
                            if (!string.IsNullOrEmpty(message))
                            {
                                message = ReplaceColors(message);
                                player.PrintToChat(message);
                            }
                            return HookResult.Handled;
                        }
                    }
                }
                return HookResult.Continue;
            }
            return HookResult.Continue;
        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case LinkedUserDataLoaded linkedUserData:
                    OnLinkedUserDataLoaded(linkedUserData.player, linkedUserData.User);
                    break;
                default:
                    break;
            }
        }

        private void OnLinkedUserDataLoaded(CCSPlayerController? player, UserData user)
        {
            if (player != null && player.IsValid)
            {
                foreach (var cmd in commandsList)
                {
                    var cmdData = cmd.Value;
                    if (cmdData.Roles.Count > 0)
                    {
                        foreach (var role in cmdData.Roles)
                        {
                            if (user.RolesIds.Contains(ulong.Parse(role)))
                                AdminManager.AddPlayerPermissions(player, $"@du/cmdsblocker/{cmd.Key}");
                        }
                    }
                    else
                        AdminManager.AddPlayerPermissions(player, $"@du/cmdsblocker/{cmd.Key}");
                }
                playerRoles.Add(player.Slot, user.RolesIds);
            }
        }

        [GameEventHandler(HookMode.Pre)]
        public HookResult OnPlayerDisconnect(EventPlayerDisconnect @event, GameEventInfo info)
        {
            var player = @event.Userid;
            if (player != null && player.IsValid)
            {
                playerRoles.Remove(player.Slot);
            }
            return HookResult.Continue;
        }

        private string ReplaceColors(string message)
        {
            var modifiedValue = message;
            foreach (var field in typeof(ChatColors).GetFields())
            {
                string pattern = $"{{{field.Name}}}";
                if (modifiedValue.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                {
                    modifiedValue = modifiedValue.Replace(pattern, field.GetValue(null)?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
                }
            }
            return modifiedValue.Equals(message) ? message : $" {modifiedValue}";
        }
    }
}