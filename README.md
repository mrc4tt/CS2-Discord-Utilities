# cs2du.miksen.me — asset branch

Served at https://cs2du.miksen.me/ (nginx on RE, Cloudflare-proxied). Webroot = this branch root.

- `MapImages/*.png` + `map_list.json` — server map thumbnails (`{Server.MapImageUrl}`)
- `API/join.html` — `{Server.JoinUrl}`
- `API/Skins/*.json` — SkinChanger item lists
- `module_versions.json` — module version manifest (CheckVersion)

`map_list.json` is regenerated on deploy from `MapImages/*.png` — do not hand-edit.
Skin IMAGES are not in git (size); served separately on the origin.
