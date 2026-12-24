# 베타 0.2 제작과 사용 범위

> 公開版の音声はクリック音と足音だけです。以下は授業用ベータ版の制作記録です。現行版の内容は [README](../../README.md) を参照してください。
>
> 공개판의 오디오는 클릭과 발걸음 효과음뿐입니다. 아래 내용은 수업용 베타 제작 당시의 기록입니다. 현재 공개판의 구성은 [README](../../README.md)를 참고하세요.

## 0.2에서 새로 그린 것과 만든 것

- [수채 원화](../../Assets/Resources/Ink/)의 Crown은 책 뒤의 하늘, Keepers는 여섯 수호령의 초상, Realm0과 Realm1은 여섯 학문 갈래의 원경, Tales는 일곱 이야기와 별 축제의 그림이다. 이번 프로젝트를 위해 OpenAI 이미지 생성 도구로 새로 만들었다. 플레이 화면에 기존 게임의 캐릭터나 화면을 가져오지 않았다.
- [산길](../../Assets/Canopy/Terraces.cs)과 [정원](../../Assets/Canopy/Gardens.cs), [학문 문양](../../Assets/Canopy/Emblems.cs), [구름고래](../../Assets/Canopy/SkyPass.cs)는 수식으로 면과 곡선을 만든 3D 조형물이다. 고래의 지느러미와 꼬리, 장신구, 구름, 주행로, 별문을 독립적으로 움직인다.
- [원곡의 여섯 변주](../../Tools/branches_music.py)에는 외부 음원, 음성, 샘플이 없다. 자연과학은 관·현의 CanopyRain, 공학은 리드와 나무 타악기의 Clockwork, 의학·보건은 유리와 현의 GlassSky, 농학은 뜯는 현과 관의 GoldField, 사회과학은 나무 타악기와 리드의 NightFair, 인문·예술은 현과 유리의 MoonPoem이다. 월드의 열 가지 배경음이 같은 박자로 돌고 현재 장면에 맞춰 섞인다.
- [집필과 독립 풀이](ORCA_02.md), [분야별 추가 문헌](../../Curriculum/Readings.txt), [문항 검토](../quality/CORRECTIONS.md)를 구분한다. 원고와 보기를 묶은 [Canopy.json](../../Assets/Resources/Canopy.json)에는 서장과 별개로 336단원 1,008문제가 있다. 읽을거리 원문은 앱에 넣지 않는다. 한국어 PDF는 이 Mac의 맑은 고딕을 PDF에 부분 포함한다. 한국어 글꼴 파일은 소스와 게임에 넣지 않았다.

## 기존 골짜기의 그림과 입체 장면

| 위치 | 출처와 쓰임 |
|---|---|
| [여우 조형과 동작](../../Assets/Art/Fox.cs) | Orca art 워커가 정점 단면부터 만든 여우에 총괄이 세 갈래 꼬리, 회전 관성, 뿔, 수류 지느러미와 별 고리 연출을 통합했다. 형상과 애니메이션 코드는 프로젝트 안에 있다. |
| [계곡](../../Assets/World/) · [장식](../../Assets/Core/Landscape.cs) · [생물](../../Assets/Core/FieldCreatures.cs) | 세계 지형과 수차, 수로, 다리 및 바람에 흔들리는 들꽃은 프로젝트에서 만든 3D 메시다. 원경의 공중섬, 천문대와 흰 나무는 학습 공간의 방향을 알려 주는 풍경이다. |
| [아틀라스](../../Assets/Map/Atlas.cs) · [일본어 화면](../../Assets/Core/Wayfinder.cs) | 수종별 가지, 누각, 섬과 문, 배지, 문양, 버튼 테두리는 절차적으로 만든다. 일본 애니메이션풍 모험 RPG의 정보 계층과 동아시아 요괴 설화를 디자인 참고로 삼았다. 외부 게임의 캐릭터, 모델, 아이콘, 화면 캡처는 수록하지 않았다. |
| [수채화](../../Assets/Resources/Ink/) · [방울 아이콘](../../Assets/Brand/Bell.png) | 이 프로젝트의 지시로 OpenAI 이미지 생성 도구에서 만든 삽화다. Dawn은 시작 화면, Twilight는 같은 계곡의 일몰 엽서, Horizon과 Stars는 하늘과 밤의 천구다. Kit, Wisp, Owl, Carp는 주인공, 수호령, 들판과 수로의 상대다. 원본 PNG와 Unity 임포트 정보를 함께 버전 관리한다. |
| [종이 질감](../../Tools/Paper.swift) · [안료](../../Assets/Resources/Ink/Pigment.shader) · [하늘](../../Assets/Resources/Ink/Sky.shader) | 입자와 번짐을 위한 채널을 주기적으로 합성한다. 정적 삽화는 배경과 대화의 초상화로 쓰며, 이동 장면의 여우와 지형은 각 프레임에 실제 입체로 그린다. |

