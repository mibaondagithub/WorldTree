# 42개 분야 탐구판 검증 기록

**「エーツ・ハッダアット・トーヴ・ヴァーラー」 0.2**　`iq-all42-05`　게임 커밋 `1412f6b6b3653ddac02f124e688a6e5be69109b2`

[Mac에서 시작](../../Builds/Beta/iq-all42-05/Play-Inquiry.command) · [플레이 안내](INQUIRY_PLAY.md) · [실행 화면 504장과 시연 영상](../../Builds/Beta/iq-all42-05/WorldTree-Inquiry.html) · [수차 시연](../../Builds/Beta/iq-all42-05/WorldTree-Inquiry.mp4) · [서장 완주](../../Builds/Beta/iq-all42-05/WorldTree-Adventure.mp4)

## 무엇을 시험했나

| 환경 | 시험한 내용 | 결과와 범위 |
|---|---|---|
| Mac, Apple M1 Pro, Unity 6000.7.0f1 | Unity Input System의 가상 터치로 본편 실행. 게임 프로세스의 외부 통신을 차단. 모델은 이 Mac에서 추론 | [실시간과 저장 자료 각각 168개](INQUIRY_42.md). 각 분야의 8개 높이에서 들어가 원래 장으로 돌아온 336개 사례도 확인 |
| 독립 Mac 사본 | 압축 전후의 파일 207개와 코드 서명을 비교. 새 경로에서 원래 프로젝트와 네트워크 접근 차단 | [홈까지 3.657초, 캐릭터 시험 완료](../../Builds/Beta/iq-all42-05/Evidence/portable/summary.json). 별도 사본에서 모델 사용을 강제로 끄지 않은 채 수동 탐구 4단계 완료 |
| iPad Pro 시뮬레이터 | XCTest가 앱에 입력. 설치 사본의 6개 파일과 제품 해시 대조. 가로 1194×834pt. 이 시험에서 네트워크 차단 여부는 측정하지 않음 | [저장 자료 168개](INQUIRY_42_SIM.md). 신규 실시간 추론 168개는 미지원. 6개 분야 묶음과 기존 8개 시나리오에서 [303장](../../Builds/Beta/iq-all42-05/Evidence/Tablet/checks.json)을 확인 |
| 실제 iPad | iOS용 Xcode 내보내기와 arm64 무서명 컴파일 | 실물 연결을 보류했다. 서명·설치·실행, 회전·절전·터치, 기기 스피커와 이어폰은 미검증 |

Mac 앱에는 지정 음원이 포함된다. [Mac ZIP](../../Builds/Beta/iq-all42-05/WorldTree-macOS.zip)과 [소스 ZIP](../../Builds/Beta/iq-all42-05/WorldTree-Unity-source.zip)의 용도가 다르다. 소스 보관본은 게임 커밋의 703개 파일과 안내문으로 구성하며, 개인 음원과 가중치를 포함하지 않는다. 원래 Mac의 `Builds/Dev/Score`와 `Builds/Dev/Inquiry`를 유지해야 같은 환경에서 재생성할 수 있다. [기기용 Xcode 프로젝트](../../Builds/Beta/iq-all42-05/iOS/Unity-iPhone.xcodeproj)는 시뮬레이터 내보내기와 별개다.

## 발표에서 재현할 아홉 동작

