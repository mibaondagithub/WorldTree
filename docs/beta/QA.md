# 베타 0.1 검증 기록

**빌드 0.1-7a68981**　[검증 영상과 항목별 화면](../../Builds/Beta/0.1-7a68981/Evidence/index.html) · [오프라인 전체 여행](../../Builds/Beta/0.1-7a68981/Evidence/Journey.mp4) · [기기 내 모델 시험](../../Builds/Beta/0.1-7a68981/Evidence/Tutor.mp4)

Mac은 독립 실행 앱의 결과다. Apple M1 Pro, 32 GB, macOS 27.0.1, Unity 6000.7.0f1. Mac용 입력 재현은 Unity Input System에 가상 터치와 키보드 이벤트를 전달해 실제 UI를 동작시킨다. 원본 장면의 게임 상태와 렌더링, 오디오 출력을 기록했다. 여기서 **iPad**는 사용자 실물 기기를 뜻한다. 시뮬레이터 결과는 따로 구분한다.

## 9개 발표 항목

| 항목 | Mac | iPad | 관찰한 결과와 직접 열 수 있는 근거 |
|---|---|---|---|
| A　자유 이동 | 통과 | 미검증 | [첫 왕복](../../Builds/Beta/0.1-7a68981/Evidence/film/play.log)은 z = −5.000에서 시작해 [능선](../../Builds/Beta/0.1-7a68981/Evidence/film/06-ridge.png) 78.996을 거쳐 [−5.151](../../Builds/Beta/0.1-7a68981/Evidence/film/11-home.png)으로 귀환했다. [다른 경로](../../Builds/Beta/0.1-7a68981/Evidence/second/play.log)는 79.061 → −5.022. 양쪽 모두 첫 문제와 워프보다 먼저 다리를 양방향으로 걸었다. |
| B　지역 구분 | 통과 | 미검증 | [초원](../../Builds/Beta/0.1-7a68981/Evidence/film/02-plain.png)의 밀빛 길과 돌문, [수로](../../Builds/Beta/0.1-7a68981/Evidence/film/05-canal.png)의 청색 낙차와 구리 수차를 UI 없이 비교했다. [약 11초부터](../../Builds/Beta/0.1-7a68981/Evidence/Journey.mp4#t=11) 플루트와 낮은 호른의 교차를 들었다. |
| C　입체 지도 | 통과 | 미검증 | [쿼터뷰](../../Builds/Beta/0.1-7a68981/Evidence/film/07-quarter.png)에서 [세계수](../../Builds/Beta/0.1-7a68981/Evidence/film/08-atlas.png)로 전환해 [53.04° 회전](../../Builds/Beta/0.1-7a68981/Evidence/film/09-orbit.png) 뒤 [복귀](../../Builds/Beta/0.1-7a68981/Evidence/film/10-return.png). 두 세션 총 6회 기록에서 위치 차이 0.0000 m, 방향 차이 0.000°, 진척 버전 보존. |
| D　정오답 | 통과 | 미검증 | v01에서 60 선택 → [패배·거점](../../Builds/Beta/0.1-7a68981/Evidence/film/16-defeat.png) → [노트](../../Builds/Beta/0.1-7a68981/Evidence/film/17-notes.png) → [저장 단서](../../Builds/Beta/0.1-7a68981/Evidence/film/19-advice.png) → [반복 실패](../../Builds/Beta/0.1-7a68981/Evidence/film/21-prerequisite.png) → [재도전 성공](../../Builds/Beta/0.1-7a68981/Evidence/film/24-meadow-win.png). 거점 복귀 후에도 시도와 오답의 연결을 유지한다. |
| E　선택형 워프 | 통과 | 미검증 | 첫 정답과 단원 습득을 분리했다. v01 첫 승리로 [전이문 사용](../../Builds/Beta/0.1-7a68981/Evidence/film/24-meadow-molt.png), [물레](../../Builds/Beta/0.1-7a68981/Evidence/film/25-warp.png) wheel / physics (0, −0.211, 48)에 도착, [지름길 유지](../../Builds/Beta/0.1-7a68981/Evidence/film/26-shortcut.png), [전이 문제](../../Builds/Beta/0.1-7a68981/Evidence/film/27-transfer.png)로 연결된다. |
| F　실시간 질문 | 통과 | 미검증 | [일본어 자유 입력](../../Builds/Beta/0.1-7a68981/Evidence/live/18-typed.png) 후 [실제 응답](../../Builds/Beta/0.1-7a68981/Evidence/live/19-advice.png) 9,082 ms. [실행 기록](../../Builds/Beta/0.1-7a68981/Evidence/live/play.log)의 요청 ask-1과 오답 act1이 일치한다. 저장 힌트와 분리했다. |
| G　탈피 | 통과 | 미검증 | [체격 8,000 비교](../../Builds/Beta/0.1-7a68981/Evidence/film/30-twins.png)는 7,936에서 같은 수학 활동 +64로 뿔과 지느러미를 비교한 가속 예시다. [실제 첫 흔적](../../Builds/Beta/0.1-7a68981/Evidence/film/24-meadow-molt.png) → [두 번째 흔적](../../Builds/Beta/0.1-7a68981/Evidence/film/28-canal-molt.png) → [세 꼬리](../../Builds/Beta/0.1-7a68981/Evidence/film/33-length-molt.png) → [여덟 문제에서 별 고리](../../Builds/Beta/0.1-7a68981/Evidence/catalog/c-star-molt.png)로 이전 특징을 남겼다. |
| K　학문 분류 | 통과 | 미검증 | [분류표와 판본](FIELDS.md) 및 [6개 대분류와 42개 항목 열기 기록](../../Builds/Beta/0.1-7a68981/Evidence/catalog/play.log). 대분류·세부 분야 목록 누락 0. 현재 탐험과 채점은 자연과학 중 [수학 1.1](../../Builds/Beta/0.1-7a68981/Evidence/catalog/c-page1-1.png), [물리과학 1.3](../../Builds/Beta/0.1-7a68981/Evidence/catalog/c-page1-3.png)의 일부뿐이다. |
| L　음악 | 통과 | 미검증 | [63초 이후](../../Builds/Beta/0.1-7a68981/Evidence/Journey.mp4#t=63) 탐험에서 전투 현악으로 바뀌었다가 패배 효과와 함께 복귀한다. 4개 배경곡과 6개 효과음은 [독창적인 합성 편곡](ASSETS.md)이다. 게임 출력에서 직접 녹음한 스테레오 48 kHz, [RMS 0.0721 / peak 0.4819](../../Builds/Beta/0.1-7a68981/Evidence/film/capture.csv). |

## 세션과 입력 조건

| 증거 | 조건 | 확인 결과 |
|---|---|---|
| [film](../../Builds/Beta/0.1-7a68981/Evidence/film/play.log) | 1194×834, 프로세스 네트워크 거부, 저장 단서, 복습 생략 | 137.516초. 6개 탐험 목표와 단원 시험 4/5, 엽서, 타이틀과 물리 수로 새 출발. [녹화](../../Builds/Beta/0.1-7a68981/Evidence/Journey.mp4)는 실제 수집 프레임 2,568장을 30 fps로 인코딩했다. |
| [second](../../Builds/Beta/0.1-7a68981/Evidence/second/play.log) | 1120×840, 새 프로세스, 네트워크 거부, 복습 수락 | 74.204초. [선수 문제](../../Builds/Beta/0.1-7a68981/Evidence/second/22-review.png) 첫 정답만으로는 워프가 열리지 않았다. 원래 문제에 돌아와 같은 경로를 완주하고 [새 여행](../../Builds/Beta/0.1-7a68981/Evidence/second/39-new.png)을 확인했다. |
| [live](../../Builds/Beta/0.1-7a68981/Evidence/live/play.log) | 1194×834, 네트워크 거부, 기기 내 모델 사용 | 88.159초. 자유 입력과 모델 경로를 확인하는 단축 시험이다. 도보 왕복과 엽서가 빠지며 완주 수에 넣지 않았다. [녹화](../../Builds/Beta/0.1-7a68981/Evidence/Tutor.mp4)는 1,634장으로 만들었다. |
| [catalog](../../Builds/Beta/0.1-7a68981/Evidence/catalog/play.log) | 1120×840, 모든 분야·교재 경로 | 75.258초. 42항목을 개별 선택하고 12문항 모두 오답 → 단서 → 정답을 재생했다. 네 페이지의 노트, 최초 기록 재호출과 재도전, 25개 시도와 13개 저장 힌트, 중복 보상 방지, 네 단계 이름표 폭을 검사했다. |

네트워크 차단은 앱 프로세스에 한정한다. 원래 Mac의 통신·사운드 설정은 바꾸지 않았다. 각 증거 폴더의 `network.sb`와 `pass.txt`는 실행 조건과 종료 결과다. 게임 녹화만으로 성능을 추정하지 않는다. 입력 대기 시간을 줄여 자동화했으므로 이 수치는 신규 플레이어의 소요 시간이 아니다. [재현 방법](BUILD.md)에서 동일한 실행 경로와 별도의 검증 코드를 확인할 수 있다.

### 수호령

v01의 120 m / 2분 문제에서 60을 고른 합성 사례다. 예시 문구와 다른 「分で割ったのに、どうして違うの？」를 입력 이벤트로 전송했다. 빈칸의 예시 버튼은 쓰지 않았다. 기기 내 모델은 「分で考えるのに、なぜ秒を使うのかな？」라고 되물었다. 그 아래 오답 60이 분당 이동 거리일 수 있다는 설명은 미리 쓴 「手帳の補足」이다. 모델에 정답표를 보내지 않는다. 학습자 기록은 합성 데이터로 만들었다.

첫 실시간 시험은 iOS 내보내기와 동시에 진행했고 [15,033 ms에 시간 초과](../../Builds/Beta/0.1-7a68981/Evidence/live-timeout/play.log)로 [저장 응답](../../Builds/Beta/0.1-7a68981/Evidence/live-timeout/19-advice.png)을 보였다. 앱은 계속 동작했지만 실시간 판정에는 실패했다. 새 프로세스에서 같은 입력을 보낸 위 결과가 재시도다. 첫 실패의 원인을 부하로 단정할 수 없다.

[12쌍 탐색 실험](../../Tests/Experiment/README.md)의 A·B는 각각 별도 세션에서 12개씩 생성했다. 추천 적중과 정답 비누설을 함께 만족한 수는 8/12와 11/12, 지연 중앙값은 1,556 ms와 1,666.5 ms였다. 두 평가자 모두 직접 누설 0건으로 보았고 B에서 근거 부족 1건을 지적했다. 같은 사례에 맞춘 지시문과 두 AI 평가자를 사용했다. 독립 표본, 사람의 학습 효과, 실제 사용 토큰 수는 검증하지 않았다. 앱에서 확인한 9,082 ms는 이 실험의 중앙값과 구분한다.

### 회귀와 복구

- [regression](../../Builds/Beta/0.1-7a68981/Evidence/regression/play.log)에서 58.205초 동안 45개 조건과 23개 필수 화면을 대조했다. 지도 일곱 가지 표시와 두 손가락 입력, [비석](../../Builds/Beta/0.1-7a68981/Evidence/regression/r10-stone.png), 연타, 재패배, [긴 질문](../../Builds/Beta/0.1-7a68981/Evidence/regression/r11-long.png), 복습과 원문제 귀환, 중복 성장 방지, 노트 순서와 페이지, [시험 3/5](../../Builds/Beta/0.1-7a68981/Evidence/regression/r15-results.png), 막힘·추락 복귀, [세 꼬리](../../Builds/Beta/0.1-7a68981/Evidence/regression/r23-three.png) 후 [새 여행 한 꼬리](../../Builds/Beta/0.1-7a68981/Evidence/regression/r25-newborn.png)를 확인했다.
- [interrupt](../../Builds/Beta/0.1-7a68981/Evidence/interrupt/play.log)에서 23.387초 동안 9개 검사와 3개 필수 화면을 대조했다. 첫 요청은 화면을 떠나며 취소했다. 두 번째는 시험 시계에 지연을 넣어 [시간 초과 처리](../../Builds/Beta/0.1-7a68981/Evidence/interrupt/r20-timeout.png)를 유도했고 세 번째는 기다리는 도중 저장 힌트를 선택했다. 네 번째는 [실제 새 응답](../../Builds/Beta/0.1-7a68981/Evidence/interrupt/r21-reconnected.png)을 9,956 ms에 받았다. 다섯 번째를 보낸 뒤 여행을 새로 시작해 [이전 답이 나타나지 않음](../../Builds/Beta/0.1-7a68981/Evidence/interrupt/r22-clean.png)을 확인했다. 시험 시계에 넣은 16초는 모델의 실제 지연으로 세지 않았다.
- 이전 빌드 0.1-52ade3d의 일반 실행에서는 자동 시험 변수를 넣지 않고 별도로 열었다. [제목](../../Builds/Beta/0.1-52ade3d/Evidence/ordinary/00-start.png)에서 외부 마우스 이벤트로 [출발](../../Builds/Beta/0.1-52ade3d/Evidence/ordinary/02-cursor.png)하고 [걷는 화면](../../Builds/Beta/0.1-52ade3d/Evidence/ordinary/03-walk.png)을 확인했다. 이후 독립적인 움직임이 보여 그 창의 시험은 거기서 끝냈다. 이 관찰은 자동 완주 횟수에 넣지 않았다.

### 화면을 보며 고친 부분

초기 장면에서 다리와 수차가 보이도록 시선을 조정했다. 수로의 등꽃과 관측대, 초원의 바람에 흔들리는 깃발을 보강했다. [근접 화면](../../Builds/Beta/0.1-7a68981/Evidence/regression/r24-detail.png)에서 꼬리를 가리던 패널을 줄였고, 4대3 화면에서 마지막 형태 이름이 배경 밖으로 나온 부분은 실제 글자 폭을 재서 고쳤다. [수정 후 제4형태](../../Builds/Beta/0.1-7a68981/Evidence/catalog/c-earned.png)와 이전 단계 3개를 함께 재검사했다.

물레 앞에서 카메라를 돌린 채 상태창을 열자 [잉어가 화면을 막은 결함](../../Builds/Beta/0.1-52ade3d/Evidence/Tablet/canal/Screens/15-body.png)이 있었다. 주인공과 수호령을 별도 레이어에서 렌더링하고, 탐험 화면에서는 카메라 앞에 끼어든 생물이 옅어지도록 바꿨다. [같은 위치에서 재검사](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/canal/Screens/15-body.png)해 주인공의 얼굴·꼬리·지느러미와 수호령이 보이는 것을 확인했다. [재승리](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/canal/Screens/05-repeat.png)에도 물고기가 앞을 가리지 않았다. 왼쪽 인물 구역의 주황색 표본 비율은 수정 전 상태창 0%, 수정 후 4.40%, 재승리 3.28%였다. [Mac 재현](../../Builds/Beta/0.1-7a68981/Evidence/portrait/play.log)에서는 9.795초간 11개 검사와 10장을 확인했다. [상태창](../../Builds/Beta/0.1-7a68981/Evidence/portrait/water-fin.png)은 3.67%, [재승리](../../Builds/Beta/0.1-7a68981/Evidence/portrait/repeat-win.png)는 2.68%였다. 색상만으로 형태가 정상인지 판정하지 않고 캡처를 함께 확인했다.

## iPad 시뮬레이터에서의 별도 시험

Xcode 26.5의 iPad Pro 11인치 4세대, iOS 26.5 런타임. 가로 1194×834포인트, 2388×1668픽셀. 인도용 코드로 만든 별도 Release 앱에 외부 XCUITest가 탭과 드래그를 보냈다. 시험용 세션에서만 켜는 읽기 전용 관찰 코드가 화면·방향·진척을 기록했다. 각 시험의 XCTest 통과를 확인한 후 [독립 검사](../../Tests/Tablet/evidence.py)와 실제 캡처로 다시 확인했다.

| 시험 | XCTest 소요 | 확인한 내용 |
|---|---:|---|
| [launch](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/launch/Screens/) | 42.479초 | 10장. 출발 → 전투 패배 → 프로세스 종료 → [재실행](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/launch/Screens/06-reopened.png) → [반대쪽 가로 방향](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/launch/Screens/07-rotated.png) → 지도 → 복귀 → [휴식](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/launch/Screens/10-pause.png). |
| [journey](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/) | 131.010초 | 31장. 저장 모드로 출발, z=79.40의 능선, [학문 지도](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/06-tree.png), 왕복 인정, 패배 후 z=−5, 노트와 [저장 단서](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/13-hint.png), 재도전과 첫 탈피, [전이](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/17-warp.png), 두 번째 탈피와 비교, 종합시험, [기념 엽서](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/26-postcard.png), [새 세션](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/30-new-field.png). 프로세스 종료 확인 후 [다시 시작](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/journey/Screens/31-cold-start.png). |
| [resume](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/resume/Screens/) | 45.371초 | 9장. 홈 화면에서 복귀하면 일시정지 상태. 여행 재개 후 오답, [화면 키보드](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/resume/Screens/06-input.png)의 가나를 눌러 「なにをみなおす」를 입력, [확정](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/resume/Screens/07-entry.png)과 전송, [AI 응답 불가와 저장 힌트](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/resume/Screens/08-model-unavailable.png), 재도전. F에서는 제외한다. |
| [canal](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/canal/Screens/) | 62.190초 | 16장. 물리 수로에서 시작해 [지느러미](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/canal/Screens/04-fins.png), 같은 잉어에 재승리, 초원까지 걸어서 돌아간 후 물레로 귀환. 지름길은 닫혀 있고 해금·성장 중복 0. [회전과 핀치](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/canal/Screens/12-pinch.png) 뒤 z=49.41, 시선 43.6°, 진척 8 유지. [상태창](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/canal/Screens/15-body.png)과 닫은 뒤 조작 복귀 확인. |

시뮬레이터에서 재현할 때 첫 `resume`의 XCTest 종료 값과 내부 전이 판정이 달랐다. [한글 배열에서 입력한 실패 화면](../../Builds/Dev/Simulator/0.1-7a68981-resume/Screens/07-entry.png)에서 키보드가 버튼을 가리고 있었다. 첫 전환 도움말과 가나 배열을 구별하도록 [외부 입력 시험](../../Tests/Tablet/WorldTreeUITests.swift)을 수정했다. 실제 게임 파일은 유지했다. `0.1-7a68981-kana3`에서 언어 전환 1회와 일곱 글자 입력, 키보드 닫힘, 질문 후 [같은 문제 재도전](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/resume/Screens/09-retry.png)을 확인했다. [합성 문구 검사](../../Tests/Tablet/ConfirmedEntry.swift)는 이전 실패 화면을 거부하고 새 경로의 입력·확정·응답 화면 세 장에서 모두 같은 문구를 읽었다. 4개 시험의 검사 화면은 총 66장이다.

이 시험의 일본어 키보드 전환은 전용 시뮬레이터의 지구본 키를 사용한다. 실물 기기나 Mac의 입력기 설정은 바꾸지 않는다. 실제 단말의 소프트웨어 키보드 높이와 홈 버튼 복귀·회전은 따로 확인해야 한다.

## Mac 장시간 실측과 압축 복원

같은 1120×840 창, 네트워크를 거부한 새 프로세스, 한 번에 한 앱, 자동 터치와 일부 정지 화면 저장을 사용했다. 동영상은 기록하지 않았다. 제목부터 왕복과 시험을 지나 수로에서 출발한 다음 도보·패배·정답·지도·휴식·재도전을 반복했다. 게임 시간 606초가 지난 뒤 현재 반복을 끝내고, 프레임 통계는 처음 600초만 썼다. 메모리와 열 상태는 전체 관측이다.

| 항목 | [첫 측정](../../Builds/Beta/0.1-7a68981/Evidence/endurance/metrics.json) | [재측정](../../Builds/Beta/0.1-7a68981/Evidence/cadence/metrics.json) |
|---|---:|---:|
| 프레임 기록 길이와 반복 수 | 609.116초 · 순환 12회 · 지도 복귀 15회 | 649.663초 · 순환 13회 · 지도 복귀 16회 |
| 평균과 첫 600초의 총 프레임 | 56.605 fps · 33,963장 | 59.012 fps · 35,407장 |
| 1초 최저 및 해당 구간 시작 | 3 fps · 382초 | 15 fps · 48초 |
| 1초에 30프레임 미만 | 15 / 600구간 | 2 / 600구간 |
| 프레임 시간 중앙값 / 95 / 99백분위 | 16.690 / 18.875 / 49.012 ms | 16.692 / 17.877 / 20.532 ms |
| 100 ms 초과와 최장 프레임 | 10회 · 1072.638 ms | 13회 · 999.739 ms |
| 게임 RSS 중앙값과 최고치 | 309.77 → 173.84 · 최대 374.62 MiB | 308.31 → 173.77 · 최대 377.30 MiB |
| Unity 할당 중앙값과 최고치 | 226.14 → 228.24 · 최대 233.72 MiB | 216.74 → 218.74 · 최대 218.93 MiB |
| 관리 힙 중앙값과 최고치 | 3.35 → 4.73 · 최대 5.04 MiB | 3.33 → 4.79 · 최대 5.04 MiB |
| macOS 열 상태 | nominal 123회 | nominal 131회 |
| 현재 배경곡이 재생 상태가 아닌 프레임 | 0장 | 0장 |

두 번 모두 10분 평균 30 fps 목표를 넘겼다. **매초 30 fps 이상 유지는 두 번 모두 실패**했다. 첫 측정은 배터리 사용 중 시작했다. 재측정은 전원을 연결하고 앱 외부의 시계도 읽었다. 조건이 다르므로 결과 차이를 수정 효과나 전원 차이로 단정할 수 없다.

- [첫 실행](../../Builds/Beta/0.1-7a68981/Evidence/endurance/play.log)에서 382초와 396초 부근의 탐험 프레임 두 개가 각각 1초를 넘겼다. [두 번째 실행](../../Builds/Beta/0.1-7a68981/Evidence/cadence/play.log)에서는 48~49초에 15 fps, 489~490초에 24 fps였다. 전자는 패배 화면에서 49.258초에 완료된 약 1초짜리 프레임과 겹친다. 후자는 탐험 중 657.7 ms가 걸렸다. 구간별 프레임 수는 종료 시각을 기준으로 센다.
- [별도 시계](../../Builds/Beta/0.1-7a68981/Evidence/cadence/timer-summary.json)의 49,433개 깨어남 간격은 중앙값 12.40 ms, 최장 61.83 ms였다. 게임에서 100 ms를 넘은 13개 프레임 가운데 80 ms 넘는 외부 지연과 겹친 프레임은 0개였다. 실제 시간 49초대의 긴 프레임 중 가장 긴 외부 간격은 14.52 ms다. 프레임 파일 생성 시각에 맞춰 오차 여유를 양쪽에 20 ms씩 둔 근사 비교다. 정지 화면 저장, 게임 로직, GPU나 시스템의 기여율은 아직 분리하지 못했다.
- 프레임 기록은 마지막 상태 검증을 마치기 직전에 멈췄다. 게임 종료 표시는 각각 609.190초, 649.709초다. 두 실행 모두 지도 복귀·오답·해금·단계·보상 검사와 정상 종료를 확인했다. 메모리는 시작 시 준비 구간을 지난 표본의 처음·끝 30초 중앙값과 최고치다. 두 시험에서 관리 힙과 Unity 할당량이 소폭 증가했다. 장시간 누수 여부까지는 단정하기 어렵다. 음악은 현재 악곡의 재생 플래그를 확인했으며 실제 음색은 별도 녹음에서 들었다.

### 압축 복원 시험

[Mac 앱 압축본](../../Builds/Beta/0.1-7a68981/WorldTree-macOS.zip)은 77,581,132바이트다. [파일 대조 결과](../../Builds/Beta/0.1-7a68981/Evidence/portable/summary.json)에서 원본과 복원본의 파일·링크 189개 및 앱 서명을 확인했다. 임시 폴더에서 원본 앱과 프로젝트의 Assets, Library, Packages, ProjectSettings, Git, Codex 작업 트리 및 네트워크 접근을 차단한 채 복원본을 열었다. 첫 제목 캡처까지 7.357초가 걸렸다. 자동 시험의 준비·대기 시간이 포함된다. 물레 옆의 상태창, 첫 탈피와 재승리를 포함한 11개 검사와 10장 촬영을 통과했다.

[Unity 소스 압축본](../../Builds/Beta/0.1-7a68981/WorldTree-Unity-source.zip)에는 빌드 커밋의 226개 파일과 여는 방법을 넣었다. 93개의 메타 파일을 포함해서 압축 파일 각각의 내용을 Git blob과 대조했다. 별도 Mac에서 재빌드한 결과는 미검증이다.

### 자동 조작 없는 실행

전용 가상 기기를 완전히 종료했다가 [시뮬레이터 실행 도구](../../Tools/open-simulator.command)로 다시 부팅했다. 회전 정보가 있는 원시 이미지의 저장 순서에 의존하지 않고 [사용자가 보는 창](../../Builds/Beta/0.1-7a68981/Evidence/Tablet/window5.png)을 확인했다. 가로 방향에 제목과 「はじめる」가 똑바로 보였다.

일반 Mac 앱을 주 저장소의 `4e43017`에서 다시 열었다. [시작 화면](../../Builds/Beta/0.1-7a68981/Evidence/ordinary/00-start.png)에서 일본어 표시명, 수학 초원 출발지와 「はじめる」를 확인했다. 창 콘텐츠는 1194×834, 포인터 입력이며 시동 로그는 `WT boot 0.1 1194x834 input=pointer`였다. 이 실행에는 `WT_PROOF`를 지정하지 않았다. 이 화면 확인은 앞의 두 번의 자동 완주와 분리한다.

### 보관본과 검사 도구

- [시연 ZIP](../../Builds/Beta/0.1-7a68981/index-presentation.zip)에 선택한 PNG 52개와 두 녹화, 단일 HTML이 있다. 이를 다시 읽어 55개 모두 원본과 대조했다. 영상의 장, 화면 전환, 양국어 표시와 390×844 레이아웃은 외부에 열지 않은 Mac 내부 웹 서버와 Playwright를 사용했다. 시연 중에 서버를 둘 필요가 없도록 링크와 영상 경로는 모두 상대 경로다. 브라우저의 파일 직접 열기 모드는 자동 시험하지 않았다.
- [Mac 주 저장소 검사](../../Tools/replay-beta.sh)에서 두 영상의 전체 디코딩, 시뮬레이터 화면의 가나 판독과 수차 옆 인물 검사, 에러·학습·지도·성능·보관본을 대조했다. Mac과 VM은 [단위 검사](../../Tests/QA/) 25개와 실험 집계를 통과했다. Mac에서 추가로 C# 가이드 자체 시험과 12개 합성 사례 대조, 합성 실험의 짝짓기와 가림 평가 집계 두 건과 실제 앱 보조 프로세스의 잘못된 요청 거절 10건을 확인했다.

## 인도 판정

| 구분 | 실제로 확인한 범위 |
|---|---|
| Orca 분업 | 통과. [상태 문서](STATUS.md)의 9개 원본 커밋 전부 이 게임 빌드의 조상이다. 직접 회수한 분기와 원본 병합 기록을 보존했다. |
| 게임 베타 | Mac에서 통과. B1~B4의 독립 오프라인 완주 2회. 수학 초원과 물리 수로, 4개 개념과 채점용 12문항이다. 상태는 여행 중에만 저장한다. |
| iPad 인도 | 일부 완료. 게임 전용 내보내기와 일반 iOS 대상 무서명 Release 컴파일·링크 통과. 개발 서명·실물 설치·첫 실행·종료 후 재실행·터치 완주·오프라인·발열은 미검증이다. |
| 수업 발표 | Mac에서 9/9 증거가 있다. 실시간 모델은 지연과 실패 사례도 있다. 시뮬레이터는 실물 통과 수에 넣지 않는다. 실제 수업 판정과 초심자 소요 시간은 미검증이다. |

실제 빌드의 `Unity-iPhone` 스킴에서 일반 iOS 대상은 확인했다. 실물 iOS 대상, 페어링된 사용 가능 iPad Pro, 유효 개발 신원, 로컬 프로파일, 프로젝트 지정 팀을 각각 0개로 집계했다. 기기 정보와 인증 자료는 수집물에서 제외했다. iPadOS 27.2 실물 지원, Joy-Con 2, 개발 서명과 기기 신뢰는 미검증이다. 마지막으로 확인된 단계와 재개 명령은 [STATUS](STATUS.md)와 [BUILD](BUILD.md)에 있다.

빌드와 시험 재현에는 [개발 인계](BUILD.md)를 따른다. `bash Tools/replay-beta.sh 0.1-7a68981 check`는 이 Mac에서 이미 보존된 결과를 다시 검사한다. 재생과 수집에는 외부 공개나 유료 API가 필요하지 않다.
