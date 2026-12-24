# エーツ・ハッダアット・トーヴ・ヴァーラー

**3D教育RPG・日本語版｜일본어 3D 교육 RPG**　·　Beta 0.2　·　Unity　·　Apple Silicon Mac

水車の落差を半分にすると、取り出せる仕事はどう変わる？　世界樹を旅しながら、気になったことを調べ、条件を変えて試し、最後は自分が先生になって妖怪に教えます。間違えた問題は、次の冒険の手がかりとして「誤答ノート」に残ります。

물레방아의 낙차를 절반으로 줄이면 얻을 수 있는 일의 양은 어떻게 달라질까? 세계수를 여행하며 궁금한 것을 찾고, 조건을 바꿔 실험한 뒤, 직접 선생님이 되어 요물에게 설명합니다. 틀린 문제는 오답노트에 남아 다음 모험의 단서가 됩니다.

[復元ファイル · 복구 파일](https://github.com/mibaondagithub/WorldTree/releases/tag/recovery-iq-nomusic-01)　·　[遊び方 · 플레이 가이드](docs/beta/INQUIRY_PLAY.md)　·　[開発の歩み · 개발 이력](docs/lineage/README.md)　·　[検証記録 · 검증 기록](docs/verification/iq-nomusic-01/RESTORE.md)

![風の谷で水車を見つけた鈴ギツネ · 바람의 골짜기에서 물레방아를 만난 방울여우](docs/verification/iq-nomusic-01/00-field.png)

## 最初の探究 ｜ 첫 번째 탐구

ホームで **「風の谷ではじめる」→「探究」** を選ぶと、水車を調べられます。WASD キーか画面左のスティックで移動し、右側をドラッグして視点を変えます。

홈에서 **「風の谷ではじめる」→「探究」** 를 선택하면 물레방아를 조사할 수 있습니다. WASD 키나 화면 왼쪽 스틱으로 이동하고 오른쪽을 드래그해 시점을 바꿉니다.

| 万象の瞳 | 知の共鳴 | 世界樹研究所 | 逆授業 |
|:---:|:---:|:---:|:---:|
| ![観察 · 관찰](docs/verification/iq-nomusic-01/03-vision.png) | ![検索 · 검색](docs/verification/iq-nomusic-01/06-results.png) | ![実験 · 실험](docs/verification/iq-nomusic-01/11-bars.png) | ![逆授業 · 역수업](docs/verification/iq-nomusic-01/15-taught.png) |
| 水車を観察する<br>물레방아를 관찰한다 | 教材から根拠を探す<br>교재에서 근거를 찾는다 | 二つの条件を比べる<br>두 조건의 결과를 비교한다 | 妖怪に説明する<br>요물에게 설명한다 |

**「学びの枝を選ぶ」→「この章を読む」→「探究する」** から別の分野へ。6つの大分類に42分野、各分野に8つの章があります。336章のどこからでも、その分野の代表的な探究に進めます。本編は1,008問、序章は12問です。

**「学びの枝を選ぶ」→「この章を読む」→「探究する」** 에서 다른 분야를 선택하세요. 6개 대분류에 42개 분야가 있고 분야마다 8개 장이 있습니다. 336개 장 어디서든 해당 분야의 대표 탐구로 이어집니다. 본편에는 1,008문항, 서장에는 12문항이 있습니다.

## Macで遊ぶ ｜ Mac에서 플레이하기

Apple Silicon Mac と Python 3.9 以上を用意してください。初回のダウンロードにはインターネット接続が必要です。ゲームの起動に Unity や Orca は不要です。すぐに遊ぶ場合は、次の手順で Mac アプリとローカル AI を復元します。

Apple Silicon Mac과 Python 3.9 이상이 필요합니다. 처음 내려받을 때는 인터넷 연결이 필요합니다. 플레이할 때는 Unity나 Orca가 필요 없습니다. 아래 명령으로 Mac 앱과 로컬 AI를 함께 복원할 수 있습니다.

```bash
git clone https://github.com/mibaondagithub/WorldTree.git
cd WorldTree
bash Restore.command --groups core models
bash Play.command
```

| 目的 ｜ 목적 | コマンド ｜ 명령 |
|---|---|
| 保存教材だけで遊ぶ ｜ 저장된 교재로 플레이 | `bash Restore.command --groups core` |
| iOS プロジェクトと参考資料も復元する ｜ iOS 프로젝트와 참고자료까지 복원 | `bash Restore.command` |
| 全ファイルを検証する ｜ 전체 복원 후 파일 검사 | `bash Restore.command --verify` |
| 次回から起動する ｜ 다음부터 바로 실행 | `bash Play.command` |

- **日本語**　全体で約3.1 GB、分割ファイルは21個です。空き容量は自動復元で7 GB、手動で9 GB以上が目安です。途中で中断したら同じコマンドを実行してください。内容の異なる既存ファイルは上書きしません。アプリと `Builds/Dev/Inquiry` は同じプロジェクト内に置いてください。
- **한국어**　전체 다운로드는 분할 파일 21개, 약 3.1GB입니다. 자동 복원 시 7GB, 수동 복원 시 9GB 이상 여유 공간을 권장합니다. 중단되면 같은 명령을 다시 실행하세요. 내용이 다른 기존 파일은 덮어쓰지 않습니다. 앱과 `Builds/Dev/Inquiry`는 같은 프로젝트 안에 두세요.

<details>
<summary>ブラウザーから手動で入手する ｜ 브라우저로 직접 내려받기</summary>

[main の ZIP · 최신 소스 ZIP](https://github.com/mibaondagithub/WorldTree/archive/refs/heads/main.zip)　·　[Release](https://github.com/mibaondagithub/WorldTree/releases/tag/recovery-iq-nomusic-01)　·　[SHA-256](Tools/Recovery/SHA256SUMS)

ZIP を展開し、`Restore.command` と同じ階層に `RecoveryParts` フォルダーを作ります。上記のリリースから `WorldTree-*.part*` を21個すべて入れ、プロジェクトのルートで `bash Restore.command` を実行してください。開発履歴も必要な場合は Git でクローンします。

ZIP을 풀고 `Restore.command` 옆에 `RecoveryParts` 폴더를 만드세요. 위 릴리스에서 `WorldTree-*.part*` 21개를 모두 받아 그 폴더에 넣은 뒤, 프로젝트 최상위에서 `bash Restore.command`를 실행하세요. 개발 이력까지 받으려면 Git으로 복제하세요.

| グループ ｜ 묶음 | 分割数 ｜ 파일 수 | 内容 ｜ 내용 |
|---|---:|---|
| `core` | 2 | Mac アプリ、Python 3.12.14、推論環境と索引 ｜ Mac 앱, Python 3.12.14, 추론 환경과 색인 |
| `models` | 15 | E5、CLIP、Qwen3-VL 2B のモデル関連ファイル7点 ｜ E5, CLIP, Qwen3-VL 2B 모델 관련 파일 7개 |
| `ios` | 3 | 署名設定を含まない Xcode プロジェクト ｜ 서명 설정을 제외한 Xcode 프로젝트 |
| `extra` | 1 | 技術白書、学習ガイド、問題集、教育課程のグラフ ｜ 기술 백서, 학습 가이드, 문제집, 교육과정 그래프 |

</details>

## AIの役割 ｜ AI의 역할

**「端末 AI」** は Mac 上のモデルがその場で処理した結果です。**「保存資料」** では収録済みの教材と手動操作で進めます。AI は資料の検索や条件の提案、説明の読み取りを担当し、実験結果の数値はゲーム側が計算します。守護霊への自由質問は、別途 Apple のオンデバイスモデルの利用状況に左右されます。

**「端末 AI」** 는 Mac의 모델이 요청을 실시간으로 처리한 결과입니다. **「保存資料」** 에서는 저장된 교재와 수동 조작으로 진행합니다. AI가 자료 검색, 실험 조건 제안, 설명 해석을 맡고 게임이 실험 결과의 수치를 계산합니다. 수호령에게 자유롭게 질문하는 기능은 별도로 Apple 기기 내 모델의 지원 여부에 따라 달라집니다.

[モデルと判定方法 · 모델과 판정 방식](docs/beta/INQUIRY_MODEL.md)　·　[比較実験 · 비교 실험](docs/verification/iq-all42-05/comparison/results.md)　·　[42分野の検証表 · 42개 분야 검증표](docs/beta/INQUIRY_42.md)

## 開発と検証 ｜ 개발과 검증

[Assets](Assets) · [FirstWalk.unity](Assets/Scenes/FirstWalk.unity) · [Curriculum](Curriculum) · [Services](Services) · [Unity 6000.7.0f1](ProjectSettings/ProjectVersion.txt) · [ビルド元 · 빌드 기준 1485688](https://github.com/mibaondagithub/WorldTree/commit/1485688e2d7752198de2cfe684f35d74daa74f52)

Mac で水車の探究をオフラインで検証しました。保存教材と端末 AI の両方でフィールドに戻るところまで確認しています。iOS 版は `Builds/Beta/iq-nomusic-01/iOS/Unity-iPhone.xcodeproj` から開けます。実機での署名、インストール、タッチ操作は未検証です。

Mac에서 물레방아 탐구를 오프라인으로 검증했습니다. 저장형과 기기 내 AI 모두 탐구를 마치고 필드에 돌아오는 과정까지 확인했습니다. iOS용 프로젝트는 `Builds/Beta/iq-nomusic-01/iOS/Unity-iPhone.xcodeproj`에서 열 수 있습니다. 실물 iPad 서명, 설치, 터치 조작은 미검증입니다.

<details>
<summary>テストと再ビルド ｜ 테스트와 다시 빌드하기</summary>

全体を復元し、ソースに未コミットの変更がない状態で実行します。ビルドには Unity の macOS・iOS モジュールと Xcode を用意し、新しいビルド名を指定してください。

전체 복원 후 소스에 커밋하지 않은 변경이 없는 상태에서 실행합니다. 빌드하려면 Unity의 macOS·iOS 모듈과 Xcode를 준비하고 새 빌드 이름을 지정하세요.

```bash
python3 -B Tools/check.py
python3 -B Tools/Recovery/audit.py
python3 -B Tools/bind_trails.py
python3 -B Tools/inquiry_book.py --check
Builds/Dev/Inquiry/runtime/bin/python -I -B Tools/inquiry_runtime.py --faults
bash Tools/test-inquiry.sh
bash Tools/test-inquiry-bytes.sh iq-nomusic-01
python3 -B -m unittest discover -s Tests/QA
bash Tools/build-beta-mac.sh my-build-01
bash Tools/export-beta-ipad.sh my-build-01
```

</details>

## 収録範囲 ｜ 수록 범위

開発時の345コミットと Orca の作業記録、モデル実験、検証資料を収録しています。過去の文書には当時の仕様やビルド先が記載されています。現行版の復元にはこのページを参照してください。音楽、発表資料、PV、個人の認証情報、学習履歴、セーブデータは含みません。効果音はクリック音と足音のみです。過去の実行ファイルと Unity キャッシュは必要に応じて再ビルドしてください。

개발 커밋 345개와 Orca 작업 기록, 모델 실험 및 검증 자료를 담았습니다. 과거 문서에는 당시 사양과 빌드 경로가 남아 있습니다. 현재 버전은 이 페이지를 기준으로 복원하세요. 음악, 발표자료, PV, 개인 인증 정보, 학습 이력과 세이브는 포함하지 않습니다. 클릭과 발걸음 효과음만 남겼습니다. 이전 실행 파일과 Unity 캐시는 필요할 때 다시 빌드하세요.

素材やモデルを再利用する際は、それぞれの利用条件をご確認ください。<br>
소재와 모델을 재사용할 때는 각 자료의 이용 조건을 확인하세요.

[素材の出典 · 에셋 출처](docs/beta/ASSETS.md)　·　[ライセンス · 라이선스](Assets/StreamingAssets/Licenses/)
