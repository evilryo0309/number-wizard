# Number Wizard

> A Unity console practice in C# where the computer guesses your number between 1 and 1000 by binary search.

Unity 入門練習。2021 年 4 月提交到 GitHub,`.meta` 檔記錄的檔案建立時間是 2017 年 12 月。玩家在心裡想一個 1 到 1000 的數字,電腦用二分搜尋來猜。

## 內容

- 整個遊戲只有一個腳本 `Assets/NumberWizard.cs`,訊息用 `print` 輸出到 Unity 的 Console 視窗。
- 上方向鍵表示數字比猜測大,下方向鍵表示比較小,Enter 表示猜中。
- 第一次固定猜 500,之後每次取上下界的中間值 `(min + max) / 2`。
- 猜中後遊戲重新開始。

## 學到的東西

- `MonoBehaviour` 的 `Start` 與 `Update`。
- 用 `Input.GetKeyDown` 讀鍵盤輸入。
- 二分搜尋。

## 技術

Unity 2020.3.3f1、C#。

## 執行方式

1. 用 Unity 2020.3.3f1 開啟專案資料夾。
2. 開啟 `Assets/Main.unity`。
3. 按 Play,然後看 Console 視窗的訊息。

有按鈕介面的版本在 [number-wizard-ui](https://github.com/evilryo0309/number-wizard-ui)。