## 골짜기의 오디오와 공통 효과음

[8마디 원곡](../../Assets/Art/Motif.cs) 「Reeds at the ford」는 Orca art 워커가 이 게임용으로 쓴 4분의 4박자 D 오음 음형이다. [편곡과 합성 코드](../../Tools/orchestra.py)는 배음·노이즈·어택·잔향을 계산하고 90 BPM, 16마디의 36 kHz 스테레오 WAV로 저장한다. 외부 악보, 연주 녹음, 샘플 팩은 사용하지 않았다.

- Meadow에서 플루트와 짧게 뜯는 현의 선율이 시작된다. Canal은 같은 선율을 낮은 호른으로 옮긴다. Duel에서는 현의 짧은 활과 타악이 전면에 나온다. Canopy에서는 하프와 종으로 공간을 비운다.
- [재생 코드](../../Assets/Core/Score.cs)가 같은 박자에 시작한 음원의 소리를 교차한다. Win, Loss, Warp, Molt, Click, Step은 별도의 짧은 효과음이다. 소스와 [완성 음원](../../Assets/Resources/Music/)을 모두 보존했다. 실제 오케스트라의 녹음을 사용하지 않은 합성 편곡이다.
- 음원과 질감을 다시 만들 때에는 빈 폴더를 쓴다. 이번 재현에서 NumPy 2.5.5, SciPy 1.18.1, Xcode 26.5로 게임용 WAV 10개 및 Fibre.png가 모두 바이트 단위로 일치했다. 재생에는 Python이 필요 없다.

```bash
out="$(mktemp -d)"
python3 -B Tools/orchestra.py "$out"
python3 -B Tools/branches_music.py "$out"
xcrun swift Tools/Paper.swift "$out/Fibre.png"
for f in Assets/Resources/Music/*.wav Assets/Resources/Ink/Fibre.png
do
    cmp "$f" "$out/${f##*/}" || exit 1
done
```

## 글꼴과 학습 자료

- [Shippori Mincho SemiBold](https://github.com/google/fonts/tree/main/ofl/shipporimincho)와 [Zen Maru Gothic Medium](https://github.com/google/fonts/tree/main/ofl/zenmarugothic)은 각각 원 저작자 표기와 SIL Open Font License 1.1 전체를 [앱 동봉 경로](../../Assets/StreamingAssets/Licenses/)와 [문서](licenses/)에 넣었다. 글꼴 파일은 [Fonts](../../Assets/Resources/Fonts/)에 있다.
- 학문 지도는 [OECD FORD의 판본·수록 대응표](FIELDS.md)를 따른다. 항목별 일본어 질문과 교재는 이 프로젝트의 예시다. 지도의 채점 없는 창작 질문 42개는 본편 채점 수에 포함하지 않는다.
- [문항 검산](../../Tests/QA/solutions.json)과 [익명 실험](../../Tests/Experiment/README.md)은 합성 사례에 한정한다. 사람의 성적이나 수업 원문, 사용자 계정, 개인 기기 식별자를 넣지 않는다. 기기 안의 실제 응답과 미리 쓴 문장은 게임에서 별도 표기한다.
