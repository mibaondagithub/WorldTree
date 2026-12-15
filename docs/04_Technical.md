# 04 · 기술 설계와 기기 검증

Mac 로컬을 통합 기준으로 삼는다. Unity + URP + C# + iOS 빌드 지원 + Xcode를 우선 검토한다. iPad Pro 11형 4세대, iPadOS 27.2, 128GB가 목표다. Xcode 26.5가 설치된 것으로 확인했으나 이 조합의 서명·설치·디버깅은 미검증이다. 기기 화면 원본과 고유 식별자는 저장하지 않는다.

## 첫 실기 시험

1. 기기 연결·신뢰·개발자 모드·서명 팀과 Xcode의 실행 대상 인식을 확인한다. 빈 앱을 설치해 실제 실행한다. 실패하면 오류와 지원 버전을 기록하고 호환 도구를 검토한다.
2. 가로 화면에서 터치 이동과 카메라 회전을 먼저 확인한다. Joy-Con 2의 표준 입력 인식 여부를 검사한 후 별도 BLE 시험 앱으로 좌우 버튼·축·재연결을 검증한다. BLE 공개 데모는 조사 단서이며 이 게임의 호환성 증명이 아니다. 실패해도 터치로 모든 발표 동작을 완주한다.
3. Unity 최소 장면을 실행한다. 제안 목표는 기기에서 10분 이동 중 30fps 이상 유지다. 프레임 시간, 메모리 추이, 발열과 실제 외부 출력 가독성을 기록한다. Mac에서는 같은 경로를 키보드로 시험한다.

## 모듈 경계

| 생산자 | 전달하는 데이터 | 소비자 |
|---|---|---|
| Input | Move, Look, Zoom, Interact, Answer, Tutor | 캐릭터와 UI |
| World | regionId, conceptId, spawnId | 지도·전투 |
| Battle | attemptId, questionId, choice, correct, hintUsed | 진화·지도·수호령 |
| Progress | unlockedEdges, mastery, genome, expression, stage | 지도와 캐릭터 |
| Tutor | mode, hintJa, sourceIds, suggestedConceptIds | 일본어 대화창 |

중복 attemptId는 한 번만 반영한다. 지역은 시드 기반으로 생성하고 주변 구역만 유지한다. 원경은 저해상도 지형으로 대체한다. 세계지도에는 지역 요약과 좌표만 넘긴다. 지식은 정수 ID, 공유 문자열, 지역별 압축 묶음으로 저장한다. 빌드마다 항목 수와 압축 전후 바이트를 비교한다.

전투는 작은 팝업, 교재는 전체 화면, 수호령은 분할 화면, 비석은 장면 내부, 특별 강의는 공중 투영이다. 일본어 줄바꿈과 수식 잘림을 실제 화면에서 확인한다.

공식 참고 자료
- [Apple 기기 사양](https://support.apple.com/ja-jp/111842)
- [Apple 개인 기기 테스트](https://developer.apple.com/help/account/basics/about-your-developer-account/)
- [닌텐도 개발 환경 공지](https://developer.nintendo.com/ja/home/developing-for-switch2)
- [Joy-Con 2 BLE 실험 예시](https://github.com/mascii/joy-con-2-web-bluetooth-api-demo)