| 항목 | 이번 버전에서 확인한 동작 | 다시 보려면 |
|---|---|---|
| A | 전이문이 잠긴 상태로 초원에서 다리와 수로를 지나 능선까지 걸었다가 출발점으로 돌아왔다. 관찰·연구소 종료 시 위치와 진행이 유지됐다. | [산책과 재도전 녹화](../../Builds/Beta/iq-all42-05/WorldTree-Adventure.mp4) |
| B | HUD를 숨긴 초원과 수로의 지형, 돌, 수차와 윤곽을 확인했다. 새 선곡 지시에 따라 경계에서는 여행곡이 이어진다. | [초원](../../Builds/Beta/iq-all42-05/Evidence/off/02-plain.png) · [수로](../../Builds/Beta/iq-all42-05/Evidence/off/05-canal.png) |
| C | 공명 후 지도의 카메라를 원위치로 돌렸다. 수차 시연에서 닫기 전후 거리 0.0000, 각도 0.000°, 지역과 진척 동일. 시뮬레이터에서도 수로에서 복귀했다. | [입체 지도](../../Builds/Beta/iq-all42-05/Evidence/demo/07-map.png) · [복귀 기록](../../Builds/Beta/iq-all42-05/Evidence/demo/play.log) |
| D | 속력 문제 오답 60, 패배·기록·단위 힌트·재도전·승리. 연구 단계의 철학 문제에서는 두 오답이 복습 한 항목으로 합쳐졌다. 역수업의 실패는 본편 채점에 들어가지 않는다. | [속력](../../Builds/Beta/iq-all42-05/Evidence/off/17-notes.png) · [집단인식론](../../Builds/Beta/iq-all42-05/Evidence/philosophy/14-notes.png) |
| E | 승리한 뒤 전이문을 직접 선택해 수차 앞에 도착했다. 전이 경로가 지도에 남았다. 철학과 경제학의 왕복, 책갈피 복구와 재보상 방지도 확인했다. | [도착](../../Builds/Beta/iq-all42-05/Evidence/off/25-warp.png) · [경제학의 길](../../Builds/Beta/iq-all42-05/Evidence/economics/19b-road.png) |
| F | 유라에게 「分で割ったのに、どうして違うの？」를 입력했다. 선택한 60과 시간 단위 오답을 반영한 기존 기기 내 모델의 응답이 6,939ms 후 채택됐다. 두 오프라인 완주에서는 저장 힌트를 사용했다. | [기존 실시간](../../Builds/Beta/iq-all42-05/Evidence/tutor/19-advice.png) · [저장](../../Builds/Beta/iq-all42-05/Evidence/off/19-advice.png) |
| G | 8,000 XP로 맞춘 두 이력의 외형을 비교했다. 6개 계통 문양과 별도 골짜기 모습, 재시작과 연습 전후 불변을 확인했다. | [비교 장면과 보상 기록](../../Builds/Beta/iq-all42-05/Evidence/off/play.log) |
| K | 6개 대분류, 42개 세부 분야, 본편 336장·1,008문항, 서장 12문항. 공방 42개와 이야기 7개, 축제·구름고래의 성공과 실패, 저장 후 복귀를 확인했다. 기존 화면 17,685개 조합의 레이아웃 검사에서 신고된 문제 0건. | [전체 조합](../../Builds/Beta/iq-all42-05/Evidence/matrix/play.log) · [구름고래](../../Builds/Beta/iq-all42-05/Evidence/wind/play.log) |
| L | 홈과 홈 도움말에 늴리리야 inst, 플레이 중 여섯 곡을 사용한다. 초원·수로의 탐험과 전투 4구간의 1초짜리 게임 출력을 MP3와 대조해 상관계수 0.9996 이상을 확인했다. | [게임 녹음](../../Builds/Beta/iq-all42-05/WorldTree-BGM.m4a) · [장면 대조](../../Builds/Beta/iq-all42-05/Evidence/scene-audio.json) |

B·L에 적용한 음악 기준은 감독이 지정한 여섯 곡의 무작위 재생과 v2의 탐험·전투 연속 재생이다. 초기 기준서에 적힌 지역별 고정 음색과 오케스트라 장르를 이번 선곡의 합격 조건으로 세지 않았다. 게임 소리를 녹음한 위치는 Mac의 Unity AudioListener다. 실물 iPad의 외부 출력은 아직 듣지 못했다.

## 실시간 추론과 비교 실험

[수업 기술과 모델 구성](INQUIRY_MODEL.md) · [비교 실험과 혼동표](../../Builds/Beta/iq-all42-05/Evidence/comparison/results.md) · [저장 검색 비교](../../Builds/Beta/iq-all42-05/Evidence/comparison/saved-search.md) · [그림·인용 검토](INQUIRY_REVIEW.md)

각 분야에서 한 번씩 관찰 → 검색 → 근거 선택 → 실험 제안 → 비교 → 해석 → 설명 판정을 거쳤다. [294개 실행 단계](../../Builds/Beta/iq-all42-05/Evidence/live/stages.tsv)에는 모델명, 리비전과 지연이 남는다. 별도 [수동 세션](../../Builds/Beta/iq-all42-05/Evidence/manual/journey.tsv)은 모델을 호출하지 않았다. 모형의 기준값과 정답은 게임이 계산·판정한다. 외부 통신 차단 여부와 실시간 추론 여부는 별개다.

