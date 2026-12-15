# 베타 0.1 재개 기록

RUN beta-20261215T072023Z · Orca run_8a01779dc6b5 · 시작 32db01b · 기준 b3bfc17b8a849db91d44aef12c1c038c16fb8f67 · 통합 codex/beta-01-072023. 주 저장소 main은 인도 전까지 유지.

| 역할 | Task | Dispatch | 원본 커밋 | 상태 |
|---|---|---|---|---|
| world | task_8d293e519d55 | ctx_c0310842e3e1 | 9094152 | 도보 지형 및 물레 병합 |
| art | task_9c41e864c8f3 | ctx_965b1a076263 | a4119e4 | 여우와 8마디 악보 병합 |
| map | task_060716eb3553 | ctx_c8d70ad1dc73 | 48aacb0 | 8개 지점과 워프 표시 병합 |
| battle | task_67a981b51757 | ctx_b36d6520696c | cea5784 | 12문항·시험 병합 |
| growth | task_800d1f2d96b4 | ctx_c528dbbaff14 | eba883b | 체급·탈피 병합 |
| tutor | task_fd911fed8429 | ctx_c95806ddd157 | b4fbed0 | 검증·실험 병합 |

- 비공개 base/beta-20261215T072023Z 양쪽 일치. VM의 Orca 코디네이터가 직접 최대 세 명의 Codex GPT-6.3 Astra 워커 배정. 각 HEAD가 기준 SHA와 일치. task/beta-20261215T072023Z/<role> 직접 fetch하고 검토 후 병합. 2차 통합 3146c15. 이전 Run을 다시 만들지 않는다.
- B0. Unity 6000.7.0f1 및 Xcode 26.5. 구체 시험 최초 실패의 원인은 미저장 빈 장면에 추가 장면 생성. 배치 모드에서 단일 장면으로 수정 후 내보내기와 일반 iOS 미서명 Release 컴파일 성공. 실제 게임은 다른 장면과 번들 ID.
- B1. 통합 트리의 Builds/Dev/walk03/play.log와 PNG. Mac Game View의 Input System Touchscreen 합성 입력. 초기 배치 모드 터치·캡처 실패. Game View에서 재현 후 중복 Began 처리와 첫 셰이더 컴파일 대기 수정. 산책 42.13초, 워프 없이 z=-5 → 79.002 → -5.046. 지도 회전 53.04°, 위치 0m, 각도 0°, 진척 유지. A·C·K 경로 관찰. B·D·E·F·G·L 통합 전.
- B2~B5. 다음은 수호령·문항·보상 연결과 두 지역 밀도, 음향 개선. Mac SystemLanguageModel 일본어 지원 확인, 실제 응답 실험 중. QA는 새 기준 SHA를 발행해 동일 Run에 배정한다.
- iPad USB·Xcode 기기 0, 유효한 서명 인증서 0. 사용자에게 연결 및 기존 계정 확인 요청. 실기 9항목 모두 미검증.
- 독립 재시작 walk04도 입력·지도·왕복 통과. 워프 전 z=-5 → 79 부근 → -5.009. 소요 42.20초. 두 세션 모두 Mac의 합성 터치 검증이다. 첫 모델 지시문은 합성 응답 24건을 반환했으나 분속과 초속의 차이를 놓친 사례가 있어 재설계한다.
