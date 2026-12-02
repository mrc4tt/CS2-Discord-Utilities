# Manage Roles and Permissions

Keeps Discord roles and in game admin permissions in sync for linked players. Give someone a Discord role and they gain the mapped admin flag in game, and the reverse.

## Settings

| Key | What it does |
| --- | --- |
| `Role To Permission` | Maps a Discord role to the admin flags a linked player gets in game while they hold it. |
| `Permission To Role` | Maps an in game admin flag to a Discord role the linked member gets. |
| `Remove Roles On Permission Loss` | Removes the Discord role when the player loses the mapped permission. |
| `Remove Permissions On Role Loss` | Removes the in game permission when the member loses the mapped role. |

## Notes

- Only linked players are affected, since the mapping needs both identities.
- The removal switches decide whether the sync is one way (grant only) or two way (grant and revoke). Turn both on for a strict mirror.
