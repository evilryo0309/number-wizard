# Number Wizard

> A 2017 Unity practice game, remade in 2026 as a small browser game: think of a number from 1 to 1000 and the computer finds it.

**[在瀏覽器裡玩](https://evilryo0309.github.io/demos/number-wizard/)** · [Play in English](https://evilryo0309.github.io/demos/number-wizard/?lang=en) · [作品頁 Work page](https://evilryo0309.github.io/work/first-steps-in-unity/) · [自己跑 Run it yourself](#自己跑)

2017 年上 Unity 課時做的第一個練習，2026 年重做成瀏覽器小遊戲。玩法一樣：你在心裡想一個 1 到 1000 的數字，電腦每次猜剩下範圍的正中間，最多十次就猜到。原作只在 Unity 的 Console 視窗印文字，現在有畫面，手機也能玩。

![電腦一次砍掉一半的數字，琥珀色是剩下的範圍](docs/play.gif)

## 玩法

- 手機：按畫面上的「比它小」、「比它大」和「就是它」。直拿、橫拿都能玩。
- 電腦：方向鍵 ↓ 是比它小，↑ 是比它大，Enter 是猜中。滑鼠也可以。M 鍵關掉聲音。
- 琥珀色是剩下的數字，白色指針是現在這一猜。
- 系統設定「減少動態」時，沒有碎片和轉場。

## 和 2017 年的版本差在哪

左邊是原作的畫面，一片黑，因為它的文字都在編輯器裡。右邊是重做的版本。

![原作和重做的畫面](docs/before-after.png)

| | 2017 | 2026 |
| --- | --- | --- |
| Unity | 2020.3.3f1 | 6000.7.1f1 (Unity 6.7 LTS) |
| 在哪裡玩 | Unity 編輯器的 Console 視窗 | 瀏覽器，手機和電腦 |
| 說明裡的最大數字 | 寫成 1001 | 1000 |
| 一直回答「比它大」 | 永遠重複問 1000 | 告訴你沒有數字符合這些回答 |
| 規則的測試 | 沒有 | 有，不用打開 Unity 編輯器的視窗 |

原作留在這個 repo 的歷史裡，最後一個 commit 是 [`cdd731d`](https://github.com/evilryo0309/number-wizard/tree/cdd731d460b82a060e2e13b771aa5ddc47409ae3)。

## 程式怎麼分

| 資料夾 | 內容 | 用到 Unity 嗎 |
| --- | --- | --- |
| `Assets/Kit/Core` | 可以重用的規則：曲線、圖形、按鈕、聲音合成 | 沒有 |
| `Assets/Kit/Unity`、`Assets/Kit/Web` | 可以重用的外層：畫圖、觸控、播放、網頁建置 | 有 |
| `Assets/NumberWizard/Rules` | 這個遊戲的規則：怎麼猜、每個畫面有哪些按鈕、文字 | 沒有 |
| `Assets/NumberWizard/View` | 把規則畫到螢幕上 | 有 |
| `tools` | 測試、建置、自動試玩 | |

沒有用到 Unity 的資料夾在 `.asmdef` 設了 `noEngineReferences`，不小心用到就編譯不過。

## 自己跑

需要 Unity 6000.7.1f1 加 Web Build Support、Unity CLI (`winget install Unity.CLI`)、Node.js 22 以上和 Chrome。全部在背景執行，不會跳出視窗。

```sh
node tools/unity-web.mjs check .            # 需要的東西都裝好了嗎
node tools/unity-web.mjs test .             # 規則和畫面的測試
node --test "tools/test/*.test.mjs"         # 工具和素材清單的測試
node tools/unity-web.mjs build . ../web     # 做出網頁版
node tools/play.mjs ../web                  # 用觸控玩到電腦猜中，再玩到沒有數字符合
node tools/play.mjs ../web --keys           # 換成鍵盤再玩一次
```

`../web` 是靜態檔案，放到任何網站的任何子路徑都能玩。網址加 `?lang=en` 會換成英文。

有次數限制的版本在 [number-wizard-ui](https://github.com/evilryo0309/number-wizard-ui)。

## In English

The first practice game from a Unity course, made in 2017 and remade in 2026. The game is the same: think of a number from 1 to 1000, answer higher or lower, and the computer finds it by halving what is left. The original only printed text in the Unity editor. This one has a screen, runs in a browser on a phone held either way or on a computer, and says so when no number fits your answers. The rules live in assemblies that cannot reference Unity. Add `?lang=en` to the address to play in English.

## 致謝 Credits

原作是跟著 GameDev.tv 的 [The Complete Unity Developer](http://gdev.tv/cudgithub) 課程做的。課程的授權聲明在 [CREDITS.md](CREDITS.md)，每個素材的來源和授權在 [ASSETS.md](ASSETS.md)。

The original was made while taking [The Complete Unity Developer](http://gdev.tv/cudgithub) by GameDev.tv. The course's licence notice is in [CREDITS.md](CREDITS.md), and the source and licence of every asset is in [ASSETS.md](ASSETS.md).
