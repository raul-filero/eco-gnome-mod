# Filero Gnome Mod

Mod server para [ECO](https://play.eco/) que exporta los datos del server a un JSON listo para ser consumido por una calculadora web propia. Pensado para el server **VILLA TEDA** (admin: Filero).

> Fork independiente de [Eco Gnome](https://github.com/Eco-Gnome/eco-gnome-mod) (Zangdar & Joridan, MIT). Ver [`NOTICE.md`](./NOTICE.md) para atribución completa.

## Diferencias clave respecto a Eco Gnome oficial

- **Coexiste**: namespaces, tipos, comando, config y DLL renombrados — los dos mods pueden estar instalados a la vez en el mismo server.
- **Independiente**: no sincroniza con `eco-gnome.com`. Por defecto `FileroGnomeUrl` está vacío; los comandos de sync de precios quedan inactivos hasta que se configure un backend propio.
- **Exporta** `filero_gnome_data.json` en la raíz del server al arrancar (o con `/FileroGnome export`).

## Instalación

Compila el `.dll`:

```bash
dotnet restore
dotnet build -c Release
```

DLL output: `bin/Release/net10.0-windows/FileroGnomeMod.dll`.

Sube `FileroGnomeMod.dll` y `StoreObject.cs` a `Mods/UserCode/FileroGnomeMod/` en tu server ECO.

## Comandos chat

### Setup

- `/FileroGnome export` _(admin)_ — Re-exporta los datos a `filero_gnome_data.json`. Se ejecuta automáticamente al arrancar el server.
- `/FileroGnome registerserver {JoinCode}` _(admin, alias `fgserver`)_ — Registra el server en el backend Filero Gnome (requiere backend configurado).
- `/FileroGnome registeruser {SecretId}` _(alias `fguser`)_ — Registra tu cuenta en este server.

### Web

- `/FileroGnome open` _(alias `fgopen`)_ — Abre la web Filero Gnome (requiere backend).
- `/FileroGnome join` _(alias `fgjoin`)_ — Abre la web y entra a este server.

### Sync tiendas

- `/FileroGnome syncroom {Context?}` _(alias `fgsyncroom`)_ — Actualiza precios de todos los objetos en venta en la sala.
- `/FileroGnome syncdeed {Context?}` _(alias `fgsyncdeed`)_ — Idem para todos los objetos en venta del deed.

## Configuración

Archivo `Configs/FileroGnome.eco`:

- `FileroGnomeUrl` — URL del backend Filero Gnome (calculadora web). **Default: vacío.**
- `FileroGnomeUrlReverseProxy` — Alias opcional cuando hay un reverse proxy delante.

Mientras `FileroGnomeUrl` esté vacío, los comandos de sync de precios devuelven el aviso _"backend no configurado"_ pero el `DataExporter` sigue generando el JSON.

## Tab Filero Gnome en stores

Cada `StoreObject` y `WoodShopCartObject` gana un tab **Filero Gnome** con los mismos controles que el oficial (Context, Scope, Sync Tags, Group By, Filter Skills, Sync Prices, Sync Offers, Sync For Sale Area).

**Shift + Click derecho** sobre un store dispara _Sync Prices_ con la configuración actual del tab.

## Licencia

MIT — ver [`LICENSE`](./LICENSE) (si existe en el upstream) y [`NOTICE.md`](./NOTICE.md).