| 기능 | 비교 결과 | 해석할 때 유의할 점 |
|---|---|---|
| 04 万象の瞳 | 42개 모형의 정면과 측면에서 CLIP의 텍스트 1순위 40/84. 자세별 이미지 비교까지 반영한 후보 84/84, Qwen3-VL로 관찰 단서를 고른 최종 결과 84/84. 빈 전시대 42장 오등록 0건. 계곡의 수차·다리 20/20, 배경 10장 및 가림 2장 오등록 0건. | 후보 단계가 이미 84개를 맞혔다. 향상 폭 전체를 VLM 덕으로 돌릴 수 없다. 새로운 화풍이나 실물에는 적용하지 않았다. |
| 01 知の共鳴 | 기본 24문항의 상위 3개 안에 목표 장이 든 횟수는 기존 목차 0, 저장 자료 23, E5 24. 무관 질의 기권은 각각 6/6, 4/6, 6/6. 분야별 84문항에서 저장과 의미 검색 모두 84/84. 의미 검색 첫 순위 69/84. | 전체 후보의 근거 223건을 본문과 대조했다. 대상 장 84건 중 강조 표현까지 검증한 50건은 AI応答, 인용문 선택만 검증한 34건은 AI選択이다. 84건을 직접 읽은 결과 14건은 앞뒤 문맥이 더 필요했다. |
| 18 世界樹研究所 | 분야별 42쌍의 관측을 독립 계산·자료와 대조하고 모델에 돌려주었다. 승인되지 않은 인자 42건을 거절했다. 수차 36개 조건에서 오차 0.001W 이내, 단일 변경 12/12. 낙차 3m → 1.5m일 때 축 출력 90W → 45W. | 실험 제안은 모델이 하고 플레이어가 확인한다. 수치나 허용 범위는 코드와 교재에 따른다. 이전 세션, 중복, 화면을 떠난 뒤의 응답을 거부했다. |
| 11 逆授業 | 42개 분야의 5가지 합성 설명 210건에서 언어 모델의 첫 분류는 55건, 교재·표현 비교까지 반영한 게임 판정은 210건이 일치했다. 별도 요물 대사 84/84. 수차는 예시 없이 26/30, 예시 하나로 26/30, 보충 41/50. | 수차에서 언어 모델 첫 분류는 각각 7/30, 6/30이다. 예시를 한 개 추가한 효과는 입증되지 않았다. 최종 판정도 오분류가 남아 직접 고치고 두 개념과 별도 응용 문제를 풀어야 한다. |

530건은 합성 문항의 비교 시험으로 예시 유무를 바꿔 실행한 횟수도 포함한다. 다른 요물 대사 84건과 개발용 질문은 그 분모에서 제외했다. 42개 전시 질문은 개발에 사용했고, 별도 작성자가 만든 질문과 초기 오분류도 반복 점검했다. 실제 학습자의 자유문장에 일반화되는 정답률과 교육 효과는 미검증이다.

## 문제를 고친 과정

- [묶음별 첫 결과](INQUIRY_PROGRESS.md)와 [Orca 70건](INQUIRY_ORCA.md)에 작업 ID, 기준과 반환 커밋을 기록했다. 구현과 검토를 분리해 한 번에 세 워커 이내로 운용했다. Mac 총괄이 Unity·Xcode·모델 연결과 재시험을 맡았다.
- 초기 저장 경로에서는 대상 장 바로가기로도 계속 진행되어 실제 질문 검색의 누락을 놓칠 수 있었다. 본문을 검색해 상위 세 장 안에 목표 장이 들어야 통과하도록 바꿨고, 42개 분야의 두 경로를 처음부터 다시 실행했다.
- 교재 문장이 중간에 잘리지 않도록 문장 경계와 시작 위치를 검증했다. 5.3 교육과 5.9 기타 사회과학처럼 단독 인용으로 의미가 불충분한 경우 도감의 **근거**에서 앞뒤 개념과 예시를 함께 읽을 수 있다.
- 손상 색인이 있는 시험용 복사본은 [같은 질문으로 저장 검색](../../Builds/Beta/iq-all42-05-badindex/Evidence/retry/02-keyword.png)으로 넘어갔다. 원본의 색인과 서명은 유지했다. 연속 탭, 사진·실험 지연 응답과 일본어 입력 중 일시정지에서 [중복 적용과 기록 변경을 검사](../../Builds/Beta/iq-all42-05/Evidence/inqInterrupt/play.log)했다.
- 기존 수호령의 본편 자유 질문 첫 6건 중 4건만 실시간 답변을 채택했다. 철학 6.3과 수학 1.1은 답을 확인하지 못해 각각 [철학](../../Builds/Beta/iq-all42-05/Evidence/spirit/10-saved.png)과 [수학](../../Builds/Beta/iq-all42-05/Evidence/spirit/13-saved.png)에서 저장 표기를 확인했다. 4개 신규 기능의 성공 건수와 따로 관리한다.

