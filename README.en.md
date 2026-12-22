<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** swiftxp-hub (4.1 port reference: mattpsvreis)
- **Original Repository:** spt-show-me-the-money-quick-sell
- **Original Link:** https://github.com/swiftxp-hub/spt-show-me-the-money-quick-sell
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

Detailed notes from before 3.0.0 are in [`changelog/DETAILS.md`](changelog/DETAILS.md) (Korean).

# Show Me The Money: Quick Sell

Hold a key and click an item to sell it on the spot. An add-on for Show Me The Money.

**Built for SPT 5.0** · **Needs Show Me The Money 3.0.0**

On SPT 4.1, use the [previous release (fix1)](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-quick-sell-zzap--Bootleg-/releases/tag/fix1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-quick-sell-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [swiftxp-hub/spt-show-me-the-money-quick-sell](https://github.com/swiftxp-hub/spt-show-me-the-money-quick-sell)

## How to use

Hold **Q** and click an item in your stash.

| Click | What it does |
|---|---|
| Left | Sells to the trader that pays the most |
| Right | Lists the item on the flea market |
| Middle | Sells to the better of the two, trader or flea |

There is no confirmation window, so check the item before you click.

## F12 settings

| Setting | Default |
|---|---|
| Enable plug-in | on |
| Quick-sell key | Q |
| Enable trader quick-sell (left click) | on |
| Enable flea market quick-sell (right click) | on |
| Enable best trade quick-sell (middle click) | on |
| Sell to trader(s) if no flea slots left | off |
| Allow any number of offers at the flea market | off |
| Do not sell items which are found in raid | off |
| Force sell found in raid items key: sells them even with the setting above on | Q + Left Alt |

## Installation

Unpack `ShowMeTheMoney-QuickSell-3.0.0.zip` into your SPT folder (`BepInEx\plugins\com.swiftxp.spt.showmethemoney.quicksell\`).

## Build

Build Show Me The Money as Release first. This project references its DLL.

```
dotnet build Sources/Client -c Release
```

The DLL is looked up in the neighbouring folder `spt-show-me-the-money-zzap--Bootleg-`. If yours is elsewhere, pass
`-p:ShowMeTheMoneyPluginPath=...`. No game install is needed. The result is `release/ShowMeTheMoney-QuickSell-<version>.zip`.

## License

Original by SwiftXP, MIT. See [LICENSE.md](LICENSE.md).
