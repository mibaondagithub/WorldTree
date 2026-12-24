# エーツ・ハッダアット・トーヴ・ヴァーラー

**일본어 3D 교육 RPG · 베타 0.2 · 42분야 탐구판**  
**Apple Silicon Mac**에서 복원해 플레이할 수 있는 비공개 개발 저장소입니다. 게임에서 틀린 문제를 기록하고, 세계수에서 다음 학문으로 넘어가며, 직접 설명해 요물의 오해를 풀어 줍니다.

![첫 필드에서 바라본 수차와 탐구 메뉴](docs/verification/iq-nomusic-01/00-field.png)

[복구 파일](https://github.com/mibaondagithub/WorldTree/releases/tag/recovery-iq-nomusic-01) · [일본어 메뉴와 조작법](docs/beta/INQUIRY_PLAY.md) · [개발 연혁과 원본 대조](docs/lineage/README.md) · [AI 모델과 판정 방식](docs/beta/INQUIRY_MODEL.md) · [복원 검증 결과](docs/verification/iq-nomusic-01/RESTORE.md)

## Mac에서 다시 시작하기

Mac에 GitHub CLI와 Python 3.9 이상이 있고 이 비공개 저장소에 접근할 수 있어야 합니다. CLI에서 로그인한 뒤 아래 명령을 실행하세요. 복구한 앱을 플레이할 때는 Unity나 Orca를 켤 필요가 없습니다. 자동 복구에는 7GB 이상, 분할 파일을 직접 모으는 경우에는 9GB 이상의 여유 공간을 권합니다.

```bash
gh auth login
gh repo clone mibaondagithub/WorldTree
cd WorldTree
bash Restore.command
bash Play.command
```

- **첫 복원**은 21개 분할 파일 약 3.10GB를 받아 검사합니다. 앱과 로컬 AI, iOS 프로젝트, 참고자료가 원래의 상대 위치에 설치됩니다. 네트워크가 끊기면 같은 명령을 다시 실행하세요. 다른 내용의 기존 파일은 덮어쓰지 않습니다.
- **다음 실행**은 폴더 안의 [Play.command](Play.command)를 더블클릭합니다. 앱과 `Builds/Dev/Inquiry`를 같은 프로젝트 안에 유지하세요. 앱만 따로 옮기면 실시간 모델을 찾지 못합니다.
- **브라우저로 받을 때**는 소스 ZIP을 풀고 프로젝트 최상위에 `RecoveryParts` 폴더를 만든 다음 릴리스에서 `WorldTree-*.part*` 21개를 그 안에 넣습니다. 터미널에서 해당 프로젝트로 이동해 `bash Restore.command`와 `bash Play.command`를 실행합니다. Git 이력을 보려면 저장소를 복제하세요.
- **필요한 것만** 받으려면 `bash Restore.command --groups core models`로 Mac 게임과 실시간 모델을, `bash Restore.command --groups core`로 저장형 탐구를 받습니다. 나중에 `bash Restore.command`로 나머지를 복구할 수 있습니다. 설치 후 전체 검사는 `bash Restore.command --verify`입니다.

| 묶음 | 파일 수 | 내려받는 용량 | 복원 내용 |
|---|---:|---:|---|
| core | 2 | 187 MB | 서명된 Mac 앱, 실행 도구, 독립 Python 3.12.14, 로컬 추론 라이브러리와 색인 |
| models | 15 | 2,386 MB | E5, CLIP, Qwen3-VL 2B의 가중치·토크나이저·시각 투영 파일 7개 |
| ios | 3 | 365 MB | `Builds/Beta/iq-nomusic-01/iOS/Unity-iPhone.xcodeproj`와 빌드 입력 |
| extra | 1 | 167 MB | `References` 아래 기술 백서, AI 해설, 학습서, 오프라인 문제집과 일본 교육과정 그래프 |

## 게임에서 확인하기

홈에서 **「風の谷ではじめる」→「探究」**를 선택하면 수차를 조사합니다. WASD 또는 왼쪽 원으로 이동하고 화면 오른쪽을 드래그해 카메라를 돌립니다. **「学びの枝を選ぶ」→「この章を読む」→「探究する」**에서는 6개 대분류, 42개 세부 분야, 336개 진입점에서 분야별 대표 탐구를 시작합니다. 산길에 1,008문항, 별도 서장에 12문항이 있습니다.

| 万象の瞳 | 知の共鳴 | 世界樹研究所 | 逆授業 |
|---|---|---|---|
| ![관찰](docs/verification/iq-nomusic-01/03-vision.png) | ![검색](docs/verification/iq-nomusic-01/06-results.png) | ![두 실험의 비교](docs/verification/iq-nomusic-01/11-bars.png) | ![역수업 완료](docs/verification/iq-nomusic-01/15-taught.png) |
| 화면 속 물체 관찰 | 교재와 근거 검색 | 두 조건의 결과 비교 | 설명과 응용 문제로 확인 |

「端末 AI」는 로컬 모델이 처리한 요청을 뜻합니다. 「保存資料」 등 저장형 표시가 나오면 저장된 교재와 수동 조작으로 진행합니다. 수호령의 자유 질문은 별도로 Apple 기기 모델의 지원 상태에 따라 달라집니다. Apple Intelligence, Unity, Xcode, 개발자 인증서는 각 기기에서 준비합니다.

## 소스로 작업하기

- [Assets](Assets)에는 캐릭터·장면·기능, [Curriculum](Curriculum)에는 학습 콘텐츠, [Services](Services)에는 모델 실행 코드가 있습니다. 시작 장면은 [FirstWalk.unity](Assets/Scenes/FirstWalk.unity)입니다.
- [Unity 6000.7.0f1](ProjectSettings/ProjectVersion.txt)의 macOS 및 iOS 빌드 모듈과 Xcode를 사용합니다. 전체 복원 후 게임 소스에 미커밋 변경이 없는 상태로 아래 검사를 실행합니다. 빌드 이름은 매번 새로 지정합니다.
- 실제 앱과 프로젝트를 만든 기준은 [1485688](https://github.com/mibaondagithub/WorldTree/commit/1485688e2d7752198de2cfe684f35d74daa74f52)입니다. 원본의 학습 내용과 기능은 유지하고 홈·필드·전투 음악과 음악성 보상음을 뺐습니다. 클릭과 발걸음만 남겼습니다.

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

## 보존 범위

원본 개발 이력 345개와 작업 트리 밖의 도구, Orca 작업 명세, 모델 실험 및 검증 요약을 함께 보관합니다. 과거 개발 문서에는 당시 음악과 발표 시험을 설명한 기록, 과거 빌드 경로가 있습니다. 현재 판의 실행과 복구에는 이 README를 사용하세요.

음원, 작곡·편곡 파일, 발표자료, PV, 개인 인증 정보, 학습자 기록과 기기별 세이브는 복원 대상에서 제외했습니다. 과거 버전 전체의 실행 파일과 Unity 캐시는 새로 빌드하는 방식으로 대체합니다. [에셋 출처](docs/beta/ASSETS.md)와 [라이선스](Assets/StreamingAssets/Licenses/)를 확인하세요. 이 저장소는 개인 복구용이며 공개 재배포 권한을 부여하지 않습니다.
