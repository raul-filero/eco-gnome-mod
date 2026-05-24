# NOTICE

Fil-Eco Mod es un fork independiente derivado de **Eco Gnome Mod**.

## Atribución original

- **Proyecto base:** [eco-gnome-mod](https://github.com/Eco-Gnome/eco-gnome-mod)
- **Autores originales:** Zangdar (`#zangdar1111`), Joridan (`#joridan`)
- **Licencia:** MIT
- **Commit base:** `a7e2e78` (2026-05-05)

## Diferencias respecto al original

Este fork ha sido renombrado por completo para poder coexistir en el mismo server ECO con el mod oficial sin conflictos de namespace ni de comando:

- Namespace `EcoGnomeMod` → `FilEcoMod`
- Tipos `EcoGnome*` → `FilEco*`
- Enums `OfferType` / `GroupBy` / `YesNo` → `FilEcoOfferType` / `FilEcoGroupBy` / `FilEcoYesNo`
- Comando `/EcoGnome` → `/FilEco` (+ aliases `fe*`)
- Config `Configs/EcoGnome.eco` → `Configs/FilEco.eco`
- Export `eco_gnome_data.json` → `fil_eco_data.json`
- DLL `EcoGnomeMod.dll` → `FilEcoMod.dll`
- Sin backend por defecto (`FilEcoUrl=""`); los comandos de sync requieren backend propio configurado en `https://fil-eco.hefaia.com`.

## Componentes derivados

- `partial class StoreObject` / `partial class WoodShopCartObject` (in `StoreObject.cs`): copyright original Strange Loop Games (parte del juego ECO).
- Resto del código en este repositorio: portado y modificado a partir del original MIT de Zangdar & Joridan.

## Licencia

Este fork mantiene la licencia MIT del original. Ver `LICENSE` para el texto completo.
