# Event Notifications

Posts server events to Discord. Each event type is independent: turn it on, give it a channel, and set its embed.

<figure markdown="span">
  ![Connect and disconnect notifications in Discord](../images/event-notifications.png){ .screenshot }
  <figcaption>Connect and disconnect notifications.</figcaption>
</figure>

## Events

| Event | Posts when |
| --- | --- |
| `Player Connect` | A player joins. |
| `Player Disconnect` | A player leaves. |
| `Player Death` | A player dies. |
| `Map Changed` | The map changes. |
| `Map End` | The map ends. |
| `Match End Stats` | A match ends, with end of map stats. |

## Per event settings

Each event block has:

| Key | What it does |
| --- | --- |
| `Enabled` | Turns this event on. |
| `Channel ID` | Channel it posts to. |
| `Disable On Map Change` | For the frequent events, stops posting around a map change to avoid spam. |
| embed | The embed for this event, shared [embed shape](../configuration.md#embed-shape). |

Embed text runs through [placeholders](../placeholders.md), so player and server tokens resolve in the notification.

!!! note
    `Player Connect`, `Player Disconnect` and `Player Death` can be noisy on a busy server. Point them at a dedicated channel and use `Disable On Map Change` where you want quieter output.
