using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;
using static Store.Store;

namespace Store;

public class Config : BasePluginConfig
{
    [JsonPropertyName("Response Server")] public bool ResponseServer { get; set; } = false;
    [JsonPropertyName("Live Mode")] public bool IsLiveMode { get; set; } = false;
    [JsonPropertyName("Currency")] public string Currency { get; set; } = "EUR";
    [JsonPropertyName("Allow Unlinked Users To Create Orders")] public bool AllowUnlinkedPlayersCreateOrders { get; set; } = false;
    [JsonPropertyName("Database Connection")] public DatabaseData DatabaseData { get; set; } = new();
    [JsonPropertyName("PayPal Account")] public PaypalAccountData PaypalAccountData { get; set; } = new();
    [JsonPropertyName("Invoice Data")] public InvoiceData InvoiceData { get; set; } = new();
    [JsonPropertyName("Servers List")]
    public List<string> ServersList { get; set; } = new(){
        "Public",
        "Only Mirage"
    };
    [JsonPropertyName("Actual Server")] public string Server { get; set; } = "Public";
    [JsonPropertyName("Messages List")]
    public Dictionary<string, MessageData> MessagesList { get; set; } = new()
    {
        { "1", new MessageData
            {
                //LogChannelID = "",
                Embed = new Embed
                {
                    Content = "",
                    Title = "Public Server • Store",
                    Description = "> Buy VIP on our Public server using the PayPal payment gateway! After completing the payment, VIP will be added to you within 5 minutes!",
                    Thumbnail = "",
                    Image = "",
                    HEXColor = "#99ff33",
                    Footer = "",
                    FooterTimestamp = false
                },
                Products = new List<ProductData>
                {
                    new ProductData
                    {
                        Name = "VIP 1 Month - Public",
                        Price = 9.99,
                        CommandsAfterPurcharse = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Public", "say {USERNAME} ({STEAMID}) purchased VIP for 1 month!"),
                            new KeyValuePair<string, string>("Public", "css_addvip {STEAMID}")
                        },
                        RolesAfterPurcharse = new List<string>(){ "YOUR_ROLE_ID", "YOUR_ROLE_ID2" },
                        SQLCommandAfterPurcharse = "",
                        Button = new Button
                        {
                            Text = "Buy VIP (1 Month) - 9.99€",
                            Color = 2,
                            Emoji = ":euro:"
                        }
                    },
                    new ProductData
                    {
                        Name = "VIP 3 Months - Public",
                        Price = 15.99,
                        CommandsAfterPurcharse = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Public", "say {USERNAME} ({STEAMID}) purchased VIP for 1 month!"),
                            new KeyValuePair<string, string>("Public", "css_addvip {STEAMID}")
                        },
                        RolesAfterPurcharse = new List<string>(),
                        SQLCommandAfterPurcharse = "",
                        Button = new Button
                        {
                            Text = "Buy VIP (3 Months) - 15.99€",
                            Color = 3,
                            Emoji = ":euro:"
                        }
                    }
                }
            }
        },
        { "2", new MessageData
            {
                //LogChannelID = "",
                Embed = new Embed
                {
                    Content = "",
                    Title = "",
                    Description = "",
                    Thumbnail = "",
                    Image = "",
                    HEXColor = "#99ff33",
                    Footer = "",
                    FooterTimestamp = false
                },
                Products = new List<ProductData>
                {
                    new ProductData
                    {
                        Name = "100 Credits - Only Mirage",
                        Price = 4.99,
                        CommandsAfterPurcharse = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Only Mirage", "say {USERNAME} ({STEAMID}) purchased 100 credits!"),
                            new KeyValuePair<string, string>("Only Mirage", "css_addcredits {STEAMID} 100")
                        },
                        RolesAfterPurcharse = new List<string>(){ "YOUR_ROLE_ID", "YOUR_ROLE_ID2" },
                        SQLCommandAfterPurcharse = "",
                        Button = new Button
                        {
                            Text = "Buy 100 Credits - 4.99€",
                            Color = 2,
                            Emoji = ":moneybag:"
                        }
                    },
                    new ProductData
                    {
                        Name = "200 Credits - Only Mirage",
                        Price = 9.99,
                        CommandsAfterPurcharse = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Only Mirage", "say {USERNAME} ({STEAMID}) purchased 200 credits!"),
                            new KeyValuePair<string, string>("Only Mirage", "css_addcredits {STEAMID} 200")
                        },
                        RolesAfterPurcharse = new List<string>(),
                        SQLCommandAfterPurcharse = "",
                        Button = new Button
                        {
                            Text = "Buy 200 Credits - 9.99€",
                            Color = 3,
                            Emoji = ":moneybag:"
                        }
                    }
                }
            }
        }
    };
    [JsonPropertyName("Log Messages")] public LogData LogData { get; set; } = new();
    [JsonPropertyName("Response Embeds")] public ResponseEmbeds ResponseEmbeds { get; set; } = new();
}

public class DatabaseData
{
    [JsonPropertyName("Host")] public string Host { get; set; } = "";
    [JsonPropertyName("Port")] public int Port { get; set; } = 3306;
    [JsonPropertyName("User")] public string User { get; set; } = "";
    [JsonPropertyName("Database")] public string Database { get; set; } = "";
    [JsonPropertyName("Password")] public string Password { get; set; } = "";
}
public class PaypalAccountData
{
    [JsonPropertyName("Name")] public string Name { get; set; } = "Name";
    [JsonPropertyName("Surname")] public string Surname { get; set; } = "Surname";
    [JsonPropertyName("Email")] public string Email { get; set; } = "Email";
    [JsonPropertyName("Client ID")] public string ClientId { get; set; } = "";
    [JsonPropertyName("Secret")] public string Secret { get; set; } = "";
}

