using System.Text;
using System.Text.RegularExpressions;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Timers;
using DiscordUtilitiesAPI.Builders;
using DiscordUtilitiesAPI.Events;
using DiscordUtilitiesAPI.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using static CounterStrikeSharp.API.Core.Listeners;

namespace Store
{
    public partial class Store : BasePlugin, IPluginConfig<Config>
    {
        public override string ModuleName => "[Discord Utilities] Store";
        public override string ModuleAuthor => "SourceFactory.eu";
        public override string ModuleVersion => "1.5";
        public string PaypalURL = "";
        public Config Config { get; set; } = new();
        public void OnConfigParsed(Config config)
        {
            Config = config;
            if (Config.IsLiveMode)
                PaypalURL = "https://api-m.paypal.com";
            else
                PaypalURL = "https://api-m.sandbox.paypal.com";
        }

        public override void Load(bool hotReload)
        {
            bool mapStarted = false;
            RegisterListener<OnMapStart>(mapName =>
            {
                if (!mapStarted && Config.ResponseServer)
                {
                    mapStarted = true;
                    AddTimer(100.0f, () =>
                    {
                        if (OrdersList.Count > 0)
                        {
                            _ = CheckPendingOders();
                        }
                    }, TimerFlags.REPEAT | TimerFlags.STOP_ON_MAPCHANGE);
                }
            });
            RegisterListener<OnMapEnd>(() => { mapStarted = false; });
        }

        public override void Unload(bool hotReload)
        {
            GetDiscordUtilitiesAPI().DiscordUtilitiesEventHandlers -= DiscordUtilitiesEventHandler;
        }

        private void OnModalSubmited(ModalData interaction, UserData user)
        {
            if (interaction.CustomId.Contains("store_"))
            {
                var value = interaction.InputValues.FirstOrDefault().Value;
                if (string.IsNullOrEmpty(value) || !ulong.TryParse(value, out var steamId))
                {
                    var replaceVariables = new ReplaceVariables.Builder
                    {
                        CustomVariables = new Dictionary<string, string>{
                            { "{STEAMID}", value.ToString() }
                        },
                    };

                    var InvalidFormat = Config.ResponseEmbeds.WrongSteamIDFormat;
                    var EmbedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(InvalidFormat, replaceVariables);
                    var Content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.WrongSteamIDFormat.Content, replaceVariables);
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, Content, EmbedBuider, null);
                    return;
                }

                if (OrdersList.TryGetValue(user.ID, out var order))
                {
                    RespondWithOrderAlreadyCreated(interaction.InteractionId, order);
                    return;
                }

                var data = interaction.CustomId.Replace("store_", "").Split(":");
                if (!LoadedMessage.TryGetValue(data[0], out var messageData))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected message data is not found! (`{data[0]}`)", null, null);
                    return;
                }

