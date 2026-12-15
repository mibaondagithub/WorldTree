# 베타 0.1 개발 인계

> 이 문서는 보존한 0.1 빌드의 기록이다. 재현하려면 당시의 7a68981 소스와 해당 두 기기용 스크립트를 함께 사용한다. 현재 기본 브랜치의 바로가기는 [전 분야판 0.2](BUILD_02.md)를 대상으로 한다.

**바로 실행**　[Mac 앱](../../Builds/Beta/0.1-7a68981/Mac/WorldTree.app)을 열어 「はじめる」를 누른다. [일본어 조작 안내](PLAY_JA.md) · [검증 기록](QA.md) · [재개 지점](STATUS.md) · [자산 출처](ASSETS.md) · [분류표](FIELDS.md)

- Mac 주 저장소는 `~/Developer/Tree of the Knowledge of Good and Evil`다. 채팅 작업 폴더와 같은 저장소다. 작업 트리 경로가 없어도 실행된다.
- 빌드 ID는 `0.1-7a68981`, 소스는 `7a689815325552d37a800c6c19742bbbe705b826`다. 결과를 정리한 문서 커밋은 빌드 후에 들어간다. 아래 명령으로 생성한 두 제품의 입력 파일과 현재 소스를 대조한다.
- 실제로 사용한 환경은 Apple M1 Pro 32 GB, macOS 27.0.1, Unity 6000.7.0f1과 iOS Build Support, URP 17.7.0, Input System 6.7.0, uGUI 2.7.0, Xcode 26.5 (17F42), iOS / iOS Simulator SDK 26.5, Python 3.14.7, FFmpeg 9.0.2다. 재합성용 파이썬 패키지는 [자산 문서](ASSETS.md)에 별도로 적었다.
- 일반 앱은 로컬 파일만으로 실행한다. Orca, 개인 Git, Python과 연결하지 않는다. 입력과 시험용 장치는 명시적으로 환경 변수를 넣은 로컬 검증 프로세스에서만 켠다.

```bash
cd '~/Developer/Tree of the Knowledge of Good and Evil'
id=0.1-7a68981
d="$PWD/Builds/Beta/$id"
cat "$d/revision"
git diff --exit-code "$(cat "$d/revision")" HEAD -- Assets Packages ProjectSettings Tools/Native Tools/build-game.sh
python3 -B Tools/audit-products.py "$id"
python3 -B Tools/ipad.py "$id" verify
codesign --verify --deep --strict "$d/Mac/WorldTree.app"
open -n "$d/Mac/WorldTree.app"
```

### Mac 실행본만 옮겨 시험할 때

같은 Mac에서 [앱 압축본](../../Builds/Beta/0.1-7a68981/WorldTree-macOS.zip)을 풀면 `WorldTree.app`이 나온다. App Store 배포나 다른 Mac에서의 실행은 검증하지 않았다. [독립 실행 검사](../../Tools/verify-mac-copy.py)는 압축·복원된 파일과 심볼릭 링크를 모두 원본과 비교하고 서명을 다시 확인한다. 새로 복원한 앱의 프로세스에서 원본 Mac 앱, 저장소의 Assets·Library·Packages·ProjectSettings·Git, Codex 작업 트리와 네트워크를 읽지 못하게 한다. 이후 실제 플레이를 재현한다. 검증 출력은 [요약](../../Builds/Beta/0.1-7a68981/Evidence/portable/summary.json)에서 확인한다. 재빌드한 새 ID에서만 `python3 -B Tools/verify-mac-copy.py "$id"`를 실행한다.

### Unity 소스 보관본

[프로젝트 파일 모음](../../Builds/Beta/0.1-7a68981/WorldTree-Unity-source.zip)은 빌드 당시의 소스를 복사해 보관하는 용도다. 새 경로에 풀고 `WorldTree/OPEN-ME.md`를 읽는다. Unity Hub에서 이 안의 `WorldTree` 폴더를 열어 `Assets/Scenes/FirstWalk.unity`를 재생한다. [생성 도구](../../Tools/source-snapshot.py)는 `revision` 파일이 가리키는 커밋에서 선택한 Git 객체를 읽는다. 파일을 하나씩 다시 읽어 원래 Git blob과 대조한다. 여기에 Mac의 작업 트리, 접속 도구, 기기 서명과 빌드 이력은 넣지 않는다. 기기 설치와 검증, 분업을 재개할 때는 전체 주 저장소를 쓴다.