public class InvoiceData
{
    [JsonPropertyName("Note")] public string Note { get; set; } = "After paying for your order, you will receive your VIP benefits within 5 minutes! If there is any problem, please contact us.";
    [JsonPropertyName("Term")] public string Term { get; set; } = "No refunds.";
    [JsonPropertyName("Tax ID")] public string TaxId { get; set; } = "";
    [JsonPropertyName("Website")] public string Website { get; set; } = "https://sourcefactory.eu";
    [JsonPropertyName("Logo URL")] public string LogoUrl { get; set; } = "https://i.imgur.com/P8SYw0H.png";
    [JsonPropertyName("Invoice Lifetime")] public int Lifetime { get; set; } = 120;
}

public class LogData
{
    [JsonPropertyName("When Order Created")] public bool OrderCreated { get; set; } = true;
    [JsonPropertyName("When Order Cancelled")] public bool OrderCancelled { get; set; } = true;
    [JsonPropertyName("When Order Expired")] public bool OrderExpired { get; set; } = true;
    [JsonPropertyName("When Order Paid")] public bool OrderPaid { get; set; } = true;
}

public class ResponseEmbeds
{
    [JsonPropertyName("Confirm Purchase")] public ConfirmPurchase ConfirmPurchase { get; set; } = new();
    [JsonPropertyName("Order Created")] public OrderCreated OrderCreated { get; set; } = new();
    [JsonPropertyName("Order Sent")] public CheckoutSentToDM CheckoutSentToDM { get; set; } = new();
    [JsonPropertyName("Order Paid")] public OrderPaid OrderPaid { get; set; } = new();
    [JsonPropertyName("Order Cancelled")] public OrderCancelled OrderCancelled { get; set; } = new();
    [JsonPropertyName("Order Failed")] public OrderFailed OrderFailed { get; set; } = new();
    [JsonPropertyName("Order Already Created")] public OrderAlreadyCreated OrderAlreadyCreated { get; set; } = new();
    [JsonPropertyName("Not Linked")] public NotLinkedEmbed NotLinkedEmbed { get; set; } = new();
    [JsonPropertyName("Invalid SteamID Format")] public WrongSteamIDFormat WrongSteamIDFormat { get; set; } = new();
}

public class WrongSteamIDFormat
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> The SteamID `{STEAMID}` is in invalid format!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff4d4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class ConfirmPurchase
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Please confirm the creation of an order for product `{PRODUCT}`\n> -# SteamID: `{STEAMID}`";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#00ffcc";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Confirm Order Button")] public ConfirmOrderButton ConfirmOrderButton { get; set; } = new();
    [JsonPropertyName("Edit SteamID Button")] public EditSteamIDOrderButton EditSteamIDOrderButton { get; set; } = new();
}

public class OrderCreated
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "The order has been created!";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Product: `{PRODUCT}`\n> Price: `{PRICE}€`\n> Order Expiration: `{EXPIRATION}`\n\n> After payment, the purchased product will be activated within 5 minutes!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff9933";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "If you have any problems with your order, please contact us via ticket";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
    [JsonPropertyName("Checkout Button")] public CheckoutButton CheckoutButton { get; set; } = new();
    [JsonPropertyName("Cancel Order Button")] public CancelOrderButton CancelOrderButton { get; set; } = new();
}

public class OrderCancelled
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Your order for product `{PRODUCT}` has been cancelled.";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff0066";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class OrderPaid
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Thank you for your purchase! :heart:\n> Your purchased `{PRODUCT}` product has been successfully activated!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ffdb4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class OrderFailed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Could not create an order, you probably have private messages disabled!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff3333";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class CheckoutSentToDM
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> Your order has been created! Checkout URL has been sent to direct message.";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#00ccff";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class NotLinkedEmbed
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> You can't create an order because you don't have your Discord account linked to your Steam profile!";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff4d4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class OrderAlreadyCreated
{
    [JsonPropertyName("Content")] public string Content { get; set; } = "";
    [JsonPropertyName("Title")] public string Title { get; set; } = "";
    [JsonPropertyName("Description")] public string Description { get; set; } = "> You have already created an order for product **{PRODUCT}**";
    [JsonPropertyName("Fields")] public string Fields { get; set; } = "";
    [JsonPropertyName("Thumbnail")] public string Thumbnail { get; set; } = "";
    [JsonPropertyName("Image")] public string Image { get; set; } = "";
    [JsonPropertyName("HEX Color")] public string Color { get; set; } = "#ff4d4d";
    [JsonPropertyName("Footer")] public string Footer { get; set; } = "";
    [JsonPropertyName("Footer Timestamp")] public bool FooterTimestamp { get; set; } = false;
}

public class ConfirmOrderButton
{
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Create an order ({PRICE}€)";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 3;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":shopping_cart:";
}

public class EditSteamIDOrderButton
{
    [JsonPropertyName("Enabled")] public bool Enabled { get; set; } = true;
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Edit the SteamID";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 1;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":pencil:";
    [JsonPropertyName("Modal")] public SteamIDModal SteamIDModal { get; set; } = new();
}

public class SteamIDModal
{
    [JsonPropertyName("Modal Name")] public string Name { get; set; } = "Insert Steam ID";
    [JsonPropertyName("Value Label")] public string Label { get; set; } = "Which SteamID to create an order on?";
}

public class CheckoutButton
{
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Checkout";
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = "";
}


public class CancelOrderButton
{
    [JsonPropertyName("Button Text")] public string Text { get; set; } = "Cancel order";
    [JsonPropertyName("Button Color")] public int Color { get; set; } = 4;
    [JsonPropertyName("Button Emoji")] public string Emoji { get; set; } = ":heavy_multiplication_x:";
}