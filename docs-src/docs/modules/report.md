# Report

Players report rule breakers from in game. The report is posted to a Discord channel with action buttons so admins can mark it solved, open the reported player's stats, or see their punishments, without leaving Discord.

## What a player does

A player runs a report command in game, picks a reason (from your list or a custom one), and the report is sent to Discord. Reports can expire, have a per player cooldown, and be blocked for players carrying an unreportable flag.

<figure markdown="span">
  ![Report in Discord with action buttons](../images/report.png){ .screenshot }
  <figcaption>A report with the Mark as solved and Search Player Stats buttons.</figcaption>
</figure>

## Key settings

| Key | What it does |
| --- | --- |
| `Channel ID` | Channel the reports are posted to. |
| `Report Commands` | Chat commands that open a report. |
| `Reports List Commands` | Commands that list open reports in game. |
| `Allow Ingame Reports List` | Lets admins view open reports in game. |
| `Report Command Method` | How the report is entered (menu or chat). |
| `Report Reasons` | The preset reasons offered. |
| `Custom Reason Minimum Length` | Minimum length for a free text reason. |
| `Allow Self Report` | Whether a player can report themselves. |
| `Report Expiration` | How long a report stays open. |
| `Report Cooldown` | Per player cooldown between reports. |
| `Anti Report Spam` | Blocks repeated identical reports. |
| `Admin Flag` | Flag required to handle reports. |
| `Unreportable Flag` | Players with this flag cannot be reported. |
| `Blocked Words In Reason` | Words stripped or blocked in the reason. |
| `Send Message To Sender On Solved` | Tells the reporter when their report is solved. |

## Buttons

The report message carries buttons you can turn on or off: an **Admin** action button, a **Player Stats** button and a **Player Punishments** button, each with its own text, colour and emoji. Admin actions are gated by **Admin Roles ID**.

## Embeds

Uses the shared [embed shape](../configuration.md#embed-shape) for the report itself and for the solved, expired and button reply embeds. All text runs through [placeholders](../placeholders.md).
