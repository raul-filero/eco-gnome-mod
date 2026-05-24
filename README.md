# Fil-Eco Mod

Mod server para [ECO](https://play.eco/) que exporta los datos del server a un JSON listo para ser consumido por una calculadora web propia. Pensado para el server **VILLA TEDA** (admin: Filero).

> Fork independiente de [Eco Gnome](https://github.com/Eco-Gnome/eco-gnome-mod) (Zangdar & Joridan, MIT). Ver [`NOTICE.md`](./NOTICE.md) para atribución completa.

## Diferencias clave respecto al upstream

- **Coexiste**: namespaces, tipos, comando, config y DLL renombrados — los dos mods pueden estar instalados a la vez en el mismo server.
- **Independiente**: no sincroniza con dominios externos. Por defecto `FilEcoUrl` está vacío; los comandos de sync de precios quedan inactivos hasta que se configure el backend propio en `https://fil-eco.hefaia.com`.
- **Exporta** `fil_eco_data.json` en la raíz del server al arrancar (o con `/FilEco export`).

## Instalación

Compila el `.dll`:

```bash
dotnet restore
dotnet build -c Release
```

DLL output: `bin/Release/net10.0-windows/FilEcoMod.dll`.

Sube `FilEcoMod.dll` y `StoreObject.cs` a `Mods/UserCode/FilEcoMod/` en tu server ECO.

## Comandos chat

### Setup

- `/FilEco export` _(admin)_ — Re-exporta los datos a `fil_eco_data.json`. Se ejecuta automáticamente al arrancar el server.
- `/FilEco registerserver {JoinCode}` _(admin, alias `feserver`)_ — Registra el server en el backend Fil-Eco (requiere backend configurado).
- `/FilEco registeruser {SecretId}` _(alias `feuser`)_ — Registra tu cuenta en este server.

### Web

- `/FilEco open` _(alias `feopen`)_ — Abre la web Fil-Eco (requiere backend).
- `/FilEco join` _(alias `fejoin`)_ — Abre la web y entra a este server.

### Sync tiendas

- `/FilEco syncroom {Context?}` _(alias `fesyncroom`)_ — Actualiza precios de todos los objetos en venta en la sala.
- `/FilEco syncdeed {Context?}` _(alias `fesyncdeed`)_ — Idem para todos los objetos en venta del deed.

## Configuración

Archivo `Configs/FilEco.eco`:

- `FilEcoUrl` — URL del backend Fil-Eco. Default: vacío. Producción: `https://fil-eco.hefaia.com`.
- `FilEcoUrlReverseProxy` — Alias opcional cuando hay un reverse proxy delante.

Mientras `FilEcoUrl` esté vacío, los comandos de sync devuelven el aviso _"backend no configurado"_ pero el `DataExporter` sigue generando el JSON.

## Tab Fil-Eco en stores

Cada `StoreObject` y `WoodShopCartObject` gana un tab **Fil-Eco** con los mismos controles que el oficial (Context, Scope, Sync Tags, Group By, Filter Skills, Sync Prices, Sync Offers, Sync For Sale Area).

**Shift + Click derecho** sobre un store dispara _Sync Prices_ con la configuración actual del tab.

## Licencia

MIT — ver [`NOTICE.md`](./NOTICE.md).
