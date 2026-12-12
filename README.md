# TN_Zip_for_LabVIEW

パスワード付きZIPファイルの作成および解凍ライブラリです。
内部実装には SharpZipLib を使用しています。

## 機能

- パスワード付きZIPファイルの作成
- パスワード付きZIPファイルの解凍
- LabVIEWの.NET Invoke NodeでC#作成のライブラリを実行

## 環境

- .NET Framework 4.8
- LabVIEW 2020以降

## LabVIEWで使う場合

LabVIEWディレクトリの中にあるファイルを使います。システムの一部として使う場合はLabVIEWディレクトリごとコピーして、lvlibを使いたいLabVIEWプロジェクトに入れます。LabVIEWディレクトリの名前は変えても問題ありません。

## LabVIEWサブVI

- Create ZIP File with Password.vi :   パスワードつきzipの作成。
- Extract ZIP File with Password.vi :  パスワードつきzipの解凍。

## トラブルシューティング

### Error 1172

Githubからdllをダウンロードした場合、Windowsの機能でファイルをブロックすることがあります。

ブロックの解除
1. LabVIEWを閉じる
2. dllで右クリック
3. プロパティを選ぶ
4. 全般タブの下のほうでロックされている旨のメッセージがある場合は解除する。
5. OKを押す

これをすべてのdllで行い、LabVIEWを再度開きます。