                var productData = messageData.Products.Where(p => p.Name == data[1]).FirstOrDefault();
                if (productData == null)
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected product data is not found! (`{data[1]}`)", null, null);
                    return;
                }

                var replaceVariablesBuilder = new ReplaceVariables.Builder
                {
                    CustomVariables = new Dictionary<string, string>{
                        { "{PRODUCT}", productData.Name },
                        { "{PRICE}", productData.Price.ToString() },
                        { "{STEAMID}", steamId.ToString() }
                    },
                };

                var config = Config.ResponseEmbeds.ConfirmPurchase;
                var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ConfirmPurchase.Content, replaceVariablesBuilder);

                var componentsBuilder = new Components.Builder();
                var button = new List<Components.InteractiveButtonsBuilder>()
                {
                    new Components.InteractiveButtonsBuilder
                    {
                        CustomId = $"createorder_{data[0]}:{data[1]}:{steamId}",
                        Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ConfirmPurchase.ConfirmOrderButton.Text,replaceVariablesBuilder),
                        Color = (Components.ButtonColor)Config.ResponseEmbeds.ConfirmPurchase.ConfirmOrderButton.Color,
                        Emoji = Config.ResponseEmbeds.ConfirmPurchase.ConfirmOrderButton.Emoji,
                    },
                };
                if (Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Enabled)
                {
                    button.Add(new Components.InteractiveButtonsBuilder
                    {
                        CustomId = $"editsteamid_{data[0]}:{data[1]}",
                        Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Text, replaceVariablesBuilder),
                        Color = (Components.ButtonColor)Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Color,
                        Emoji = Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Emoji,
                    });
                }
                componentsBuilder.InteractiveButtons = button;
                DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, content, embedBuider, componentsBuilder);
            }
        }
        private void OnInteractionCreated(InteractionData interaction, UserData user)
        {
            if (!Config.ResponseServer)
                return;

            var isLinked = DiscordUtilities!.GetLinkedPlayers().ContainsValue(user.ID);
            if (interaction.CustomId.Contains("editsteamid_"))
            {
                var data = interaction.CustomId.Replace("editsteamid_", "").Split(":");
                if (!LoadedMessage.ContainsKey(data[0]))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected message data is not found! (`{data[0]}`)", null, null);
                    return;
                }
                var inputs = new List<Modal.ModalInputsBuilder>()
                {
                    new Modal.ModalInputsBuilder
                    {
                        Label = Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.SteamIDModal.Label,
                        CustomId = "steamid",
                        MinLength = 17,
                        MaxLength = 17,
                        InputStyle = Modal.TextInputStyle.Short,
                        Required = true
                    }
                };
                var modalBuilder = new Modal.Builder()
                {
                    Title = Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.SteamIDModal.Name,
                    CustomId = $"store_{data[0]}:{data[1]}",
                    ModalInputs = inputs
                };
                DiscordUtilities.SendRespondModalToInteraction(interaction.InteractionId, modalBuilder);
            }
            else if (interaction.CustomId.Contains("store_"))
            {
                if (!Config.AllowUnlinkedPlayersCreateOrders && !isLinked)
                {
                    RespondWithNotLinked(interaction.InteractionId);
                    return;
                }
                if (OrdersList.TryGetValue(user.ID, out var order))
                {
                    RespondWithOrderAlreadyCreated(interaction.InteractionId, order);
                    return;
                }

                var data = interaction.CustomId.Replace("store_", "").Split(":");
                if (!LoadedMessage.TryGetValue(data[0], out var messageData))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected message data is not found! (`{data[0]}`)", null, null);
                    return;
                }

                var productData = messageData.Products.Where(p => p.Name == data[1]).FirstOrDefault();
                if (productData == null)
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected product data is not found! (`{data[1]}`)", null, null);
                    return;
                }

                if (isLinked)
                {
                    var steamId = DiscordUtilities.GetLinkedPlayers().FirstOrDefault(x => x.Value == user.ID).Key;
                    var replaceVariablesBuilder = new ReplaceVariables.Builder
                    {
                        CustomVariables = new Dictionary<string, string>{
                            { "{PRODUCT}", productData.Name },
                            { "{PRICE}", productData.Price.ToString() },
                            { "{STEAMID}", steamId.ToString() }
                        },
                    };

                    var config = Config.ResponseEmbeds.ConfirmPurchase;
                    var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                    var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ConfirmPurchase.Content, replaceVariablesBuilder);

                    var componentsBuilder = new Components.Builder();
                    var button = new List<Components.InteractiveButtonsBuilder>()
                    {
                        new Components.InteractiveButtonsBuilder
                        {
                            CustomId = $"createorder_{data[0]}:{data[1]}:{steamId}",
                            Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ConfirmPurchase.ConfirmOrderButton.Text,replaceVariablesBuilder),
                            Color = (Components.ButtonColor)Config.ResponseEmbeds.ConfirmPurchase.ConfirmOrderButton.Color,
                            Emoji = Config.ResponseEmbeds.ConfirmPurchase.ConfirmOrderButton.Emoji,
                        }
                    };
                    if (Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Enabled)
                    {
                        button.Add(new Components.InteractiveButtonsBuilder
                        {
                            CustomId = $"editsteamid_{data[0]}:{data[1]}",
                            Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Text, replaceVariablesBuilder),
                            Color = (Components.ButtonColor)Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Color,
                            Emoji = Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.Emoji,
                        });
                    }
                    componentsBuilder.InteractiveButtons = button;
                    DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, content, embedBuider, componentsBuilder);
                }
                else
                {
                    var inputs = new List<Modal.ModalInputsBuilder>()
                    {
                        new Modal.ModalInputsBuilder
                        {
                            Label = Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.SteamIDModal.Label,
                            CustomId = "steamid",
                            MinLength = 17,
                            MaxLength = 17,
                            InputStyle = Modal.TextInputStyle.Short,
                            Required = true
                        }
                    };
                    var modalBuilder = new Modal.Builder()
                    {
                        Title = Config.ResponseEmbeds.ConfirmPurchase.EditSteamIDOrderButton.SteamIDModal.Name,
                        CustomId = $"store_{data[0]}:{data[1]}",
                        ModalInputs = inputs
                    };
                    DiscordUtilities.SendRespondModalToInteraction(interaction.InteractionId, modalBuilder);
                }
            }
            else if (interaction.CustomId.Contains("createorder_"))
            {
                if (!Config.AllowUnlinkedPlayersCreateOrders && !isLinked)
                {
                    RespondWithNotLinked(interaction.InteractionId);
                    return;
                }
                if (OrdersList.TryGetValue(user.ID, out var order))
                {
                    RespondWithOrderAlreadyCreated(interaction.InteractionId, order);
                    return;
                }

                var data = interaction.CustomId.Replace("createorder_", "").Split(":");
                if (!LoadedMessage.TryGetValue(data[0], out var messageData))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected message data is not found! (`{data[0]}`)", null, null);
                    return;
                }

                var productData = messageData.Products.Where(p => p.Name == data[1]).FirstOrDefault();
                if (productData == null)
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The selected product data is not found! (`{data[1]}`)", null, null);
                    return;
                }
                _ = RespondWithCreatedOrder(interaction.InteractionId, data[0], productData, user, ulong.Parse(data[2]));
            }
            else if (interaction.CustomId.Contains("cancelorder_"))
            {
                if (!Config.AllowUnlinkedPlayersCreateOrders && !isLinked)
                {
                    RespondWithNotLinked(interaction.InteractionId);
                    return;
                }

                var userId = ulong.Parse(interaction.CustomId.Replace("cancelorder_", ""));
                if (!OrdersList.TryGetValue(userId, out var orderData))
                {
                    DiscordUtilities!.SendRespondMessageToInteraction(interaction.InteractionId, $"> The order was not found!", null, null);
                    return;
                }

                RemoveOrderFromJson(userId);
                OrdersList.Remove(userId);

                var replaceVariablesBuilder = new ReplaceVariables.Builder
                {
                    CustomVariables = new Dictionary<string, string>{
                        { "{PRODUCT}", orderData.ProductName },
                        { "{STEAMID}" , orderData.SteamId.ToString()},
                        { "{USERNAME}" , orderData.DiscordUserName},
                        { "{USERID}" , orderData.DiscordUserID},
                        { "{INVOICEID}" , orderData.InvoiceID}
                    }
                };

                if (Config.LogData.OrderCancelled)
                    Logger.LogInformation($"User {userId} ({orderData.DiscordUserName}) (SteamID: {orderData.SteamId}) cancelled an order for product {orderData.ProductName}");

                var config = Config.ResponseEmbeds.OrderCancelled;
                var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
                var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.OrderCancelled.Content, replaceVariablesBuilder);
                DiscordUtilities.SendRespondMessageToInteraction(interaction.InteractionId, content, embedBuider, null, silent: false);
                _ = CancelInvoice(orderData.InvoiceID, false);
            }
        }

        public async Task RespondWithCreatedOrder(int interactionId, string messageId, ProductData productData, UserData user, ulong steamId)
        {
            var accesToken = await GetAccessToken();
            //var invoiceId = await CreateInvoice(accesToken, user.DisplayName, productData.Price);
            var invoiceId = await CreateInvoice(accesToken, productData, user.DisplayName, user.ID.ToString());
            var invoiceUrl = await GetInvoiceUrl(accesToken, invoiceId);

            DateTime invoiceLifetime = DateTime.Now;
            invoiceLifetime = invoiceLifetime.AddMinutes(Config.InvoiceData.Lifetime);

            var replaceVariablesBuilder = new ReplaceVariables.Builder
            {
                CustomVariables = new Dictionary<string, string>{
                        { "{PRODUCT}", productData.Name },
                        { "{PRICE}", productData.Price.ToString() },
                        { "{EXPIRATION}", invoiceLifetime.ToString() }
                    }
            };

            var config = Config.ResponseEmbeds.OrderCreated;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.OrderCreated.Content, replaceVariablesBuilder);

            var componentsBuilder = new Components.Builder();
            var urlButton = new List<Components.LinkButtonsBuilder>()
            {
                new Components.LinkButtonsBuilder
                {
                    URL = invoiceUrl,
                    Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.OrderCreated.CheckoutButton.Text,replaceVariablesBuilder),
                    Emoji = Config.ResponseEmbeds.OrderCreated.CheckoutButton.Emoji,
                }
            };
            var button = new List<Components.InteractiveButtonsBuilder>()
            {
                new Components.InteractiveButtonsBuilder
                {
                    CustomId = $"cancelorder_{user.ID}",
                    Label = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.OrderCreated.CancelOrderButton.Text,replaceVariablesBuilder),
                    Color = (Components.ButtonColor)Config.ResponseEmbeds.OrderCreated.CancelOrderButton.Color,
                    Emoji = Config.ResponseEmbeds.OrderCreated.CancelOrderButton.Emoji,
                }
            };
            componentsBuilder.LinkButtons = urlButton;
            componentsBuilder.InteractiveButtons = button;
            var isSent = DiscordUtilities.SendDirectMessage(user.ID, content, embedBuider, componentsBuilder);
            if (!isSent)
            {
                var config2 = Config.ResponseEmbeds.OrderFailed;
                var embedBuider2 = DiscordUtilities!.GetEmbedBuilderFromConfig(config2);
                DiscordUtilities.SendRespondMessageToInteraction(interactionId, Config.ResponseEmbeds.OrderFailed.Content, embedBuider2, null);
                await CancelInvoice(invoiceId, false);
                return;
            }

            var orderData = new OrderData()
            {
                MessageID = messageId,
                ProductName = productData.Name,
                InvoiceID = invoiceId,
                DiscordUserName = user.DisplayName,
                DiscordUserID = user.ID.ToString(),
                SteamId = steamId,
                CreatedTime = DateTime.Now
            };
            SaveOrderToJson(user.ID, orderData);
            OrdersList.Add(user.ID, orderData);

            var config3 = Config.ResponseEmbeds.CheckoutSentToDM;
            embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config3, replaceVariablesBuilder);
            content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.CheckoutSentToDM.Content, replaceVariablesBuilder);
            DiscordUtilities.SendRespondMessageToInteraction(interactionId, Config.ResponseEmbeds.OrderFailed.Content, embedBuider, null);

            if (Config.LogData.OrderCreated)
                Logger.LogInformation($"User {user.ID} ({orderData.DiscordUserName}) (SteamID: {orderData.SteamId}) created an order for product {orderData.ProductName}");
        }

        public async Task CheckPendingOders()
        {
            try
            {
                foreach (var order in OrdersList)
                {
                    var accessToken = await GetAccessToken();
                    var data = order.Value;

                    var paymentStatus = await GetPaymentStatus(accessToken, data.InvoiceID);
                    if (paymentStatus == "PAID")
                    {
                        Server.NextFrame(() =>
                        {
                            RespondWithOrderPaid(order.Key, data);
                        });
                    }
                    else
                    {
                        DateTime invoiceLifetime = data.CreatedTime;
                        invoiceLifetime = invoiceLifetime.AddMinutes(Config.InvoiceData.Lifetime);
                        if (DateTime.Now > invoiceLifetime)
                        {
                            Server.NextFrame(() =>
                            {
                                RespondWithOrderCancelled(order.Key, data);
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DiscordUtilities!.SendConsoleMessage($"An error occurred while checking an invoices (Store Module): '{ex.Message}'", MessageType.Error);
                throw new Exception($"An error occurred while checking an invoices: {ex.Message}");
            }
        }

        public void SaveOrderToJson(ulong userId, OrderData orderData)
        {
            string filePath = $"{ModuleDirectory}/StoredOrders.json";
            Dictionary<ulong, OrderData> orders;
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                orders = JsonConvert.DeserializeObject<Dictionary<ulong, OrderData>>(json) ?? new Dictionary<ulong, OrderData>();
            }
            else
            {
                orders = new Dictionary<ulong, OrderData>();
            }

            orders[userId] = orderData;
            string updatedJson = JsonConvert.SerializeObject(orders, Formatting.Indented);
            File.WriteAllText(filePath, updatedJson);
        }

        public void RemoveOrderFromJson(ulong userId)
        {
            string filePath = $"{ModuleDirectory}/StoredOrders.json";

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var orders = JsonConvert.DeserializeObject<Dictionary<ulong, OrderData>>(json);

                if (orders != null && orders.ContainsKey(userId))
                {
                    orders.Remove(userId);
                    string updatedJson = JsonConvert.SerializeObject(orders, Formatting.Indented);
                    File.WriteAllText(filePath, updatedJson);
                }
            }
        }

        public void PerformSendStoreMessage(string message, ulong channelId)
        {
            var messageData = LoadedMessage[message];
            if (messageData.Products.Count() == 0)
            {
                DiscordUtilities!.SendConsoleMessage($"Store Message with ID '{message}' has no products!", MessageType.Failed);
                return;
            }

            var componentsBuilder = new Components.Builder();
            var Buttons = new List<Components.InteractiveButtonsBuilder>();
            foreach (var product in messageData.Products)
            {
                Buttons.Add(
                   new Components.InteractiveButtonsBuilder
                   {
                       CustomId = $"store_{message}:{product.Name}",
                       Label = product.Button.Text,
                       Color = (Components.ButtonColor)product.Button.Color,
                       Emoji = product.Button.Emoji,
                   }
                );
            }
            componentsBuilder.InteractiveButtons = Buttons;

            var config = messageData.Embed;
            var embed = DiscordUtilities!.GetEmbedBuilderFromConfig(config);

            DiscordUtilities.SendMessageToChannel(channelId, "", embed: embed, componentsBuilder);
        }


        [ConsoleCommand("css_du_storemessage", "Send a store message")]
        [CommandHelper(whoCanExecute: CommandUsage.SERVER_ONLY)]
        public void StoreMessage_CMD(CCSPlayerController player, CommandInfo info)
        {
            if (string.IsNullOrEmpty(info.GetArg(1)) || string.IsNullOrEmpty(info.GetArg(2)))
            {
                DiscordUtilities!.SendConsoleMessage($"Command usage: css_du_storemessage <message> <channel_id>", MessageType.Failed);
                return;
            }
            if (!ulong.TryParse(info.GetArg(2), out var channelId))
            {
                DiscordUtilities!.SendConsoleMessage($"Invalid Channel ID! ('{info.GetArg(2)}')", MessageType.Error);
                return;
            }
            if (!LoadedMessage.ContainsKey(info.GetArg(1)))
            {
                var sb = new StringBuilder();
                foreach (var msg in LoadedMessage)
                {
                    sb.Append($"{msg.Key}, ");
                }
                DiscordUtilities!.SendConsoleMessage($"Store Message with ID '{info.GetArg(1)}' was not found! (Available messages: {sb.ToString()})", MessageType.Failed);
                return;
            }

            PerformSendStoreMessage(info.GetArg(1), channelId);
        }

        private void LoadMessages()
        {
            LoadedMessage.Clear();
            string filePath = $"{Server.GameDirectory}/csgo/addons/counterstrikesharp/configs/plugins/DU_Store/DU_Store.json";
            if (File.Exists(filePath))
            {
                try
                {
                    var jsonData = File.ReadAllText(filePath);
                    dynamic deserializedJson = JsonConvert.DeserializeObject(jsonData)!;
                    var data = deserializedJson["Messages List"].ToObject<Dictionary<string, MessageData>>();
                    if (data != null)
                    {
                        LoadedMessage = data;
                        DiscordUtilities!.SendConsoleMessage($"A total of '{LoadedMessage.Count} message' have been loaded for Store Addon.", MessageType.Success);
                    }
                    else
                    {
                        DiscordUtilities!.SendConsoleMessage($"Messages List  is not found in the config file for Store addon!", MessageType.Error);
                        throw new Exception("Messages List  is not found in the config file for Store addon!");
                    }
                    return;
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while loading the Store configuration: {ex.Message}", MessageType.Error);
                    throw new Exception($"An error occurred while loading the Store configuration: {ex.Message}");
                }
            }
        }

        private void LoadStoredOrders()
        {
            OrdersList.Clear();
            string filePath = $"{ModuleDirectory}/StoredOrders.json";
            if (File.Exists(filePath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    var orders = JsonConvert.DeserializeObject<Dictionary<ulong, OrderData>>(jsonContent);
                    if (orders != null)
                    {
                        OrdersList = new Dictionary<ulong, OrderData>(orders);
                        DiscordUtilities!.SendConsoleMessage($"'{OrdersList.Count}' active orders have been loaded!", MessageType.Success);
                    }
                }
                catch (Exception ex)
                {
                    DiscordUtilities!.SendConsoleMessage($"An error occurred while loading the Store configuration: {ex.Message}", MessageType.Error);
                    throw new Exception($"An error occurred while loading the Store configuration: {ex.Message}");
                }
            }
        }

        public void RespondWithOrderPaid(ulong userId, OrderData data)
        {
            RemoveOrderFromJson(userId);
            OrdersList.Remove(userId);

            var messageData = LoadedMessage[data.MessageID];
            var replaceVariablesBuilder = new ReplaceVariables.Builder
            {
                CustomVariables = new Dictionary<string, string>{
                    { "{PRODUCT}", data.ProductName },
                    { "{STEAMID}" , data.SteamId.ToString()},
                    { "{USERNAME}" , data.DiscordUserName},
                    { "{USERID}" , data.DiscordUserID},
                    { "{INVOICEID}" , data.InvoiceID}
                }
            };

            var config = Config.ResponseEmbeds.OrderPaid;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.OrderPaid.Content, replaceVariablesBuilder);
            DiscordUtilities.SendDirectMessage(userId, content, embedBuider, null);

            if (Config.LogData.OrderPaid)
                Logger.LogInformation($"User {userId} ({data.DiscordUserName}) (SteamID: {data.SteamId}) paid order for product {data.ProductName}");

            var productData = messageData.Products.Where(x => x.Name == data.ProductName).FirstOrDefault();
            if (productData != null)
            {
                Dictionary<string, List<string>> Servers = new();
                foreach (var command in productData.CommandsAfterPurcharse)
                {
                    if (!Servers.TryGetValue(command.Key, out var server))
                        Servers.Add(command.Key, new() { DiscordUtilities.ReplaceVariables(command.Value, replaceVariablesBuilder) });
                    else
                        server.Add(DiscordUtilities.ReplaceVariables(command.Value, replaceVariablesBuilder));
                }

                if (productData.RolesAfterPurcharse.Count > 0)
                {
                    DiscordUtilities.AddRolesToUser(userId, productData.RolesAfterPurcharse);
                }
                if (!string.IsNullOrEmpty(productData.SQLCommandAfterPurcharse))
                {
                    var sqlCmd = DiscordUtilities!.ReplaceVariables(productData.SQLCommandAfterPurcharse, replaceVariablesBuilder);
                    _ = SendSQLCommand(sqlCmd);
                }

                foreach (var server in Servers)
                {
                    DiscordUtilities.TriggerEvent(new ExecuteCustomCommands(server.Key, server.Value));
                }
            }
        }

        public void RespondWithOrderCancelled(ulong userId, OrderData data)
        {
            RemoveOrderFromJson(userId);
            OrdersList.Remove(userId);

            var replaceVariablesBuilder = new ReplaceVariables.Builder
            {
                CustomVariables = new Dictionary<string, string>{
                    { "{PRODUCT}", data.ProductName },
                    { "{STEAMID}" , data.SteamId.ToString()},
                    { "{USERNAME}" , data.DiscordUserName},
                    { "{USERID}" , data.DiscordUserID},
                    { "{INVOICEID}" , data.InvoiceID}
                }
            };

            var config = Config.ResponseEmbeds.OrderCancelled;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = DiscordUtilities!.ReplaceVariables(Config.ResponseEmbeds.OrderCancelled.Content, replaceVariablesBuilder);
            DiscordUtilities.SendDirectMessage(userId, content, embedBuider, null);
            _ = CancelInvoice(data.InvoiceID, true);

            if (Config.LogData.OrderExpired)
                Logger.LogInformation($"User {userId}'s ({data.DiscordUserName}) (SteamID: {data.SteamId}) order for product {data.ProductName} has expired");
        }

        public void RespondWithNotLinked(int interactionId)
        {
            var config = Config.ResponseEmbeds.NotLinkedEmbed;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, null);
            var content = Config.ResponseEmbeds.NotLinkedEmbed.Content;
            DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, true);
        }

        public void RespondWithOrderAlreadyCreated(int interactionId, OrderData data)
        {
            var replaceVariablesBuilder = new ReplaceVariables.Builder
            {
                CustomVariables = new Dictionary<string, string>{
                    { "{PRODUCT}", data.ProductName },
                    { "{STEAMID}" , data.SteamId.ToString()},
                    { "{USERNAME}" , data.DiscordUserName},
                    { "{USERID}" , data.DiscordUserID},
                    { "{INVOICEID}" , data.InvoiceID}
                }
            };

            var config = Config.ResponseEmbeds.OrderAlreadyCreated;
            var embedBuider = DiscordUtilities!.GetEmbedBuilderFromConfig(config, replaceVariablesBuilder);
            var content = Config.ResponseEmbeds.OrderAlreadyCreated.Content;
            DiscordUtilities!.SendRespondMessageToSlashCommand(interactionId, content, embedBuider, null, true);
        }

        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, emailPattern);
        }

        private void ExecuteCustomCommands(List<string> Commands)
        {
            foreach (var cmd in Commands)
            {
                Server.ExecuteCommand(cmd);
            }
        }

        private void DiscordUtilitiesEventHandler(object? _, IDiscordUtilitiesEvent @event)
        {

            switch (@event)
            {
                case InteractionCreated interaction:
                    OnInteractionCreated(interaction.Interaction, interaction.User);
                    break;
                case ModalSubmited modal:
                    OnModalSubmited(modal.ModalData, modal.User);
                    break;
                case ExecuteCustomCommands command:
                    if (command.server == Config.Server)
                        ExecuteCustomCommands(command.Commands);
                    break;
                default:
                    break;
            }
        }
    }
}
