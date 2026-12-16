# 전 분야판 0.2 인도와 재현

게임 제목은 「エーツ・ハッダアット・トーヴ・ヴァーラー」다. 표시에 쓰는 값은 [Beta.cs](../../Assets/Core/Beta.cs)의 `Title`, 앱 판본은 `Version`에 있다. Mac과 iOS는 같은 [게임 장면](../../Assets/Scenes/FirstWalk.unity)을 사용한다. `Builds/iPad-Smoke`와 `Assets/DeviceCheck.unity`는 별도 구체 시험에 속한다.

[Mac 앱](../../Builds/Beta/0.2-101d2ef/Mac/WorldTree.app) · [일본어 조작법](PLAY_02_JA.md) · [여덟 여정](TOURS_02.md) · [시연 순서](DEMO_02_JA.md) · [기기별 결과](QA_02.md) · [작업 기록](STATUS.md)

## 인도본 열기

1. 이 Mac의 주 저장소에서 [WorldTree.app](../../Builds/Beta/0.2-101d2ef/Mac/WorldTree.app)을 연다. Apple Silicon용 로컬 서명 앱이다. 두 판은 표시 이름과 앱 식별자가 같다. 0.1이 열린 상태에서는 [0.2 새 창 열기](../../Builds/Beta/0.2-101d2ef/Play-0.2.command)를 한 번 실행한다. 이 도구는 커밋·판본·로컬 서명을 확인한 뒤 지정한 경로에서 새 창을 연다. 이미 0.2를 플레이하고 있다면 그 창의 책갈피를 쓰자. 별도 창들은 한 개의 책갈피를 공유한다. 「学びの枝を選ぶ」→「さがす」→「機会費用」로 경제학에서 시작해 본다. 계곡 산책은 「風の谷ではじめる」다.
2. 본편을 떠날 때 「記録」→「この端末にしおりを保存」→「保存する」로 한 개의 책갈피를 저장한다. 다음에는 타이틀의 「しおりから再開」를 누른다. 책갈피를 교체하기 전에 새 기록과 기존 기록의 수치를 확인한다. 서장 진척과 쓰던 질문은 보존하지 않는다.
3. [시뮬레이터 열기](../../Tools/open-simulator.command)는 이 프로젝트의 전용 iPad 가상 기기에 설치된 앱을 시작한다. Mac의 책갈피와 분리되어 있다. 세로 테두리에 가로로 보이면 해당 창에서 ⌘→를 누른다. 시뮬레이터의 모델 사용 가능 여부는 Mac과 다르다.
4. [오프라인 안내서](../../Builds/Beta/0.2-101d2ef/Evidence/index.html)는 한국어와 일본어를 전환할 수 있다. 학문과 높이, 분야 번호·이름·문항 일부를 검색하고 다리 반대편 단원까지 살펴볼 수 있다. 한국어 단원 제목으로도 찾을 수 있다. 「일곱 편지」에서 [한 이야기의 여섯 학문](TOURS_02.md#편지-한-통으로-시작하기)을 열고, 분야마다 한 문제를 맞히면 두 답장과 결말을 한국어와 일본어로 읽을 수 있다. 목록의 사진은 긴 도보 시험에서 각 분야를 지나며 찍었다. 실제 촬영 높이에 따라 사진에서 해당 단원을 열 수 있다. 「여기서 다른 단원까지 길 찾기」로 산길·다리 또는 산길·전이문 경로를 비교한다. 안내서에서 산길 1,008문항과 서장 12문항을 풀 수 있다. 틀린 문제는 「오답 다시 풀기」로 찾아볼 수 있다. 선택은 한 탭에서만 유지되고 페이지를 새로 고치면 사라진다. 게임이나 책갈피에 전달하지 않는다. 영상에는 게임의 실제 음악과 화면이 담겼다. [한일 발표 자료 압축본](../../Builds/Beta/0.2-101d2ef/index-presentation.zip)은 폴더를 모두 풀고 안의 `index.html`을 연다.
5. [Mac 앱 압축본](../../Builds/Beta/0.2-101d2ef/WorldTree-macOS.zip)은 같은 Mac에서 따로 풀어 실행할 수 있다. 보관용 실행 도구는 주 저장소의 `bash Tools/play-mac.command --pin`으로 원래 빌드 폴더에 한 번만 복제할 수 있다. 다른 Mac, App Store, 공증과 외부 배포는 확인 범위에 없다. [Unity 소스 압축본](../../Builds/Beta/0.2-101d2ef/WorldTree-Unity-source.zip)은 새 폴더에 풀어 `WorldTree/OPEN-ME.md`를 따른다. 원래 분업·검증을 이어갈 때는 비공개 Git 주 저장소를 사용한다.

[화면으로 배우는 조작법](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Touch.html#field-1)은 한 파일로 연다. 방향키나 금색 테두리로 다음 사진을 본다. [기회비용 찾기](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Touch.html#market-4), [철학과 책갈피](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Touch.html#summit-16), [구름고래](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Touch.html#sky-1), [시뮬레이터의 저장 힌트와 Mac의 실시간 질문](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Touch.html#tutor-5)을 따로 열 수도 있다. 사진에서 버튼을 눌러도 게임의 진행이나 책갈피는 바뀌지 않는다.

[여행 학습장](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Journeys.html)에서 **배울 곳 고르기**로 바로 단원에 들어가거나 **일곱 편지 열기**와 **방울시장 투표**로 이야기부터 읽는다. 편지 일곱 통, 두 갈래 결말 14개, 경제학과 철학을 잇는 [방울시장 실험](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Journeys.html#council)을 아래 문제집에 추가한 단일 파일이다. 창을 닫거나 새로 고치면 선택과 투표가 초기화된다. 필요한 이미지와 학습 내용은 모두 파일 안에 있다.

[한 파일로 푸는 문제집](../../Builds/Beta/0.2-101d2ef/WorldTree-0.2-Workbook.html)은 인터넷·게임·별도 폴더 없이 로컬 브라우저에서 연다. 본편의 한일 단원명과 336개 연결, 서장 12문항을 포함한 총 1,020문항, 복습 목록, 산길 사진 42장과 여덟 추천 코스를 담았다. 게임의 실시간 수호령은 호출하지 않으며 표시되는 단서는 미리 쓴 문장이다. 올바른 답과 해설도 앱과 같은 원고를 쓴다. 새로 고침하면 연습 결과가 사라진다.

## 결과 대조

### 전원 종료나 파일 이동 뒤 빠른 확인

0.2 인도 당시 기준으로 실행 도구, Mac 실행 파일·수호령과 앱 내 주요 데이터, Unity와 Mac 압축본, iOS·시뮬레이터의 프로젝트 파일, 영상, 발표 자료와 교재 등 35개 파일을 골라 [SHA-256 목록](RELEASE_02.sha256)에 기록했다. 주 저장소 최상위에서 실행한다. 네트워크, 모델, 서명 신원이나 실물 기기 조회가 필요하지 않다.

```bash
shasum -a 256 -c docs/beta/RELEASE_02.sha256
bash Tools/play-mac.command --check
```

첫 줄은 선택한 35개 파일의 내용, 다음 줄은 Mac 앱의 판본과 로컬 코드 서명을 확인한다. 검증에 실패하면 그 파일을 따로 보존하고 원래 ZIP이나 아래 재빌드 절차로 비교한다. Xcode가 프로젝트 파일을 변경하거나 나중에 서명 설정을 갱신한 경우에도 해시가 달라질 수 있다. 이 목록은 서명과 실제 플레이 시험을 대신하지 않는다.

### 인도본 전체 대조

빌드 ID는 `0.2-101d2ef`, 두 플랫폼의 게임 입력은 `101d2efc5ce3fbf79255b175bf96a765040229ee`다. 이후의 시험 도구와 문서 이력은 게임 입력과 별도로 관리한다. 주 저장소에서 다음을 실행한다.

```bash
id=0.2-101d2ef
d="Builds/Beta/$id"
bash Tools/play-mac.command --check
python3 -B Tools/study_page.py "$id" --check
python3 -B Tools/study_page.py "$id" --journeys --check
python3 -B Tools/touch_guide.py "$id" --check
python3 -B Tools/bind_trails.py
python3 -B Tools/quiz_audit.py summary
python3 -B -m unittest discover -s Tests/QA
node Tests/QA/itinerary.js
bash Tests/QA/check-pipes.sh
bash Tests/QA/check-recording.sh
python3 -B Tests/QA/compare_responses.py selftest
python3 -B Services/test_experiment.py
python3 -B Services/report.py
python3 -B Services/check_relay.py "$d/Mac/WorldTree.app/Contents/Helpers/TreeTutor"
python3 -B Tools/payload_check.py "$id"
python3 -B Tools/replay_atlas.py "$id" check
```

[이전 12쌍 실험의 재집계](../../Tests/Experiment/README.md)는 당시의 지시문과 측정값을 사용하며 모델을 호출하지 않는다. 0.2에서 새로 얻은 게임의 응답 건수와는 별도로 보고한다.

녹화 자막 시험은 실제 녹화의 네 가지 가로 폭에서 저장 단서, 기기 내 생성, 그 밖의 화면에 붙일 일본어 표시를 조판한다. 글자가 겹치는 두 예시는 파일을 쓰기 전에 중단되는지도 검사한다.

전송 시험은 임시 앱에서 바이트를 돌려주는 독립 프로그램으로 빠른 취소 세 번, 네 번째 요청, 실행 도중의 취소와 다음 요청을 비교한다. 언어 모델을 호출하지 않는다. `compare_responses.py selftest`는 Unity의 C# 검사 코드를 그대로 컴파일해 통과와 거절 사례를 나눈다.

마지막 명령은 [소스 ZIP 검사](../../Tools/source-snapshot.py)로 Git 원본과 파일별로 대조한 뒤 임시 폴더에 푼다. Unity의 .meta·GUID를 대조하고 저장소, 개발 작업 트리, 네트워크 읽기를 차단한 별도 프로세스에서 원고와 정답을 대조한다. 따로 확인할 때는 `python3 -B Tools/source-snapshot.py "$id" --verify --standalone`을 쓴다. 새 경로에서 Unity가 전체 프로젝트를 다시 불러오는 과정은 별도다.

이어서 [증거 검증기](../../Tools/atlas_proof.py)와 [안내서 검증기](../../Tools/atlas_album.py)를 실행한다. Git 커밋, 실행용 원고, 앱과 프로젝트, 시나리오 기록과 이미지, 합성 입력, 시뮬레이터 장면·일본어 입력·외형 차이, 영상과 오디오의 디코딩, 압축본과 원본을 대조한다. `check`는 실물 iPad를 조회하지 않는다. Apple Silicon Mac, 해당 Unity·Xcode와 명령행 도구, Python 3, ffmpeg 및 ffprobe가 필요하다.

[교재와 음원 확인](../../Tools/payload_check.py)은 Mac 앱, 기기용 내보내기와 무서명 앱, 시뮬레이터용 내보내기와 앱 안을 직접 읽는다. 이번 Unity 판의 `resources.assets`에서 이름·크기·원문을 확인한다. 교재와 같은 이름의 음악 `Canopy`는 외부 음원 위치로 구분한다. 서장과 편지의 문자열은 Mac의 `Assembly-CSharp.dll`과 iOS의 `global-metadata.dat`에서 찾는다. 이 검사만으로 채점, 재생, 화면 도달까지 판정할 수 없으므로 별도 플레이 기록과 함께 본다. 새 Unity 버전에서 직렬화 형식이 바뀌면 검사기도 대조해야 한다.

### 전원 복구 뒤 두 여행의 기록 다시 검사

두 경로 모두 Mac 앱에서 실행했다. 두 번째 이름의 tablet은 화면 비율을 나타낸다. 원래 발표 영상과 독립된 시험이므로 녹화와 승인 경로를 바꾸지 않는다.

```bash
id=0.2-101d2ef
python3 -B Tools/atlas_proof.py "$id" --mode film --label cold-mac
python3 -B Tools/atlas_proof.py "$id" --mode second --label cold-tablet
```

같은 조건으로 다시 플레이하려면 `cold-mac-r2`와 `cold-tablet-r2`가 아직 없는지 확인하고 두 프로세스를 순서대로 실행한다. 화면 크기는 요청한 가로·세로 픽셀이다. 표시 환경에 따라 실제 창 크기가 달라질 수 있으므로 검사기의 출력을 확인한다.

```bash
id=0.2-101d2ef
d="Builds/Beta/$id"
WT_NO_NETWORK=1 WT_FILM=0 bash Tools/probe-mac.sh "$d" cold-mac-r2 offline 1440 900 &&
python3 -B Tools/atlas_proof.py "$id" --mode film --label cold-mac-r2
WT_NO_NETWORK=1 WT_FILM=0 bash Tools/probe-mac.sh "$d" cold-tablet-r2 offline2 1366 1024 &&
python3 -B Tools/atlas_proof.py "$id" --mode second --label cold-tablet-r2
```

### 압축본을 새로 빌드해 보기

실행용 [소스 ZIP](../../Builds/Beta/0.2-101d2ef/WorldTree-Unity-source.zip)의 독립 복구는 [별도 검사기](../../Tools/roundtrip_source.py)로 진행한다. 내부에 원격이 없는 임시 Git을 만들고 새 Unity 프로젝트를 가져온다. 이 Mac의 편집기와 라이선스, 패키지 캐시는 사용한다. 플레이어 실행에만 네트워크 차단을 적용한다. 복구한 앱을 검사한 뒤 자체 임시 폴더를 정리하고 `Builds/Dev/Source02`에 개발 기록, `Evidence/restoreNN`에 화면과 검증표를 보관한다. 인도본 실행 파일과 원래 Unity 프로젝트는 바꾸지 않는다.

```bash
# 이 Mac에 보관한 결과 재검사
python3 -B Tools/roundtrip_source.py 0.2-101d2ef restore01 --check
# 다시 빌드해 시험할 경우 새 번호를 사용
python3 -B Tools/roundtrip_source.py 0.2-101d2ef restore02
```

### 열람 도구의 브라우저 검사

전용 시험에서만 쓰는 브라우저를 연다. Mac WebKit은 단일 문제집을 시험할 때 해당 파일에만 읽기 권한을 준다. 종합 안내서는 ZIP의 파일 명단과 내용을 대조하고 임시 폴더에 풀어 `file:` 주소로 연다. 이때 WebKit의 읽기 범위는 새로 푼 안내서 폴더에 한정한다. 녹화본이 있는 안내서는 키보드 초점을 받지 않는 별도 창으로 잠시 보여 준다. 이 Mac의 WebKit은 보이지 않는 창에서 영상과 음악 읽기를 보류한다. 브라우저의 해당 플레이어만 음소거하고 영상의 길이와 해상도, 재생과 장면 이동, 음악 전환과 사진, 편지와 투표, 일본어 학습 흐름을 별도 서버 없이 확인한다. Playwright CLI와 Chrome 시험은 이 Mac의 127.0.0.1에서 실행하는 동안만 안내서와 해당 자료를 읽을 수 있다. 시험 탭의 재생음만 끄고 실행 후 브라우저와 임시 서버를 닫는다. CLI는 이미 설치된 `playwright-cli`를 사용하거나 환경 변수 `PWCLI`에 경로를 지정한다. 작업 폴더는 이번 검증을 위해 따로 만든다.

```bash
id=0.2-101d2ef
base="$PWD"
page="$PWD/Builds/Beta/$id"
xcrun swift Tests/QA/Workbook.swift "$page/WorldTree-0.2-Workbook.html"
xcrun swift Tests/QA/Workbook.swift "$page/WorldTree-0.2-Journeys.html"
xcrun swift Tests/QA/Workbook.swift "$page/WorldTree-0.2-Touch.html"
python3 -B Tests/QA/offline_album.py "$id"
mkdir -p Builds/Dev/output/playwright
work=$(mktemp -d "$PWD/Builds/Dev/output/playwright/check.XXXXXXXX")
(
  cd "$work" || exit 1
  python3 -B "$base/Tests/QA/guide_loop.py" "$page/WorldTree-0.2-Workbook.html" viewer exercise
  python3 -B "$base/Tests/QA/guide_loop.py" "$page/WorldTree-0.2-Journeys.html" viewer exercise letters council
  python3 -B "$base/Tests/QA/guide_loop.py" "$page/WorldTree-0.2-Touch.html" touch
  python3 -B "$base/Tests/QA/guide_loop.py" "$page/Evidence/index.html" viewer exercise letters council media shots
)
```

[방울시장](TOURS_02.md#안내서에서-여는-방울시장)의 46,656가지 예상 조합과 두 연구 단원으로의 이동, 일곱 편지와 14개 선택 결과, 검색과 다리 경로, 오답 전환, 창 너비 320–1600, 서장과 산길 1,020문항의 선택지·재시도·해설, 사진과 영상·곡의 브라우저 디코딩을 확인한다. 마지막에 페이지를 새로 고친다. 학습 기록은 게임으로 보내지 않는다.

## 새 빌드

기존 출력은 덮어쓰지 않는다. 게임 입력을 커밋하고 그 경로에서 Unity 에디터가 실행 중이지 않을 때 전용 ID 하나로 세 제품을 만든다. 개발과 보존 대상은 [원고](../../Curriculum/Trails/), [실행용 교재](../../Assets/Resources/Canopy.json), [런타임](../../Assets/Canopy/), [서장과 통합](../../Assets/Core/), [수호령](../../Tools/Native/Wisdom.swift)과 Unity 자산·메타·설정이다. `Tools/bind_trails.py --write`는 원고를 편집한 뒤 실행용 교재를 다시 엮을 때만 사용한다.

```bash
id="beta-$(date -u +%Y%m%dT%H%M%SZ)-$(git rev-parse --short HEAD)"
d="Builds/Beta/$id"
bash Tools/build-beta-mac.sh "$id"
# 아래 실행 도구는 이 Mac의 인도본에 고정되어 있다. 재빌드에서는 새 앱 경로를 직접 연다.
bash Tools/export-beta-ipad.sh "$id"
python3 -B Tools/ipad.py "$id" compile
python3 -B Tools/ipad.py "$id" verify
bash Tools/build-simulator.sh "$id"
python3 -B Tools/audit-products.py "$id"
python3 -B Tools/source-snapshot.py "$id"
python3 -B Tools/verify-mac-copy.py "$id"
```

`compile` 대상은 `generic/platform=iOS`다. 개발 서명과 기기 연결을 사용하지 않는다. Mac은 새 ZIP에서 꺼낸 게임이 원래 앱과 작업 트리, 프로젝트의 자산, 네트워크를 읽을 수 없는 조건에서도 한 번 더 확인한다. 이 검사는 별도 프로세스를 실행한다. 다른 창에서 사용자가 진행 중인 여행과 분리해 한 번에 한 시험만 실행한다.

## 시나리오와 시연 자료

```bash
python3 -B Tools/replay_atlas.py "$id" mac
python3 -B Tools/replay_atlas.py "$id" simulator
python3 -B Tools/replay_atlas.py "$id" movies
python3 -B Tools/introduction.py "$id"
python3 -B Tools/study_page.py "$id"
python3 -B Tools/study_page.py "$id" --journeys
python3 -B Tools/atlas_proof.py "$id" --save
python3 -B Tools/touch_guide.py "$id"
python3 -B Tools/player_guide.py "$id"
python3 -B Tools/atlas_album.py "$id"
python3 -B Tools/payload_check.py "$id"
python3 -B Tools/replay_atlas.py "$id" check
```

- [사진 안내 제작기](../../Tools/touch_guide.py)는 [한일 설명과 좌표](touch_02.txt)를 검증서가 지정한 장면에만 연결한다. 여섯 기록에서 사용한 사진 순서와 시뮬레이터·Mac 구분을 확인한다. 재시도 기록을 채택할 때는 검증서, 사진 안내, 발표 자료 순서로 새 빌드 경로에 만든다.
- [재부팅 뒤 실시간 질문](../../Builds/Beta/0.2-101d2ef/Evidence/TutorAfterRestart.mp4)은 기기 응답 속도가 실행마다 달라진다는 점을 보여 주기 위한 추가 녹화다. 이 파일이 있으면 안내서 제작기가 `live-fresh-3`의 실시간 판정과 길이, 화면 크기와 음성을 대조해 포함한다. 기본 4편, 90초 편집본과 분리했다. 새 빌드에서도 이런 녹화를 추가할 때에는 아래 절차를 안내서 제작 전에 실행한다. 기존 인도본에는 다시 실행하지 않는다.
- [90초 안내](../../Builds/Beta/0.2-101d2ef/Introduction.mp4)는 네 연속 녹화본에서 실제 속도로 5초씩 뽑은 18장면이다. 서장의 저장 단서와 실시간 기기 생성은 각각 다른 세션이다. 대기는 줄였고 실제 걸린 시간은 오른쪽에 표시한다. [편집표](../../Builds/Beta/0.2-101d2ef/Introduction.json)는 입력 기록의 시각, 출처와 각 파일의 해시를 담는다. [안내서](../../Builds/Beta/0.2-101d2ef/Evidence/index.html)에서도 편집본과 네 녹화본을 각각 연다.
- 산길은 `mac bridges`로 다리 방향 전환 8회와 첫 도착 화면을 검사한다. `mac trek`은 정답이나 전이 없이 336개 비석을 일주하는 시험이다. 먼 곳으로 전이할 때는 배경 그림과 단원명이 바뀌고, 화면 아래의 다섯 표시가 주변 산길이 완성된 수만큼 채워진다. 이때 음악은 계속되고 이동은 도착 후 다시 시작된다.
- 한 건만 실행하려면 `mac philosophy`, `mac economics`, `mac wind`, `simulator canopy`처럼 모드 이름을 붙인다. 이미 있는 결과는 다시 검사한다. 새 재시험은 예를 들어 `mac wind --retry 2`로 별도 폴더에 남긴다. 원인을 검토한 뒤 통과한 시도만 `Evidence/wind.accepted`에 `wind-r2` 한 줄로 선택한다. 시뮬레이터의 대응 위치는 `Evidence/Tablet/`이다. 기존 증거나 영상을 덮어쓰지 않는다.
- 기기 내 모델이 오랜만에 실행되는 경우 `python3 -B Tools/prepare_tutor.py "$id"`로 같은 빌드에 동봉된 도우미에 합성 역사 질문을 한 번 보낼 수 있다. 모델을 준비하는 선택 절차다. 외부 접속을 끄고, 사용자 기록을 읽지 않으며, 문장이나 설정을 저장하지 않는다. 결과는 게임의 성공 건수와 분리한다.
- Mac의 `live`, `spirit`와 `interrupt`에는 일본어를 지원하고 사용 가능한 기기 내 모델이 필요하다. 이 세 경우를 포함해 최종 18개 시험은 각 게임 프로세스의 네트워크를 차단한다. Mac 전체의 설정은 바뀌지 않는다. 모델이 없거나 늦어도 일반 플레이에서는 저장 힌트를 읽을 수 있다. 생성 시험은 실제 응답이 한 건도 표시되지 않으면 실패한다.
- `live`의 기본 녹화 크기는 이 판에서 실시간 응답을 받은 896×630이다. 마지막 시도에서는 준비를 마친 뒤 실행했다. [실시간 녹화](../../Builds/Beta/0.2-101d2ef/Evidence/Tutor.mp4)는 다섯 번째 시도, 410쪽 안내서의 화면은 1194×834 별도 실행에서 얻었다. PDF는 `Evidence/live-screen/pass.txt`가 있는 경우 그 실행을 먼저 확인하고, 없으면 `live`에 선택한 실행을 확인한다. 어느 쪽이든 저장 응답으로 대체할 수 없다. [시간 초과와 성공 내역](QA_02.md#서장-실시간-시험의-모든-시도)을 함께 확인한다.
- 시뮬레이터는 XCUITest가 외부에서 입력한다. `Builds/Dev/Simulator02`의 전용 가상 기기와 시험용 책갈피를 쓴다. 원본 결과 번들과 기기 식별자는 여기에만 둔다. 조사에는 선별한 게임 화면과 익명 상태만 사용한다. Xcode 대상과 동작을 분리한 [기기 검증기](../../Tools/ipad.py)는 이 가상 기기의 결과를 실기 판정에 넣지 않는다.
- [한국어 색인 합본](../../Builds/Beta/Study-0.2-8705010/WorldTree_0.2_한국어색인_일본어학습서.pdf)에서 한국어 분야명을 누르면 한일 대조표가 열린다. 제목은 본문, 오른쪽 번호는 같은 높이의 다른 학문으로 이어진다. 앞 15장은 K1–K15다. 뒤 391장의 쪽수는 일본어판과 일치한다. 본문 하단의 ‘한국어 색인’을 누르면 대조표로 돌아간다.
- [410쪽 합본](../../Builds/Beta/0.2-101d2ef/WorldTree_0.2_플레이가이드와학습서.pdf)은 기존 406쪽 앞에 G1~G4를 붙였다. 그래도 한국어 찾아보기는 K1~K15, 일본어 교재는 1~391쪽이다. 학습 제목을 누르면 해당 쪽으로 이동한다. 발표 ZIP의 `Study/4.pdf`에는 이 합본을 쓴다. [제작기](../../Tools/player_guide.py)는 같은 빌드의 검색, 오프라인 완주, 실제 생성 응답 화면을 사용한다. `live-screen`의 독립적인 비녹화 증거가 있으면 그 실시간 화면을 사용하며 없으면 검증된 `live`를 따른다. 인도 후 대조하려면 `python3 -B Tools/player_guide.py "$id" --check`를 쓴다.
- 한일 PDF는 Python에 ReportLab·PyMuPDF와 필요한 일본어·한국어 글꼴이 있어야 재생성할 수 있다. [PDF 생성기](../../Tools/publish_trails.py)와 [대조 도구](../../Tools/check_handbook.py)를 사용한다. 0.2 안내서가 읽는 경로는 `Builds/Beta/Study-0.2-8705010`으로, 마지막 일곱 자는 원고 SHA-256의 앞부분이다. 출판할 때는 새 폴더에서 기존 세 권을 먼저 만든 다음 `python3 -B Tools/bilingual_book.py <새 폴더>`로 합본을 제작한다. 기존 파일을 다시 대조하려면 같은 명령에 `--check`를 붙인다. [한일 검색어](titles_02.json)의 일본어 제목과 순서가 원고와 달라지면 합본과 안내서 제작이 중단된다.

### 추가 실시간 녹화가 필요한 경우

새 빌드에만 적용한다. 모델이 준비되지 않아 저장 힌트로 넘어가면 실시간 시연을 위해 그 영상을 쓰지 않는다.

```bash
d="Builds/Beta/$id"
WT_NO_NETWORK=1 WT_FILM=1 bash Tools/probe-mac.sh "$d" live-fresh-3 live 1194 834 &&
python3 -B Tools/atlas_proof.py "$id" --mode live --label live-fresh-3 &&
python3 -B Tools/film.py "$d/Evidence/live-fresh-3" "$d/Evidence/TutorAfterRestart.mp4"
```

## 실물 iPad

지금은 사용자가 연결을 보류했다. 이 단락은 실물 시험을 재개한 날을 위한 절차다. [기기용 Xcode 프로젝트](../../Builds/Beta/0.2-101d2ef/iOS/Unity-iPhone.xcodeproj)는 `Unity-iPhone` 스킴, Release, iPad, `org.worldtree.knowledge.beta`다. 무서명 제품은 서명할 수 있는 소스와 기기용 컴파일의 검사용이다.

1. iPad Pro를 잠금 해제하고 연결한 뒤 필요한 신뢰 확인과 이미 허용한 개발 계정의 인증을 본인이 처리한다. Xcode에서 기기 지원 여부, 개발자 모드와 기존 서명 팀·인증서·프로파일을 확인한다. 새 계약·기기 자동 등록·보안 설정 변경은 수행하지 않는다.
2. 재개 시 `Tools/install-ipad.command --check`로 확인한다. 승인된 구성이 유효하고 같은 번들 ID가 없을 때 [설치 명령](../../Tools/install-ipad.command)이 별도 기기용 빌드·설치·실행을 시도한다. 기존 앱은 대체하거나 삭제하지 않는다. 인증 값이나 기기 ID를 채팅이나 Git에 남기지 않는다.
3. 제목과 터치 입력을 눈으로 확인한다. 철학 단원에서 책갈피를 저장하고 앱을 완전히 닫고 다시 열어 재개한다. 새 서장에서 도보 왕복 → 지도 회전·복귀 → 패배 → 오답노트와 힌트 → 재도전 → 승리 → 탈피 → 전이문 → 타이틀을 터치만으로 진행한다. 음악과 지연·발열·10분 프레임을 별도로 평가한다. 기기 안의 실제 모델이 준비되지 않은 경우 저장 힌트로 진행하고 F는 미검증으로 남긴다.
