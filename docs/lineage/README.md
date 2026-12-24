# 개발 이력을 읽는 방법

이 판은 감독의 Mac에서 개발한 전체판과 VM에서 작업한 세 차례의 Orca 개발 기록을 연결한다. [게임 기본 설계](../01_Game.md), [초기 베타 명세](../proposals/WorldTree_Beta_Brief.md), [42분야 설계](../proposals/LLM_INQUIRY.md), [검사용 JSON](../proposals/LLM_INQUIRY.json), [기존 개발 기준서](../DEVELOPMENT.md) 순으로 읽으면 범위가 어떻게 달라졌는지 볼 수 있다.

| 단계 | 원래 커밋 | GitHub 커밋 | 읽을 내용 |
|---|---|---|---|
| 첫 개발 기준 | 32db01b | 4f73e8c | [세계 구조](../02_World.md)와 [기술 설계](../04_Technical.md) |
| 베타 0.1 | 7a68981 | 8551ddd | [두 지역과 오답 복구](../beta/QA.md) |
| 베타 0.2 | 101d2ef | a4598a3 | [42개 분야의 범위](../beta/FIELDS.md)와 [문항 검토](../quality/CORRECTIONS.md) |
| 전 분야 탐구 | 1412f6b | cb24575 | [모델 적용 지점](../beta/INQUIRY_MODEL.md)과 [비교 실험](../verification/iq-all42-05/comparison/results.md) |
| Mac 통합 기준 | 211f4d9 | d4ab3a7 | [Mac 검증표](../beta/INQUIRY_42.md)와 [시뮬레이터 검증표](../beta/INQUIRY_42_SIM.md) |
| 복구 빌드 | 별도 빌드 | 1485688 | [음악 제외 판의 새 시험 결과](../verification/iq-nomusic-01/) |

## 커밋과 작업자

[commits.tsv](commits.tsv)는 Mac과 VM이 만든 345개의 커밋을 GitHub의 새 번호와 대응시킨다. 233개는 Mac, 112개는 VM 명의다. 발표 파일·음악·접속 정보를 과거 기록에서도 제외하면서 커밋 번호가 달라졌다. 작성 시각과 부모 관계를 보존했다. 예전 판은 일부 자산이 빠져 있으므로 실행은 최신 main을 기준으로 한다.

[orca-branches.tsv](orca-branches.tsv)에는 VM에서 대조한 138개 브랜치의 원래 이름과 최종 커밋, 이 저장소의 대응 커밋이 있다. 106개 작업 브랜치, 30개 기준 브랜치와 나머지 2개 모두 원래 통합 이력에 들어 있었다. VM 작업 트리 98곳을 확인했을 때 미커밋 변경은 없었다.

- [작업 기록](orca/)에는 3개 개발 주기에 쓰인 명세 106개와 배정·회수 스크립트 24개, 작업 ID와 결과 요약이 있다. 원본 세션·인증 정보는 포함하지 않는다. 작업 도구는 당시 기록을 읽기 위한 자료다. 새 배정에는 별도의 승인된 실행 환경이 필요하다.
- [0.2 작업 내역](../beta/ORCA_02.md)과 [탐구 작업 내역](../beta/INQUIRY_ORCA.md)에서 과제·검토·수정 결과를 확인한다. [탐구 연구 도구](../../Tools/Research/Inquiry)는 프로토타입과 보정 코드이며 현재 실행 경로는 [Services/Inquiry](../../Services/Inquiry)다.
- [SchoolGraph](../../Tools/SchoolGraph/)는 교육과정 비교를 위해 별도의 작업 트리에서 만든 도구다. 실제 게임의 336단원과 구분한다.

## 검증 기록의 범위

기존 전 분야 결과는 원본 빌드의 기록이다. 음악을 제외한 판에서 다시 수행한 검증은 수차 탐구의 실시간·저장형 두 경로다. 두 경로 모두 네트워크를 차단한 Mac에서 자동 입력으로 진행했다. iOS 프로젝트 생성과 실물 iPad 시험은 구분한다. 복원 후 아래 명령으로 새 시험 폴더에 결과를 남길 수 있다.

```bash
d=Builds/Beta/iq-nomusic-01
WT_NO_NETWORK=1 WT_FILM=0 bash Tools/probe-mac.sh "$d" repeat-live inqDemo 1120 840
WT_NO_NETWORK=1 WT_FILM=0 WT_INQUIRY_SAVED=1 bash Tools/probe-mac.sh "$d" repeat-saved inqSaved 1120 840
```

같은 이름의 시험 폴더가 이미 있으면 다른 이름을 사용한다. 실시간 시험에서는 관찰·검색·근거·제안·비교·설명·역수업의 7단계를, 저장형 시험에서는 모델 호출 0건을 확인한다.
