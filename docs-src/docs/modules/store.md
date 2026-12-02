# Store

A store that takes real payments through PayPal and tracks orders. Players create an order, pay through a PayPal invoice, and the order moves through its states (created, sent, paid, cancelled, expired) with a Discord message at each step.

!!! warning "This module handles real money"
    The Store uses live PayPal invoicing. Test with PayPal sandbox first (`Live Mode` off), and keep your PayPal credentials secret.

## Requirements

- A PayPal application, for the `Client ID` and `Secret`.
- Its own database (configured under the module's `Database Connection`), separate from the core plugin's database.

## Key settings

| Key | What it does |
| --- | --- |
| `Live Mode` | Off uses PayPal sandbox, on takes real payments. |
| `Currency` | The order currency. |
| `PayPal Account` | `Client ID` and `Secret` from your PayPal app. |
| `Database Connection` | The store's own MySQL database. |
| `Invoice Data` | Your business details printed on the invoice (name, email, tax id, website, logo and so on). |
| `Invoice Lifetime` | How long an unpaid invoice stays valid. |
| `Servers List` / `Actual Server` | The servers in the setup and which one this is. |
| `Response Server` | For multi server setups, the single server that answers the Discord interactions. |
| `Allow Unlinked Users To Create Orders` | Whether a player must be linked first. |
| `Messages List` / `Log Messages` | Order messages and logging. |

## Order flow

The `Response Embeds` cover each step: order created, sent, paid, cancelled, failed, already created, not linked, and a confirm purchase prompt. The log messages (`When Order Created`, `When Order Paid`, and so on) post to your log channel as the order changes state.