## 음악이 이어지는지 확인한 방법

1. [전곡 재생 로그](../../Builds/Beta/iq-all42-05/Evidence/inqMusicFull/play.log)에서 앱에 넣은 여섯 곡을 건너뛰지 않고 672.29초 동안 추적했다. 홈 → 6 → 5 → 3 → 1 → 2 → 4 → 3 → 홈 순이었다. 번호는 [여행곡 목록](INQUIRY_PLAY.md)의 순서다. 각 곡이 끝나기 2.148~2.256초 전에 다음 곡이 시작됐다. 한 바퀴가 끝나고 곡 4 다음에 곡 3이 나왔으며, 탐구와 일시정지 화면을 거쳐 홈의 늴리리야 inst로 돌아왔다. [게임의 40,132프레임](../../Builds/Beta/iq-all42-05/Evidence/inqMusicFull/frames.csv) 중 두 음악 소스가 동시에 멈춘 프레임은 0개였다.
2. [짧은 출력 녹음](../../Builds/Beta/iq-all42-05/Evidence/inqMusic/audio-match.json)은 곡 끝으로 이동하는 별도 시험에서 뽑았다. 홈을 포함한 9개 재생 표본 모두 지정한 원곡과 가장 가까웠다. [전환 8구간](../../Builds/Beta/iq-all42-05/Evidence/mix.json)을 10ms씩 나눈 1,692개 구간 중 –100dBFS 미만 0개, 가장 작은 값 –86.75dBFS였다. 전곡 세션의 전체 파형을 녹음한 것은 아니다.
3. [게임에서 쓰는 추첨 코드](../../Assets/Core/ScoreBag.cs)로 12,800바퀴, 76,800회 뽑았다. 한 바퀴에 중복이 없고 바퀴 경계의 연속 중복도 없었다. 720가지 순서를 모두 관측했다. 모든 순서의 확률이 완전히 같다는 주장은 하지 않는다.

## 지도 왕복과 로컬 추론의 성능

[측정치와 단계별 응답 시간](../../Builds/Beta/iq-all42-05/Evidence/quality.md) · [끄기 20회](../../Builds/Beta/iq-all42-05/Evidence/inqCycleOff/cycles.tsv) · [켜기 20회](../../Builds/Beta/iq-all42-05/Evidence/inqCycleOn/cycles.tsv) · [검증 자료](../../Builds/Beta/iq-all42-05/Evidence/quality.json)

같은 Mac에서 외부 통신을 차단한 채 1194×834로 측정했다. 30초마다 지도를 열고 돌리고 닫았다. 두 번째 세션은 필드로 돌아올 때마다 수차를 찍고 도감에 등록한 뒤 관련 장과 근거를 검색했다. 20회 동안 도감의 수차는 한 항목을 유지했다. 두 세션 모두 복귀 시점의 성적과 위치가 유지됐고, 시작 3초 이후 음악 소스의 동시 중단을 관측하지 않았다.

| 조건 | 길이 | 평균 fps | p95 프레임 시간 | 3초 뒤 33.33ms 초과 | 게임 최대 RSS | 게임과 자식의 합산 최대 RSS |
|---|---:|---:|---:|---:|---:|---:|
| 탐구 끄기 | 601.72초 | 59.68 | 17.21ms | 지도 1회 | 397.5MiB | 397.5MiB |
| 탐구 켜기 | 601.70초 | 59.69 | 17.21ms | 필드 2회 | 410.0MiB | 3,849.4MiB |

게임 시작 직후 홈에서 각 1회 100ms를 넘겼다. 끄기 181.97ms, 켜기 164.91ms였다. 3초 이후의 가장 긴 프레임은 각각 43.14ms, 43.42ms였고 탐구 화면 3,326프레임의 최장 시간은 31.87ms였다. 두 조건 모두 평균과 p95가 30fps 목표를 충족했다. 열 상태는 5초 간격으로 각 120번 관측한 범위에서 모두 정상이다. RSS에는 공유 페이지가 중복될 수 있다. 이 두 사례로 다른 기기나 장시간 플레이의 성능을 보장할 수 없다.

