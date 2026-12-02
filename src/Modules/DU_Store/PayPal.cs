using System.Text;
using DiscordUtilitiesAPI.Helpers;
using Newtonsoft.Json.Linq;

namespace Store;

public partial class Store
{
    public async Task<string> GetAccessToken()
    {
        try
        {
            using (var client = new HttpClient())
            {
                var byteArray = Encoding.ASCII.GetBytes($"{Config.PaypalAccountData.ClientId}:{Config.PaypalAccountData.Secret}");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                var data = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded");
                var response = await client.PostAsync($"{PaypalURL}/v1/oauth2/token", data);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    string accessToken = JObject.Parse(result)[propertyName: "access_token"]!.ToString();
                    return accessToken;
                }
                else
                {
                    DiscordUtilities!.SendConsoleMessage("Failed to retrieve access token! (Store Module)", MessageType.Error);
                    throw new Exception("Failed to retrieve access token!");
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading Access Token (Store Module): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading loading Access Token: {ex.Message}");
        }
    }

    public async Task<string> CreateInvoice(string accessToken, ProductData product, string userName, string userId)
    {
        try
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var invoiceData = new
                {
                    detail = new
                    {
                        currency_code = Config.Currency,
                        note = Config.InvoiceData.Note,
                        terms_and_conditions = Config.InvoiceData.Term
                    },
                    invoicer = new
                    {
                        //business_name = Config.PaypalAccountData.BussinesName,
                        name = new
                        {
                            given_name = Config.PaypalAccountData.Name,
                            surname = Config.PaypalAccountData.Surname
                        },
                        /*address = new
                        {
                            address_line_1 = "1234 First Street",
                            address_line_2 = "337673 Hillside Court",
                            admin_area_2 = "Anytown",
                            admin_area_1 = "CA",
                            postal_code = "98765",
                            country_code = "US"
                        },*/
                        //email_address = Config.PaypalAccountData.Email,
                        /*phones = new[]
                        {
                            new
                            {
                                country_code = "001",
                                national_number = "4085551234",
                                phone_type = "MOBILE"
                            }
                        },*/
                        website = Config.InvoiceData.Website,
                        tax_id = Config.InvoiceData.TaxId,
                        logo_url = Config.InvoiceData.LogoUrl
                    },
                    primary_recipients = new[]
                    {
                    new
                    {
                        billing_info = new
                        {
                            name = new
                            {
                                given_name = userName,
                                surname = userId
                            },
                            /*address = new
                            {
                                address_line_1 = "1234 Main Street",
                                admin_area_2 = "Anytown",
                                admin_area_1 = "CA",
                                postal_code = "98765",
                                country_code = "US"
                            },*/
                            email_address = Config.PaypalAccountData.Email,
                            /*phones = new[]
                            {
                                new
                                {
                                    country_code = "001",
                                    national_number = "4884551234",
                                    phone_type = "HOME"
                                }
                            }*/
                        }
                        /*shipping_info = new
                        {
                            name = new
                            {
                                given_name = "Stephanie",
                                surname = "Meyers"
                            },
                            address = new
                            {
                                address_line_1 = "1234 Main Street",
                                admin_area_2 = "Anytown",
                                admin_area_1 = "CA",
                                postal_code = "98765",
                                country_code = "US"
                            }
                        }*/
                    }
                },
                    items = new[]
                    {
                    new
                    {
                        name = product.Name,
                        quantity = 1,
                        unit_price = new
                        {
                            currency_code = Config.Currency,
                            value = product.Price
                        },
                        unit_amount = new
                        {
                            currency_code = Config.Currency,
                            value = product.Price
                        }
                    }
                }
                };

                // Serialize invoice data to JSON
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(invoiceData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Send request to create invoice
                var response = await client.PostAsync($"{PaypalURL}/v2/invoicing/invoices", content);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var invoiceUrlToken = JObject.Parse(result)["href"];
                    var invoiceUrl = invoiceUrlToken!.ToString();
                    var invoiceId = invoiceUrl.Split('/').Last();
                    await SendToInvoicer(accessToken, invoiceId);
                    return invoiceId;
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    DiscordUtilities!.SendConsoleMessage($"Failed to create an invoice (Store Module): '{errorResponse}'", MessageType.Error);
                    throw new Exception($"Failed to create an invoice: {errorResponse}");
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while creating an invoice (Store Module): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while creating an invoice: {ex.Message}");
        }
    }

    public async Task<string> GetPaymentStatus(string accessToken, string invoiceId)
    {
        try
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.GetAsync($"{PaypalURL}/v2/invoicing/invoices/{invoiceId}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    string status = JObject.Parse(result)[propertyName: "status"]!.ToString();
                    return status;
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    DiscordUtilities!.SendConsoleMessage($"Failed to get Payment status (Store Module): '{errorResponse}'", MessageType.Error);
                    throw new Exception($"Failed to get Payment status: '{errorResponse}'");
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading payment status (Store Module): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading payment status: {ex.Message}");
        }
    }

    public async Task<string> GetInvoiceUrl(string accessToken, string invoiceId)
    {
        try
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.GetAsync($"{PaypalURL}/v2/invoicing/invoices/{invoiceId}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var invoiceUrl = JObject.Parse(result)["detail"]!["metadata"]!["recipient_view_url"]!.ToString();
                    return invoiceUrl;
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    DiscordUtilities!.SendConsoleMessage($"Failed to get an Invoice URL (Store Module): '{errorResponse}'", MessageType.Error);
                    throw new Exception($"Failed to get an Invoice URL: '{errorResponse}'");
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred while loading Invoice URL (Store Module): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred while loading Invoice URL: {ex.Message}");
        }
    }

    public async Task CancelInvoice(string invoiceId, bool expired)
    {
        try
        {
            var accessToken = await GetAccessToken();
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var requestData = new
                {
                    subject = expired ? "Order Expired" : "Order Cancelled",
                    note = "Cancelling the invoice " + (expired ? "(Expired)" : "(Cancelled)"),
                    send_to_invoicer = true,
                    send_to_recipient = true
                };
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(requestData);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{PaypalURL}/v2/invoicing/invoices/{invoiceId}/cancel", data);

                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    DiscordUtilities!.SendConsoleMessage($"Failed to cancel Invoice (Store Module): '{errorResponse}'", MessageType.Error);
                    throw new Exception($"Failed to cancel Invoice: '{errorResponse}'");
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred when cancelling an invoice (Store Module): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred when cancelling an invoice: {ex.Message}");
        }
    }

    public async Task SendToInvoicer(string accessToken, string invoiceId)
    {
        try
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

                var requestData = new
                {
                    send_to_invoicer = true
                };
                var json = Newtonsoft.Json.JsonConvert.SerializeObject(requestData);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{PaypalURL}/v2/invoicing/invoices/{invoiceId}/send", data);

                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    DiscordUtilities!.SendConsoleMessage($"Failed to send invoice (Store Module): '{errorResponse}'", MessageType.Error);
                    throw new Exception($"Failed to send invoice: {errorResponse}");
                }
            }
        }
        catch (Exception ex)
        {
            DiscordUtilities!.SendConsoleMessage($"An error occurred when sending an invoice (Store Module): '{ex.Message}'", MessageType.Error);
            throw new Exception($"An error occurred when sending an invoice: {ex.Message}");
        }
    }
}