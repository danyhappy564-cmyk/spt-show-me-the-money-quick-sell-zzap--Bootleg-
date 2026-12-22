<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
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

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

3.0.0 이전의 자세한 기록은 [`changelog/DETAILS.md`](changelog/DETAILS.md)에 있습니다.

# Show Me The Money: Quick Sell

단축키를 누른 채 아이템을 클릭하면 바로 파는 모드입니다. Show Me The Money의 추가 모드입니다.

**현재 기준 SPT 5.0** · **Show Me The Money 3.0.0 필요**

SPT 4.1을 쓰시면 [이전 판(fix1)](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-quick-sell-zzap--Bootleg-/releases/tag/fix1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-quick-sell-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [swiftxp-hub/spt-show-me-the-money-quick-sell](https://github.com/swiftxp-hub/spt-show-me-the-money-quick-sell)

## 쓰는 법

창고에서 **Q**를 누른 채 아이템을 클릭합니다.

| 클릭 | 하는 일 |
|---|---|
| 왼쪽 | 가장 비싸게 사 주는 상인에게 팔기 |
| 오른쪽 | 플리마켓에 올리기 |
| 가운데 | 상인과 플리 중 더 비싼 쪽에 팔기 |

확인 창 없이 바로 팔리므로 아이템을 잘 보고 누르십시오.

## F12 설정

| 항목 | 기본 |
|---|---|
| Enable plug-in | 켜짐 |
| Quick-sell key | Q |
| Enable trader quick-sell (왼쪽 클릭) | 켜짐 |
| Enable flea market quick-sell (오른쪽 클릭) | 켜짐 |
| Enable best trade quick-sell (가운데 클릭) | 켜짐 |
| Sell to trader(s) if no flea slots left: 플리 자리가 없으면 상인에게 팔기 | 꺼짐 |
| Allow any number of offers at the flea market: 플리 매물 수 제한 무시 | 꺼짐 |
| Do not sell items which are found in raid: 레이드에서 찾은 물건은 안 팔기 | 꺼짐 |
| Force sell found in raid items key: 위 항목을 켰을 때도 파는 키 | Q + 왼쪽 Alt |

## 설치

`ShowMeTheMoney-QuickSell-3.0.0.zip`을 SPT 폴더에 풉니다(`BepInEx\plugins\com.swiftxp.spt.showmethemoney.quicksell\`).

## 빌드

Show Me The Money 본체를 먼저 Release로 빌드합니다. 이 프로젝트는 그 DLL을 참조합니다.

```
dotnet build Sources/Client -c Release
```

본체 DLL은 옆 폴더 `spt-show-me-the-money-zzap--Bootleg-`의 빌드 결과에서 찾습니다. 다른 곳에 있으면
`-p:ShowMeTheMoneyPluginPath=...`로 알려 줍니다. 게임 설치는 필요 없습니다. 결과는 `release/ShowMeTheMoney-QuickSell-<버전>.zip`입니다.

## 라이선스

원작 SwiftXP, MIT. [LICENSE.md](LICENSE.md) 참고.
