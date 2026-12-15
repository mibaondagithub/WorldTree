# 베타 0.1 제작과 사용 범위

이 저장소는 프로젝트 팀의 비공개 개발과 수업 시연용이다. 공개 배포, App Store 게시, 상용 계약은 진행하지 않았다. 제작에 사용한 AI와 사람이 수행한 일을 구분해 발표한다.

## 그림과 입체 장면

| 위치 | 출처와 쓰임 |
|---|---|
| [여우 조형과 동작](../../Assets/Art/Fox.cs) | Orca art 워커가 정점 단면부터 만든 여우에 총괄이 세 갈래 꼬리, 회전 관성, 뿔, 수류 지느러미와 별 고리 연출을 통합했다. 형상과 애니메이션 코드는 프로젝트 안에 있다. |
| [계곡](../../Assets/World/) · [장식](../../Assets/Core/Landscape.cs) · [생물](../../Assets/Core/FieldCreatures.cs) | 세계 지형과 수차, 수로, 다리 및 바람에 흔들리는 들꽃은 프로젝트에서 만든 3D 메시다. 원경의 공중섬, 천문대와 흰 나무는 학습 공간의 방향을 알려 주는 풍경이다. |
| [아틀라스](../../Assets/Map/Atlas.cs) · [일본어 화면](../../Assets/Core/Wayfinder.cs) | 수종별 가지, 누각, 섬과 문, 배지, 문양, 버튼 테두리는 절차적으로 만든다. 일본 애니메이션풍 모험 RPG의 정보 계층과 동아시아 요괴 설화를 디자인 참고로 삼았다. 외부 게임의 캐릭터, 모델, 아이콘, 화면 캡처는 수록하지 않았다. |
| [수채화](../../Assets/Resources/Ink/) · [방울 아이콘](../../Assets/Brand/Bell.png) | 이 프로젝트의 지시로 OpenAI 이미지 생성 도구에서 만든 삽화다. Dawn은 시작 화면, Twilight는 같은 계곡의 일몰 엽서, Horizon과 Stars는 하늘과 밤의 천구다. Kit, Wisp, Owl, Carp는 주인공, 수호령, 들판과 수로의 상대다. 원본 PNG와 Unity 임포트 정보를 함께 버전 관리한다. |
| [종이 질감](../../Tools/Paper.swift) · [안료](../../Assets/Resources/Ink/Pigment.shader) · [하늘](../../Assets/Resources/Ink/Sky.shader) | 입자와 번짐을 위한 채널을 주기적으로 합성한다. 정적 삽화는 배경과 대화의 초상화로 쓰며, 이동 장면의 여우와 지형은 각 프레임에 실제 입체로 그린다. |

## 오디오

[8마디 원곡](../../Assets/Art/Motif.cs) 「Reeds at the ford」는 Orca art 워커가 이 게임용으로 쓴 4분의 4박자 D 오음 음형이다. [편곡과 합성 코드](../../Tools/orchestra.py)는 배음·노이즈·어택·잔향을 계산하고 90 BPM, 16마디의 36 kHz 스테레오 WAV로 저장한다. 외부 악보, 연주 녹음, 샘플 팩은 사용하지 않았다.

- Meadow에서 플루트와 짧게 뜯는 현의 선율이 시작된다. Canal은 같은 선율을 낮은 호른으로 옮긴다. Duel에서는 현의 짧은 활과 타악이 전면에 나온다. Canopy에서는 하프와 종으로 공간을 비운다.
- [재생 코드](../../Assets/Core/Score.cs)가 같은 박자에 시작한 네 레이어의 소리를 교차한다. Win, Loss, Warp, Molt, Click, Step은 별도의 짧은 효과음이다. 소스와 [완성 음원](../../Assets/Resources/Music/)을 모두 보존했다. 실제 오케스트라의 녹음을 사용하지 않은 합성 편곡이다.
- 음원과 질감을 다시 만들 때에는 빈 폴더를 쓴다. 이번 재현에서 NumPy 2.5.5, SciPy 1.18.1, Xcode 26.5로 게임용 WAV 10개 및 Fibre.png가 모두 바이트 단위로 일치했다. 재생에는 Python이 필요 없다.

```bash
out="$(mktemp -d)"
python3 -B Tools/orchestra.py "$out"
xcrun swift Tools/Paper.swift "$out/Fibre.png"
for f in Assets/Resources/Music/*.wav Assets/Resources/Ink/Fibre.png
do
    cmp "$f" "$out/${f##*/}" || exit 1
done
```

## 글꼴과 학습 자료

- [Shippori Mincho SemiBold](https://github.com/google/fonts/tree/main/ofl/shipporimincho)와 [Zen Maru Gothic Medium](https://github.com/google/fonts/tree/main/ofl/zenmarugothic)은 각각 원 저작자 표기와 SIL Open Font License 1.1 전체를 [앱 동봉 경로](../../Assets/StreamingAssets/Licenses/)와 [문서](licenses/)에 넣었다. 글꼴 파일은 [Fonts](../../Assets/Resources/Fonts/)에 있다.
- 학문 지도는 [OECD FORD의 판본·수록 대응표](FIELDS.md)를 따른다. 항목별 일본어 질문과 교재는 이 프로젝트의 예시다. 분류표 42개 항목과 12개의 채점 문항은 별개다.
- [문항 검산](../../Tests/QA/solutions.json)과 [익명 실험](../../Tests/Experiment/README.md)은 합성 사례에 한정한다. 사람의 성적이나 수업 원문, 사용자 계정, 개인 기기 식별자를 넣지 않는다. 기기 안의 실제 응답과 미리 쓴 문장은 게임에서 별도 표기한다.
