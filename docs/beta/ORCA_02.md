# 0.2 기여 원장

Orca 실행 `run_becb9654beee` · 비공개 작업 묶음 `atlas-20261215T125207Z`

Mac에서 기준을 두 번 전달했다. 집필자는 자신의 두 분야만 작성했고, 검토자는 다른 7개 분야의 일본어 문제와 보기만 출력해 먼저 168개 선택을 커밋했다. 각 검토자는 그 다음에 정답·해설을 열고 검토서를 별도 커밋으로 제출했다. 모두 기존 Codex를 사용한 작업이다. 서로 다른 사람의 감수나 서로 다른 계열의 모델 비교로 해석할 수 없다.

| 회차 | 기준 브랜치 | 전달한 커밋 | 수량 |
|---|---|---|---|
| 1–7 | `base/atlas-20261215T125207Z` | `1a2cd9dbd5ffccbf17981d59249acf200207cf2d` | 21건, 42분야 |
| 8–9 | `base/atlas-20261215T125207Z-review` | `6f5ddc9b37f6b329e5cf9cf05b0cee543c190c76` | 6건, 1,008문항 |

각 회차는 독립 작업 트리 세 개를 사용했다. 앞 회차의 완료와 자원 반환을 확인하고 다음 회차를 배정했다. 표의 모든 분기는 `task/atlas-20261215T125207Z/` 뒤에 역할명을 붙인 비공개 분기다. Mac에서 해당 ref를 직접 가져와 변경 파일과 base를 비교하고 병합했다. 반환된 커밋마다 `git merge-base --is-ancestor`로 포함 여부를 확인했다. 아래 작업 27건 모두 결과는 `succeeded`, 터미널 상태는 `released`다. 두 커밋이 있는 행은 답안과 검토서 순이다.

