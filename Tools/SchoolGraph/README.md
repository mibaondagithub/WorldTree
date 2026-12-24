# 일본 초·중·고 학문 지도 제작과 검증

[사용 방법과 데이터 사전](Guide.ko.md)을 먼저 봅니다. Unity 프로젝트를 바꾸지 않고 실행할 수 있는 지도입니다. 게임 표시명은 루트 README의 첫 제목을 읽어 사용합니다. 저장소에 공개 교육과정 원문이나 다운로드 캐시를 추가하지 않습니다.

## 구성

- `build.py`가 문부과학성 CSV 3개와 [학습지도요령 LOD](https://jp-cos.github.io/) 파일 3개를 SHA-256으로 확인합니다. 공개 코드표는 [문부과학성 교육 데이터 표준](https://www.mext.go.jp/a_menu/other/data_00001.htm)의 82V12·83V11·84V10을 고정해서 씁니다. 16자리 원문 코드를 유지하고, 파일 안에서는 0부터 시작하는 연속 번호로 연결합니다.
- `references.txt`는 원문에서 다른 영역을 가리키는 대목입니다. `korean.txt`와 `headings.txt`는 한국어 이름을 제공합니다. `trails.txt`와 `bridges.txt`는 편집한 탐구 경로와 주제입니다. `terms.txt`는 선택 가능한 공통어 후보 색인의 일부입니다. 이 파일들의 축약 코드에는 선두 8과 16자리를 채우는 오른쪽 0을 생략합니다. 주제의 두 자리 약식 과목 번호는 고교 과목을 가리킵니다.
- `network.js`에서 자료 구조, 인접 목록, 한·일 검색, 표시 범위, 출발점과 도착점의 너비 우선 탐색을 관리합니다. 루프와 동일 관계의 중복을 허용하지 않습니다. 같은 정점 쌍에 다른 유형의 연결이 있을 수 있습니다.
- `space.js`의 `schoolLayout`이 지도, GEXF, CSV, 인쇄본에 공통으로 쓰는 x·y·z 좌표를 산출합니다. `graphSpace`가 투시 투영, 깊이, 화면 좌표 기반 선택, 회전·확대·이동을 처리합니다. 전체에서는 교과 간 간선을 묶고, 세부 화면에서는 선택한 하위 목차와 그 주변을 표시합니다. 큰 하위 트리에서는 공통어로만 이어지는 바깥 항목을 선택점 위주로 제한합니다. 해당 영역 쌍의 빠짐없는 항목은 ‘연결’에서 확인합니다.
- `page.html`, `interface.js`, `style.css`는 독립 실행 화면입니다. `mini.html`과 `mini.js`는 대화에서 볼 수 있는 소형판입니다. 같은 압축 데이터와 그래프 엔진을 사용합니다. 브라우저의 DecompressionStream과 Canvas 2D를 사용합니다. 독립 실행 화면은 외부 스크립트나 서버를 쓰지 않습니다.
- `verify.cjs`는 연결 성분과 간선 수를 계산하고 좌표와 행렬을 검사합니다. `posters.py`는 투영된 정점과 연결을 벡터로 그립니다. `audit.py`는 원문 순서, 내보낸 자료와 간선 유형·근거, PDF 과목 코드, 압축 묶음을 검사합니다. `smoke.cjs`는 로컬 파일에 대한 브라우저 검사입니다.

## 재생성

현재 디렉터리에서 Python 3.10 이상과 Node.js 20 이상을 사용합니다. 지도 생성과 기본 검사는 표준 라이브러리로 실행할 수 있습니다. 입력을 처음 받을 때 curl이 있으면 됩니다.

```sh
CACHE="$(mktemp -d)"
mkdir -p "$CACHE/tmp/pdfs"
python3 build.py --cache "$CACHE" --download
node verify.cjs --export --print-data "$CACHE/tmp/pdfs/plate.json"
python3 audit.py --cache "$CACHE"
```

처음 받은 파일을 유지하면 이후에 `--download`를 빼고 재실행할 수 있습니다. 다른 버전의 입력이 내려오면 체크섬 검사에서 멈춥니다. 판본을 변경할 때는 분류 기호, 예외적인 부모 항목, 과목 순서와 경로 코드가 새 표에서도 맞는지 먼저 대조합니다. 검사는 Python의 assert를 사용하므로 최적화 옵션 없이 실행합니다.

데이터를 포함한 결과물은 프로젝트의 `output/SchoolGraph/`에 기록됩니다. 소형판을 재생성하려면 `build.py`와 `verify.cjs`에 모두 `--inline <대화용 파일의 절대 경로>`를 추가합니다. 독립판 재현에는 필요하지 않습니다.

## 인쇄본과 묶음

인쇄본은 Python의 reportlab, fonttools, pypdf를 씁니다. 처음 실행할 때 공개 [Noto Sans KR](https://github.com/google/fonts/tree/main/ofl/notosanskr) 및 [Noto Sans JP](https://github.com/google/fonts/tree/main/ofl/notosansjp) 글꼴의 고정 해시를 확인하고 두 가지 굵기의 정적 글꼴을 캐시에 만듭니다. 인쇄본에는 사용한 글리프를 포함합니다. 글꼴 파일 전체를 재배포하지 않습니다.

```sh
python3 posters.py --folder "$CACHE/tmp/pdfs" --download
python3 audit.py --cache "$CACHE" --bundle
```

[GEXF 1.3 공식 스키마](https://gexf.net/schema.html) 대조에는 lxml과 같은 디렉터리에 놓인 gexf.xsd, dynamics.xsd, viz.xsd가 필요합니다. `audit.py`에 `--schema "$CACHE/schema/gexf.xsd"`를 추가합니다. 원본 파일은 각각 `https://gexf.net/1.3/` 아래에 있습니다.

Playwright 패키지와 Chrome이 있는 환경에서 다음과 같이 오프라인 동작을 검사합니다. 패키지를 기본 위치에서 찾기 어려우면 `smoke.cjs` 뒤에 결과 폴더와 Playwright 모듈의 절대 경로를 차례로 지정합니다.

```sh
PW_CHANNEL=chrome node smoke.cjs
python3 ../check.py
```

## 판정 범위

이 지도에서는 학교급별 52개 교과·활동 및 고교 과목 표제 285개가 모두 열리고 원문 코드가 대응하는지 검사했습니다. 25개 탐구 경로가 각각 세 학교급을 포함하며 합쳐서 52개 영역을 포괄하는지도 확인했습니다. 브라우저에서 터치 입력과 화면 크기를 모의 시험했습니다. 실제 iPad, Unity 통합 장면, 게임 내 이동·문제 풀이·학습 기록, 대학 전공 및 연구 분류는 이번 검증에 포함하지 않았습니다.