```bash
python3 -B Tools/source-snapshot.py "$id" --verify
```

새 빌드의 보관본을 최초 한 번 만들 때만 위 명령에서 `--verify`를 뺀다.

## 게임을 다시 빌드할 때

동일한 체크아웃에서 편집기를 닫고 새 ID를 한 번만 지정한다. 소스와 리소스가 커밋된 상태에서 순서대로 실행한다. 같은 ID 안에서 브랜치를 바꾸거나 기존 출력을 덮어쓸 수 없다. 프로젝트를 처음 열 때 패키지 해석과 Unity 라이선스 확인이 필요할 수 있다.

```bash
id="beta-$(date -u +%Y%m%dT%H%M%SZ)-$(git rev-parse --short HEAD)"
d="$PWD/Builds/Beta/$id"
bash Tools/build-beta-mac.sh "$id"
bash Tools/export-beta-ipad.sh "$id"
python3 -B Tools/ipad.py "$id" compile
python3 -B Tools/ipad.py "$id" verify
```

[게임 빌더](../../Assets/Editor/BetaBuild.cs)는 [FirstWalk](../../Assets/Scenes/FirstWalk.unity) 장면의 Journey 루트와 렌더러, 글꼴 및 빌드 결과를 확인한다. 이 한 장면이 수학 초원부터 물리 수로와 시험, 세계수, 엽서까지 모두 만든다. 일본어 이름과 버전의 기준은 [Beta.cs](../../Assets/Core/Beta.cs)다. macOS 실행 파일만 영문 `WorldTree`로 고정했다. Mac 로컬 서명은 개발 기기에서 실행하기 위한 ad hoc 서명이다.

기존 [구체 시험](../../Tools/export-ipad.sh)은 `Assets/DeviceCheck.unity` 한 장면과 `org.worldtree.knowledge.dev`를 사용한다. 설정을 바꾸므로 이 시험은 별도 작업 트리에서만 재현한다. 인도용 게임 빌드에는 이 장면이 없다.

## 실물 iPad

[실기 프로젝트](../../Builds/Beta/0.1-7a68981/iOS/Unity-iPhone.xcodeproj)에서 대상과 스킴은 `Unity-iPhone`, 구성은 Release, 번들은 `org.worldtree.knowledge.beta`, 대상 계열은 iPad(2), 최소 시스템은 iPadOS 16.0이다. 무서명 확인에서는 `generic/platform=iOS`와 `CODE_SIGNING_ALLOWED=NO`를 사용한다. 이 제품 자체를 실기에 설치할 수는 없다.

