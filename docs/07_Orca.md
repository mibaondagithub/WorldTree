# 07 · Orca 운영과 최초 작업

기획실은 이 채팅이고, Hostinger VM에서 Orca를 운영하며 Mac의 Codex에서 Unity와 Xcode를 통합한다. 프로젝트 폴더에 Git 기준 커밋을 만든 뒤 작업별 트리를 분리한다. 현재 문서가 Orca를 자동 실행하거나 채팅을 동기화하지 않는다. 총괄은 결정 기록과 통합 보고서를 통해 기획실에 변경을 전달한다.

## 총괄 에이전트 시작 문구

> 이 폴더의 README.md와 AGENTS.md 및 docs를 읽고 첫 실기 검증부터 진행하라. 설치된 도구와 프로젝트 상태를 먼저 확인하라. 입력·지역·문제·성장 이벤트의 공통 계약과 샘플을 확정하고, 독립 트리에서 아래 작업을 최대 세 개씩 병렬 진행하라. 통합 장면과 프로젝트 설정은 직접 관리하라. 첫 목표는 iPad에서 터치로 수학 초원을 걸어 물리 수로를 보고 지도에서 원위치로 복귀하는 빌드다. 장비·서명 문제는 재현 로그를 남기고 Mac에서 가능한 구현을 계속하라. 매 통합 시 발표 합격표 9개를 갱신하라. 유료 결제나 공개 배포는 하지 마라.

## 담당별 실행 문구

| 담당 및 소유 폴더 | 위임할 작업과 인수 조건 |
|---|---|
| World · Assets/World | 두 지형을 도보로 연결하라. 워프 전 왕복과 경계 통과를 재현하라. |
| Art · Assets/Art | 색면과 실루엣으로 지역을 분리하고 조명·수채화 재질·오케스트라 루프를 제작하라. 출처와 전후 프레임 시간을 보고하라. |
| Map · Assets/Map | 요약 ID로 입체 지도를 만들고 진척 레이어를 겹쳐라. 확대 복귀 시 좌표를 대조하라. |
| Growth · Assets/Growth | 동일 체급에서 분야 이력만 바꿔 두 외형을 생성하라. 기존 문양 보존을 검사하라. |
| Battle · Assets/Battle | 오답 기록, 패배 복귀, 승리 워프 이벤트를 구현하라. 재전송 중복을 검사하라. |
| Tutor · Services, Assets/Tutor | 동일 문항의 실시간 응답과 저장 힌트를 구현하라. 허용되지 않은 목적지 ID를 거절하라. |
| QA · Tests | 9항목과 터치 대체 경로를 독립 검증하라. 결함마다 재현 절차와 담당을 적어라. |

1차는 World·Art·Map, 2차는 Growth·Battle·Tutor, 3차는 통합과 QA다. 대기 작업은 계약이 정해지면 샘플 데이터로 먼저 검증할 수 있다. 작업 결과는 변경 경로·커밋·검증 로그·미결 사항으로 인계한다.

[Orca 공식 오케스트레이션 문서](https://orca.dev/docs/cli/orchestration)

## Mac과 서버의 Git 동기화

Mac에서 사용자 로그인 작업을 등록하면 로그인 상태에서 약 120초마다 Hostinger의 worldtree 작업 폴더와 Mac의 main을 서버의 worldtree.git 저장소를 통해 맞춘다. Mac이 잠자거나 네트워크가 끊기면 다음 실행에서 다시 시도한다. 별도 브랜치와 미커밋 파일은 전송하지 않는다. 작업자는 공유할 내용만 확인한 후 main에 커밋한다.

- 한쪽 이력이 다른 쪽의 연장이면 fast-forward로 반영한다. 양쪽에 서로 다른 커밋이 생기면 자동 병합하지 않는다. 총괄이 두 이력을 검토하고 통합한다.
- 변경을 받는 폴더에 작업 중인 파일이나 Unity 잠금이 있으면 적용을 보류한다. 저장과 커밋을 마치고 해당 Unity 프로젝트를 닫으면 재시도한다.
- Mac에서 프로젝트 루트 기준으로 `cat .git/worldtree-sync/latest.log`를 실행해 마지막 Mac과 마지막 VM의 커밋이 같은지 확인한다. `launchctl print gui/$(id -u)/org.worldtree.git-sync`로 실행 횟수와 종료 코드를 확인한다.
- 즉시 재시도하려면 `launchctl kickstart gui/$(id -u)/org.worldtree.git-sync`를 실행한다. 일시 중지는 `launchctl bootout gui/$(id -u)/org.worldtree.git-sync`로 한다. 다음 로그인 때도 중지하려면 사용자 Library/LaunchAgents의 org.worldtree.git-sync.plist를 해당 폴더 밖으로 옮긴다.
- 설치 시 검토한 스크립트를 .git 안에 복사해 실행한다. Git에서 새로 내려온 동기화 코드는 검토 후 Mac에서 `bash Tools/install-sync.sh`로 직접 갱신한다. SSH 개인 키는 Mac에만 둔다.