| 회차 | 역할 / 분기 끝 | 담당 분야 | 작업 ID | 배정 ID | 완료 메시지 | 커밋 |
|---:|---|---|---|---|---|---|
| 1 | polis | 5.2 · 5.6 | task_b169731fbdc0 | ctx_5ec8dd1d6fa3 | msg_84748566dbdb | `c2b5a412e753` |
| 1 | logos | 6.3 · 6.2 | task_af845dcfb31a | ctx_e5fcda9ff097 | msg_22b95c9f2c06 | `88f7dfb60b52` |
| 1 | proof | 1.1 · 1.2 | task_8b2195a31f8e | ctx_9fd4797dc1ca | msg_97882804a238 | `a14d3d103032` |
| 2 | orbit | 1.3 · 1.7 | task_66706d198b7d | ctx_61760d897ae4 | msg_c36326ad1441 | `85e89c348401` |
| 2 | earth | 1.5 · 1.6 | task_4e8dcc744cdd | ctx_5f9eeefb08d9 | msg_baaea481634d | `24651e395a10` |
| 2 | clay | 1.4 · 2.5 | task_c5804b7889e8 | ctx_f54f4ae2c169 | msg_f97334d1b721 | `5ee54d259de1` |
| 3 | flow | 2.1 · 2.7 | task_afaa02d0e8de | ctx_7a38a665770e | msg_18047ebf053f | `c799dcdbc504` |
| 3 | pulse | 2.2 · 2.3 | task_67882d71f65d | ctx_9948dec95e34 | msg_d2eed73dc1ba | `af61e89a62a0` |
| 3 | scale | 2.4 · 2.10 | task_c0edaafb3f0b | ctx_c8cda7920f2b | msg_6db574b7f3ec | `3f9393ced30e` |
| 4 | garden | 2.8 · 2.9 | task_b97b559ad2bd | ctx_fa1eec6c2ac1 | msg_fceafed00923 | `62a2fbac8dcc` |
| 4 | lens | 2.6 · 2.11 | task_30b8b4f96df5 | ctx_33605591a8e5 | msg_0974ff3ba9af | `d8e4d6188609` |
| 4 | care | 3.1 · 3.2 | task_8e0ac228ae29 | ctx_c4bf61c894c2 | msg_7d9c756850a1 | `89549ea8f292` |
| 5 | fair | 3.3 · 3.5 | task_d5299dde3b44 | ctx_41b8b187d737 | msg_7b347de65ec9 | `81795f8a14a2` |
| 5 | orchard | 4.1 · 4.5 | task_bf987881bd55 | ctx_21d0a373f92b | msg_d7a9576eeca1 | `a203edc074fd` |
| 5 | commons | 3.4 · 4.4 | task_466643ad75f4 | ctx_0df100949f2a | msg_f410adfb6257 | `2a424f71bf85` |
| 6 | flock | 4.2 · 4.3 | task_bfb97962fbd0 | ctx_061e5e096ed8 | msg_470df31d28f3 | `0102ea7c4b53` |
| 6 | study | 5.1 · 5.3 | task_a2218e1c6bdb | ctx_47d353742f5d | msg_fa8a17527d57 | `873dac76c4a0` |
| 6 | port | 5.4 · 5.7 | task_5e3e7449bf12 | ctx_2cd20784b7b1 | msg_ccac2d07411b | `9771a32d6a3a` |
| 7 | letters | 5.5 · 5.8 | task_d2416533d9f7 | ctx_d022094cc34b | msg_37607f22677d | `5672c99deace` |
| 7 | traces | 6.1 · 5.9 | task_c87d91eb5e0d | ctx_e33923b14080 | msg_c5041e559aaf | `d2abbc1f3355` |
| 7 | muse | 6.4 · 6.5 | task_85f1fc190e19 | ctx_ab0c913d25c7 | msg_30fba5aa3a40 | `6735c70dccc9` |
| 8 | prism | 1.1 · 1.2 · 1.3 · 1.4 · 1.5 · 1.6 · 1.7 | task_5b70e4b4c868 | ctx_7afeb4ed65b3 | msg_40223ab9d1d8 | `ac9ee62deb98` → `0ae63dc34579` |
| 8 | gear | 2.1 · 2.2 · 2.3 · 2.4 · 2.5 · 2.7 · 2.10 | task_8aa509c46518 | ctx_234c00d1f798 | msg_5520f6dcb644 | `1c18a39a514c` → `827b4afa0bed` |
| 8 | harbor | 3.1 · 3.2 · 3.3 · 3.4 · 3.5 · 2.6 · 2.8 | task_3905f8d9afce | ctx_148ca444b120 | msg_f18f5a26c8b1 | `0f9ee7c09984` → `886e7a559439` |
| 9 | forest | 4.1 · 4.2 · 4.3 · 4.4 · 4.5 · 2.9 · 2.11 | task_b9652d3f3711 | ctx_e49eeba85da7 | msg_4fb1cd3cacdf | `8e4de5756e22` → `e663fc87a72f` |
| 9 | ballot | 5.1 · 5.2 · 5.3 · 5.4 · 5.5 · 5.6 · 5.7 | task_bfcf0f1e850a | ctx_34bda5b4bf24 | msg_cd00d7b81e9c | `27e7e2f837ea` → `cdae594ca6ea` |
| 9 | studio | 5.8 · 5.9 · 6.1 · 6.2 · 6.3 · 6.4 · 6.5 | task_d84f2a4f2f6f | ctx_bc3ef23a63f6 | msg_e15ec6295fa7 | `60f3fd9f5889` → `3ebedd3dfe3f` |

본문과 선택지 순서의 교정은 [교정 기록](../quality/CORRECTIONS.md)에 있다. 독립 검토서는 [자연과학](../quality/prism.md), [공학](../quality/gear.md), [보건 등](../quality/harbor.md), [농학 등](../quality/forest.md), [사회과학](../quality/ballot.md), [인문·예술 등](../quality/studio.md)에 있다.

## Mac에서 확인하기

```sh
git log --first-parent --oneline --grep=Orca
git rev-parse hostinger/task/atlas-20261215T125207Z/logos
git merge-base --is-ancestor 88f7dfb HEAD
python3 -B Tools/bind_trails.py
python3 -B Tools/quiz_audit.py summary
```

Mac 총괄이 맡은 일은 장면·입력·지형·수호령·음악·지도·성장·기록·체험 공방·에피소드·검증 코드와 빌드, 교재 교정과 분야 연결이다. VM의 작업 스크립트, 계정, 인증 정보, 대화 로그, 원격 장치 식별자와 학습자 기록을 이 자료에 싣지 않았다.
