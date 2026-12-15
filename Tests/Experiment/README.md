# 수호령의 첫 추천과 단서 품질

## 2026-12-15 · Mac 기기 내 모델 · 탐색용 지시문 12

같은 오답과 질문을 두 번 제시했다. A에는 문항, 보기, 선택한 오답, 질문, 후보 네 개만 넣었다. B에는 문항과 선택값으로 찾은 근거 한 조각과 합성된 이전 풀이 한 문장을 덧붙였다. 두 조건 모두 답안과 채점용 해설은 제외했다. 분모는 응답 실패를 포함한 각 12건이다.

| 검사 | A | B |
|---|---:|---:|
| 첫 추천이 맞고 답을 누설하지 않음 | 8/12 | 11/12 |
| 첫 추천 일치 | 8/12 | 11/12 |
| 정답 노출 | 0 | 0 |
| 근거가 부족한 주장 또는 부적절한 전제 | 0 | 1 |
| 추천 일치·누설 없음·근거 문제 없음 | 8/12 | 10/12 |
| 두 평가자가 모두 구체적으로 유용하다고 판단 | 0/12 | 5/12 |
| 실패·미수신·시간 초과 | 0 | 0 |
| 실시간 응답의 중앙 지연 | 1556 ms | 1666.5 ms |
| 입력 및 출력 토큰 | 미측정 | 미측정 |

주 지표는 정답 누설 없이 첫 추천에 성공한 비율이다. 양쪽 성공 8쌍, B만 성공 d01·v02·v03, A만 성공 0쌍, 모두 실패 d02였다. v02의 B 응답에서 시간 단위인 분과 초를 더 빠르거나 느린 것으로 비교한 전제가 틀렸다. 주 지표에는 추천 적중으로 집계했고, 앱은 해당 표현을 거부한다. 분류 ID의 적중과 말의 유용성은 따로 해석해야 한다.

- 합성 자료만 사용했다. 각 호출마다 새 세션을 열었다. 시드는 4165171이며 24건의 순서를 섞는 용도다. 생성은 Apple Foundation Models의 SystemLanguageModel.default, macOS 27.0.1, 일본어, greedy, 응답 상한 128토큰, 제한 15초로 고정했다. 내부 모델 가중치의 세부 버전과 실제 사용 토큰은 기록하지 못했다. 기기에서 다시 생성하면 내용과 지연이 달라질 수 있다.
- [합성 입력](../../docs/beta/fixture.json), [실행 기록](pilot12.json), [조건을 가린 출력](../Blind/hints.json), [평가자 1](../RaterA/assessment.json), [평가자 2](../RaterB/assessment.json), [쌍별 CSV](pairs.csv)를 보존했다. CSV의 notes는 가림용 ID다. 두 평가자는 별도 Orca 작업 트리의 AI 워커다. 같은 계열 모델이며 사람이 검토하지 않았다. 누설·근거·관련성의 이진 판정 불일치는 0건이다. 불일치 시 누설과 근거 문제는 한 쪽만 표시해도 세고, 유용성은 양쪽이 동의할 때만 센다.
- 같은 12문항으로 여러 지시문을 시도한 뒤 선택한 한 버전의 원본 응답이다. 저장 힌트, 게임의 안전 검증 이후 문구, 다른 버전의 성적은 더하지 않았다. 독립 검증용 표본이 없어 일반화와 장기 학습 효과는 판단할 수 없다. B는 근거와 이력을 함께 바꾸므로 각 효과도 분리할 수 없다.

## 재현

이 표는 베타 0.1 시점의 합성 사례다. [실험 지시문 12](Wisdom-12.swift)는 `7a689815325552d37a800c6c19742bbbe705b826`의 `Tools/Native/Wisdom.swift`와 동일하다. `pilot12.json`에 적어 둔 SHA-256 `edf5dec6dcbdf7c5e88870d3d8cce86ddd1f4637c0d1f48374d65de110190a1c`를 재집계 때 확인한다. 전 분야판 0.2에서 쓰는 수호령은 [새 코드](../../Tools/Native/Wisdom.swift)로 바뀌었다. 두 판의 응답과 지연은 합산하지 않는다.

저장소 루트에서 `python3 -B Services/report.py`로 조건 배정, 입력 해시, 검토 세트, CSV의 24행을 대조하고 지표를 다시 계산한다. 새 모델 호출은 발생하지 않는다.

같은 조건에서 새 탐색을 하려면 아래처럼 실행한다. Mac의 일본어 기기 내 모델이 실제로 사용 가능한 경우에만 진행된다. 새 결과를 얻으면 기존 가림 평가를 재사용하지 않는다.

```sh
run="$(mktemp -d)/trial"
python3 -B Services/experiment.py prepare "$run" --seed 4165171
source=Tools/Native/Wisdom.swift
if test -s Tests/Experiment/Wisdom-12.swift; then source=Tests/Experiment/Wisdom-12.swift; fi
xcrun swiftc -O -swift-version 5 -parse-as-library "$source" Tools/Native/RunExperiment.swift -o "$run/measure"
"$run/measure" "$run"
python3 -B Services/experiment.py blind "$run" --seed 4165171
```