[응답을 읽는 코드](../../Assets/Core/InquiryPipe.cs)의 `BufferedBytes`는 배열 용량이다. 측정 코드가 복귀 시 용량도 0으로 가정해 이를 정정했다. 켜기 20회의 복귀 시점에 매번 65,536바이트였고 마지막 취소 뒤 0이었다. 촬영 요청과 대기 중인 응답도 남지 않았다. [동일 소스의 별도 검사](../../Builds/Beta/iq-all42-05/Evidence/pipe.ExD6ASpd/result.txt)는 합성 콜백을 사용해 요청 복사본과 응답의 사용 범위를 확인했다. 정상 처리, 전달 오류와 파싱 예외를 포함한 일곱 차례 모두 비워졌다. 이 검사는 `bash Tools/test-inquiry-bytes.sh iq-all42-05`로 재현한다. 실제 모델을 쓴 횟수에는 넣지 않았다.

수차 시연과 전 분야 여정에서 각 세션의 첫 번째 촬영 결과는 중앙값 1.654초, 이후는 0.465초였다. 역수업 판정은 반복 41건의 중앙값 1.929초, p95는 4.037초였다. 실제 화면에서 기다리는 시간이며 단계별 표본과 제한 시간은 위 상세 표에 있다. 실시간 기능의 취소와 저장 자료 전환을 유지했다.

## 도보로 본 전 분야와 리듬