1. 잠금을 푼 iPad Pro를 데이터 케이블로 연결하고 표시되는 신뢰 질문을 확인한다. Xcode의 Devices and Simulators에서 실제 기기와 OS 지원 여부를 본다. 신뢰, 기존 계정 인증이나 [Apple 개발자 모드](https://developer.apple.com/documentation/xcode/enabling-developer-mode-on-a-device/)가 사용자 확인을 요구하면 기기나 Xcode에서 처리한다. 인증 정보는 저장소 또는 채팅에 남기지 않는다.
2. 기존에 허용된 개인용 팀이 있다면 게임 프로젝트의 Signing & Capabilities에서 해당 팀과 사용 가능한 개발 인증서·프로파일을 확인한다. `check`로 대상이 하나인지, Xcode와 CoreDevice 양쪽에서 사용 가능한지 점검한다. 시뮬레이터와 사용 불가능한 무선 페어링은 제외한다.
3. 이전 설치와 충돌하지 않고 승인된 서명 조건이 갖추어진 경우에만 `install`을 쓴다. 이 명령은 별도 DeviceDerived에서 서명 빌드, 번들·프로파일·기기·팀 포함 여부 확인, 설치, 시작을 수행한다. 빌드를 다시 시도할 때는 새 번호의 출력과 로그를 만들어 이전 실패 기록을 보존한다. 계정 추가나 기기 자동 등록을 요청하지 않는다. 같은 앱 ID가 기기에 이미 있으면 자동 교체하지 않는다. `relaunch`는 이 게임만 재실행하므로 진행 중이던 일회성 여행은 사라진다.

```bash
python3 -B Tools/ipad.py "$id" check
# 승인된 기기와 서명 확인 후에만
python3 -B Tools/ipad.py "$id" install
# 해당 세션을 마친 뒤
python3 -B Tools/ipad.py "$id" relaunch
```

이 Mac의 인도용 빌드에는 당시의 `Tools/install-ipad.command`도 두었다. `Tools/install-ipad.command --check`는 조회만 한다. 기기 연결과 기존 서명을 확인한 뒤 Finder에서 더블클릭하면 해당 빌드에 `install`을 실행한다. Python 설치와 중복 실행할 필요는 없다. 이미 설치된 같은 앱의 교체나 제거는 하지 않는다.

프로세스 생존 확인과 터치 완주는 분리한다. 기기에서 처음부터 터치로 출발 → 물레 → 능선 → 지도 회전·복귀 → 도보 귀환 → 오답 → 노트 → 저장 단서 → 정답 → 탈피 → 전이문 → 물리 문제 → 시험 → 엽서 → 타이틀을 확인한다. 앱 전환과 재시작도 별도 기록한다. 실물 기기에서 Wi-Fi나 계정 설정을 자동으로 변경하지 않는다.

## Mac의 별도 iPad 시뮬레이터

당시의 `Tools/open-simulator.command`는 이 Mac에 이미 설치한 전용 가상 기기를 열어 게임을 시작한다. 테스트를 실행하지 않는다. 새 환경은 iPad Pro 11인치 4세대, iOS 26.5 시뮬레이터 런타임을 사용했다. 모의 기기용 Xcode 출력은 Simulator, SimDerived에 분리한다. 실기 빌드는 `WT_SIMULATOR`를 정의하지 않는다. 실행 도구에서는 이 프로젝트의 시뮬레이터 창이 선택되어 있고 기존 접근 권한이 있을 때에만 세로 창을 가로로 돌린다. 옆으로 보이면 전용 창을 선택하고 ⌘→를 한 번 누른다. 화면이 거꾸로 남으면 ⌘←를 두 번 누르거나 `Tools/open-simulator.command --flip`으로 반대 방향을 택한다.

```bash
bash Tools/build-simulator.sh "$id"
run=$(date -u +%Y%m%dT%H%M%SZ)
bash Tools/probe-simulator.sh "$id" "${run}-launch" launch
bash Tools/probe-simulator.sh "$id" "${run}-journey" journey
bash Tools/probe-simulator.sh "$id" "${run}-resume" resume
bash Tools/probe-simulator.sh "$id" "${run}-canal" canal
```

XCUITest가 화면의 위치를 눌러 실제 UI 경로를 따른다. `Tests/Tablet/evidence.py`가 각 프로세스의 상태 경로를 대조한다. 프로세스별 상태·터치 데이터는 해당 시뮬레이터에서 시험을 켠 경우에만 수집한다. 검증용 앱 컨테이너와 원시 로그는 Git에 추가하지 않는다. `resume`은 기존 가나 소프트웨어 키보드가 필요한 시험이다. 전용 11형 가상 기기 창 안에서만 지구본을 눌러 배열을 바꾸고, 합성 문구 「なにをみなおす」를 입력한다. 가나가 없는 새 시뮬레이터에서는 이 시험만 실패로 보고한다.

## 재현 가능한 검증

검증은 일반 앱 입력과 격리한다. Mac용 합성 터치는 Unity Input System에서 시작해 사용자의 탭과 같은 버튼 경로로 전달된다. 실제 손가락 조작으로 해석하지 않는다. 측정 명령에 쓰는 `WT_NO_NETWORK=1`은 게임 자식 프로세스의 네트워크만 거부한다. Mac 시스템의 네트워크, 볼륨, 보안 설정은 변경하지 않는다.

```bash
u=/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge
MONO="$u/bin/mono" MCS_EXE="$u/lib/mono/4.5/mcs.exe" python3 -B Services/check_guide.py
python3 -B Services/test_experiment.py
python3 -B -m unittest discover -s Tests/QA
python3 -B Services/report.py
python3 -B Tools/check.py
python3 -B Services/check_relay.py "$d/Mac/WorldTree.app/Contents/Helpers/TreeTutor"
bash Tools/replay-beta.sh "$id" check
```

기존 결과를 검사할 때는 `check`만 실행한다. `Tests/Tablet/ConfirmedEntry.swift`는 이 전용 시험의 입력란만 잘라 Mac의 Vision으로 합성 가나가 남아 있는지 확인한다. 두 동영상의 전체 디코딩, 채점·보상·화면 전이, 수차 옆 인물 화면의 색상 분포와 10분 성능의 재집계를 확인한다. 색상 검사는 잉어가 화면을 전부 덮었던 결함을 찾기 위한 보조 검사다. 실제 구도와 글꼴은 별도로 확인한다.

새 빌드에서 열람 페이지까지 재현하려면 Mac과 iOS 실기용 및 시뮬레이터용 프로젝트를 같은 새 ID로 만들고 미서명 실기용 컴파일까지 끝낸다. 아래 명령의 `simulator`는 위의 개별 XCUITest 네 건을 자체적으로 실행한다. 시험할 때는 전용 시뮬레이터에서 진행 중인 여행이 종료된다.

```bash
bash Tools/replay-beta.sh "$id" mac
bash Tools/replay-beta.sh "$id" simulator
bash Tools/replay-beta.sh "$id" album
```

같은 이름으로 보관한 결과는 다시 검사한다. 실패한 실행이 있다면 해당 증거를 보존하고 새 시험 이름으로 원인을 재현한다. 예를 들어 `WT_NO_NETWORK=1 WT_FILM=1 bash Tools/probe-mac.sh "$d" live-retry live 1194 834`를 쓴다. 전체 목차는 [수집 도구](../../Tools/evidence.py)에서 film, second, live, portrait, catalog, regression, interrupt, endurance와 Tablet 하위의 네 증거를 입력으로 고정한다. 같은 이름의 HTML과 압축 파일은 덮어쓰지 않는다. 같은 증거로 다른 이름의 새 페이지를 만들 때는 `python3 -B Tools/evidence.py "$d" --file review2.html --pack`을 쓴다.

두 전체 여행은 모두 초원부터 걸어서 시작한다. offline은 복습 생략, offline2는 복습 수락이다. live와 interrupt에는 일본어를 지원하는 [Apple 기기 내 모델](https://developer.apple.com/documentation/foundationmodels/detecting-available-apple-foundation-models)이 필요하다. Mac에서 `Tools/Native/PipeBridge.swift`가 번들 안의 TreeTutor와 익명 파이프로 통신한다. iOS는 UnityFramework에 포함된 `Wisdom.swift`가 같은 모델을 기기에서 호출한다. 모델 접근 실패·취소·시간 초과·출력 거부 시 「保存済みヒント」로 전환한다. 설정에서 직접 저장 힌트만 쓰도록 지정할 수도 있다. [실험](../../Tests/Experiment/README.md)은 게임 로그와 분리된 별도 합성 자료다.

### 10분 측정과 시연 자료

[열람 페이지](../../Builds/Beta/0.1-7a68981/Evidence/index.html)는 이 Mac에서 바로 연다. 압축본은 [index-presentation.zip](../../Builds/Beta/0.1-7a68981/index-presentation.zip) 전체를 풀고 `Beta/index.html`을 연다. 처음 화면 오른쪽 위에서 한국어와 일본어를 바꿀 수 있다. 장면마다 그림을 누르면 정지 화면, 아래의 재생 버튼을 누르면 실제 영상 해당 구간이 열린다. F의 정지 화면에서는 녹화한 응답과 별도 중단 시험을 설명으로 구분했다. 영상 없이 텍스트와 정지만 보려면 재생하지 말고 아래로 내린다.

시연 도구는 매번 시도·지도·모델 기록과 두 동영상의 장 정보를 다시 검사한다. 사진, 동영상, 아이콘과 페이지 파일만 목록에 넣고 보관본을 열어 경로, 파일 수와 실제 바이트를 비교한다. 개인 로그와 프로젝트 디렉터리는 복사하지 않는다. `--verify`는 원래 페이지와 입력이 일치해야 통과한다. 새 시험 결과가 추가된 경우 다른 파일명으로 새 페이지를 만든다.

```bash
# 인도된 자료의 확인
python3 -B Tools/cadence.py "$id" --read
python3 -B Tools/evidence.py "$d" --pack --verify
```

새 빌드에서 두 번째 10분 실행까지 재현하려면 위의 `mac` 실행이 끝난 뒤 `album` 앞에서 `python3 -B Tools/cadence.py "$id"`를 한 번 실행한다. 별도의 이름을 직접 붙이는 경우 `--name repeat3`처럼 지정한다. 페이지에는 `endurance`와 선택적인 `cadence`까지 나온다. 시뮬레이터, 컴파일, 동영상 녹화가 끝난 상태에서 같은 해상도로 측정한다. 실제 게임 프로세스를 여는 시험이므로 도중에 조작하지 않는다.

[기록부](../../Assets/Core/PlayCapture.cs)가 Unity의 실제 경과 시간으로 프레임 간격을 측정한다. 60프레임 간격으로 Unity 할당량과 관리 힙 표본을 읽는다. 별도 프로세스가 약 5초마다 게임 RSS와 열 상태를 기록한다. 초기 화면과 선택된 장면의 정지 화면 저장 비용이 포함된다. 1초씩 600개 구간에 끝난 프레임을 세며 30개 미만인 구간과 개별 지연을 구분한다.

[재측정 도구](../../Tools/cadence.py)는 독립 프로세스에서 약 10 ms마다 깨어나 실제 간격을 재고, 프레임 파일 생성 시각을 기준으로 게임과 맞춘다. 100 ms 넘는 프레임 양끝에 각각 20 ms 여유를 두어 이 시간 안에 80 ms를 넘는 깨어남 간격이 겹치는지 센다. 긴 간격이 함께 나타나도 원인을 특정할 수 없다. 이 관측은 GPU, 디스플레이에 표시된 프레임, 탭부터 화면 변화까지의 지연을 직접 측정하지 않는다.

### 코드를 바꿀 때

| 수정 대상 | 경로와 점검 |
|---|---|
| 세계와 조작 | `Assets/World`, `Assets/Core/Journey.cs`, `Gestures.cs`, `Portrait.cs`, `Landscape.cs`에서 지형 높이·경계와 카메라를 함께 바꾼다. 첫 왕복과 막힘 복구, 다중 터치와 수차 옆 몸체 표시를 검사한다. 카메라의 Portrait 레이어는 TagManager의 8번이다. |
| 분류와 진척 | `Assets/Map`, `Assets/Core/FieldIndex.cs`, `TreeLayers.cs`에서 수록 범위와 7개 표시를 유지한다. catalog가 42개 항목을 하나씩 연다. |
| 문제와 탈피 | `Assets/Battle`, `Assets/Growth`, `Assets/Art`의 개념·문항·시도 ID를 [계약](CONTRACT.md)과 맞춘다. 새 시도 ID여도 같은 문제의 성장 보상을 중복 지급하지 않는다. |
| 힌트 | `Assets/Tutor`, `Assets/Core/Mentor.cs`, `OnDevice.cs`, `Tools/Native`를 사용한다. 힌트 요청에 채점표를 넣지 않는다. 새 여행에서는 이전 요청과 연결이 끊겨야 한다. |
| UI와 자산 | `Assets/Core/Silk.cs`, `Wayfinder.cs`, `Encounters.cs`, `Handbook.cs`, `Assets/Resources`를 수정한다. 4:3과 11인치 가로 화면, 홈 표시선, 일본어 키보드를 다시 확인한다. |
| 성능 | `Tools/monitor.py`가 해당 앱의 RSS와 기기 열 상태를 관찰한다. `Tools/performance.py`가 개별 프레임에서 첫 600초의 평균, 1초 최저, 지연 꼬리와 악곡 정지를 집계한다. |

편집기만 확인하려면 `bash Tools/probe-editor.sh "$run-editor" offline`으로 Game View를 열어 재생한다. 빌드할 때와 마찬가지로 같은 체크아웃의 다른 Unity를 먼저 닫는다. 임시 캐시와 기기 로그는 빌드 출력 아래 로컬에만 둔다.