[42개 분야별 화면과 여행곡](../../Builds/Beta/iq-all42-05/Evidence/quality.md#도보와-여행곡) · [순회 직후의 기록](../../Builds/Beta/iq-all42-05/Evidence/trek/90-ledger.png) · [전이 없는 경로](../../Builds/Beta/iq-all42-05/Evidence/trek/play.log)

검증용 새 세션에서 가상 조이스틱을 누른 채 첫 분야는 맨 위로, 두 번째는 맨 아래로 이동하는 순서를 반복했다. 42개 분야를 거쳐 첫 지점으로 복귀했다. 18분 1.79초가 걸렸다. 336개 지점에 방문했고 푼 문제와 사용한 전이문은 0개였다. 42개 연결을 모두 미리 준비했다. 다리 통과 시점의 앞뒤 약 0.45초에서 구한 최장 프레임 시간은 중앙값 20.796ms, p95 22.239ms, 최대 23.479ms였다.

도보 순회의 64,546프레임에서 음악 소스가 모두 멈춘 경우는 없었다. 42개 다리 모두 경계 직전과 직후의 곡이 같았고, 곡이 바뀐 열 번은 이전 곡이 2.218~2.260초 남았을 때였다. 순서는 1 → 2 → 3 → 5 → 6 → 4 → 3 → 6 → 2 → 4 → 5였다.

같은 Mac 앱에서 시작해 끝낸 46개 시험을 모아 첫 여행곡을 대조했다. 1번부터 6번까지 각각 4·8·8·7·9·10회였다. 여행곡이 시작된 기록은 129건이며 여섯 곡을 모두 뽑은 8묶음과 일부만 재생한 묶음에서 연속 중복 및 묶음 안 중복이 없었다. 곡 끝으로 이동한 짧은 시험도 포함한다.

## 홈 반복과 수호령 추가 확인

- [홈 대기 시험](../../Builds/Beta/iq-all42-05/Evidence/idleTitle/receipt.json)은 학습 기록을 격리하고 외부 통신을 막은 새 창에서 진행했다. 시작 후 조작을 하지 않았다. 113.653초, 113.522초 간격으로 같은 반주가 총 세 번 시작했다. 자동으로 여행곡을 틀지 않았다. 이 값은 0.1초 간격으로 시작 기록을 읽은 시각의 차이다. 두 번째 반복까지 확인하고 시험 창을 정상 종료했다. `python3 -B Tools/inquiry_home.py iq-all42-05 local-home-02`로 되풀이할 수 있다.
- 본편에서 동일한 6개 합성 질문으로 [첫 번째](../../Builds/Beta/iq-all42-05/Evidence/spirit/play.log)·[두 번째](../../Builds/Beta/iq-all42-05/Evidence/spirit2/play.log)·[세 번째](../../Builds/Beta/iq-all42-05/Evidence/spirit3/play.log) 세션을 열었다. 매번 4건을 실시간으로 채택하고 2건을 저장 힌트로 처리했다. [취소·시간 초과 시험](../../Builds/Beta/iq-all42-05/Evidence/interrupt/play.log)에서는 이전 요청을 취소하고 별도 요청에 시간 초과를 주입했다. 이후 새 요청에서 6,411ms로 답하고, 세션 재시작 뒤 지난 답변이 남지 않았다.
- 같은 실행본의 수호령에 합성 질문만 별도로 전송했다. [본편과 동일한 여섯 질문](../../Builds/Beta/iq-all42-05/Evidence/guardian-main.jsonl)은 4건 채택됐다. 이때 제외된 철학 응답에서 한자 숫자가, 수학 응답에서 이동 표현이 감지됐다. 모두 일반 검사에서 막힐 수 있는 표현이다. [다른 분야](../../Builds/Beta/iq-all42-05/Evidence/guardian-held.jsonl)는 1/6, [서장](../../Builds/Beta/iq-all42-05/Evidence/guardian-valley.jsonl)은 2/2가 기준을 충족했다. 게임에서 제외된 원문과 동일하다고 가정하지 않았다. 기존 수호령이 자유 질문에 항상 새로운 답을 주지는 못한다. 원래 정답 노출·조작 지시 차단 규칙은 유지했다.
- 진단 명령은 아래와 같다. `--summary-only`는 판정·시간·필터 유형을 남기며 모델 문장은 기록하지 않는다. 결과 파일은 매번 새 경로에 쓴다.

```sh
base=Builds/Beta/iq-all42-05
for part in main held valley; do
    python3 -B Tests/QA/compare_responses.py "$part" --summary-only \
        --helper "$base/Mac/WorldTree.app/Contents/Helpers/TreeTutor" \
        --out "$base/Evidence/repeat-02-$part.jsonl"
done
```

## 기록을 확인하거나 별도 세션을 재현하려면

원래 Mac의 저장소 루트에서 실행한다. 실행 중인 게임은 건드리지 않는다. [실행본 목록과 해시](../../Builds/Beta/iq-all42-05/Evidence/release.json), [SHA256SUMS](../../Builds/Beta/iq-all42-05/SHA256SUMS)는 개인 파일과 함께 로컬에 보관한다. 검사 대상은 이 폴더에 고정한 `1412f6b` 실행본이다. 검증 도구와 문서는 이 커밋 이후에도 갱신했다.

```sh
base=Builds/Beta/iq-all42-05
"$base/Play-Inquiry.command" --check
python3 -B Tools/inquiry_release.py iq-all42-05 --record
(cd "$base" && shasum -a 256 -c SHA256SUMS)
```

같은 검증 자료로 다시 계산할 때는 `python3 -B Tools/inquiry_quality.py iq-all42-05`로 원본 프레임, 요청 시간, 음원 순서와 복귀 기록을 읽는다. 별도 Mac 사본과 손상 색인 시험용 사본이 원래 경로에 있어야 한다. `python3 -B Tools/inquiry_tablet.py iq-all42-05 --regular`는 기존 시뮬레이터 앱과 저장한 XCUITest 증거를 대조한다. 실물 기기를 조작하지 않는다.

아래는 수차 시연을 새로 두 번 실행하는 예다. 두 명령 모두 게임의 외부 통신을 차단한다. 첫 번째는 로컬 모델이 필요하고, 두 번째는 모델을 쓰지 않는다. 각 실행은 이전에 사용하지 않은 기록 이름이 필요하다. 가상 터치로 장면을 이동하는 동안 다른 게임 창을 열지 않는다.

```sh
base=Builds/Beta/iq-all42-05
WT_NO_NETWORK=1 bash Tools/probe-mac.sh "$base" local-demo-02 inqDemo 1194 834
WT_NO_NETWORK=1 WT_INQUIRY_SAVED=1 bash Tools/probe-mac.sh "$base" local-saved-02 inqSaved 896 630
```

여섯 곡을 자연 재생할 때는 `WT_NO_NETWORK=1 bash Tools/probe-mac.sh "$base" local-music-02 inqMusicFull 896 630`을 실행한다. 별도의 모델 비교는 `bash Tools/inquiry_experiment.sh iq-all42-05 repeat-01 all`로 실행한다. 가중치, 로컬 추론 환경과 개인 음원은 공개하거나 저장소에 추가하지 않았다. 빌드 폴더를 옮기는 경우 Mac ZIP과 원본 Mac의 실시간 경로에 차이가 있다.
