# 💎 Crystal Breaker (수정 파괴 미니게임)

Unity 6의 신규 기능과 주요 게임 디자인 패턴을 학습하고 적용하기 위해 제작된 3D 미니게임 프로젝트입니다. 제한 시간 30초 동안 랜덤하게 생성되는 마법 수정을 클릭하여 최대한 높은 점수를 획득하는 것을 목표로 합니다.

## 🛠️ 개발 환경 (Development Environment)
- **Engine**: Unity 6 (Version: `6000.0.69f1 LTS`)
- **Render Pipeline**: URP (Universal Render Pipeline - Universal 3D Template)
- **Language**: C#

---

## ✨ 핵심 구현 기능 (Key Features)

### 1. Unity 6 & URP Shader Graph 활용
- **Dissolve Effect (디졸브 연출)**: 수정을 클릭하거나 자동 제거될 때, 노이즈 텍스처(`DissolveTex`)와 Alpha Clipping을 활용하여 파티클처럼 자연스럽게 타들어 가며 사라지는 셰이더 효과를 구현했습니다.
- **Material Caching**: 모든 수정 오브젝트가 머터리얼을 공유하여 동시에 사라지는 문제를 방지하기 위해, 런타임에서 각 인스턴스마다 고유 머터리얼 복사본을 동적으로 생성 및 할당(`rend.material = new Material(...)`)하도록 최적화했습니다.

### 2. 게임 디자인 패턴 (Design Patterns)
- **오브젝트 풀링 (Object Pooling Pattern)**: 수정 오브젝트의 빈번한 생성(`Instantiate`)과 삭제(`Destroy`)로 인한 가비지 컬렉션(GC) 유발 및 프레임 드랍을 방지하기 위해 `CrystalSpawner`를 구현했습니다. 최초 설정된 `Pool Size (20개)`만큼 오브젝트를 생성한 뒤 활성화/비활성화(`SetActive`) 상태를 제어하여 메모리 효율을 극대화했습니다.
- **싱글톤 패턴 (Singleton Pattern)**: 게임의 시작, 종료, 점수 및 시간 동기화를 중앙 집중식으로 관리하기 위해 `GameManager`에 싱글톤 구조(`public static GameManager Instance`)를 적용하여 전역 접근성을 확보했습니다.

### 3. 게임 플레이 연출 및 폴리싱 (Polishing)
- **Punch Scale 효과**: 수정을 클릭하는 순간 원본 크기의 `1.3배(punchScale)`로 커졌다가 `Vector3.Lerp`를 통해 크기가 0으로 수렴하게 만들어 시각적인 타격감(손맛)을 향상시켰습니다.
- **부유 및 회전 애니메이션**: 플레이 중인 수정들이 제자리에서 회전하고 위아래로 둥실 떠 있도록 수학적 연출을 더해 생동감을 주었습니다.
- **에디터 편의성 (Gizmos)**: `OnDrawGizmosSelected`를 활용하여 수정이 스폰되는 범위를 유니티 에디터 씬 뷰에서 초록색 박스로 시각화하여 기획 및 밸런스 패치 편의성을 높였습니다.

---

## 🎮 게임 규칙 (Game Rules)
1. **제한 시간**: 총 30초 동안 게임이 진행됩니다.
2. **수정 생성**: `0.5초` 간격으로 지정된 범위(`X: 25, Z: 15`) 내에 무작위로 마법 수정이 생성됩니다.
3. **자동 소멸**: 생성된 수정을 2초 내에 클릭하지 않으면 점수를 얻지 못하고 자동으로 디졸브되어 사라집니다.
4. **최종 결과**: 제한 시간이 끝나면 게임진행 UI가 숨겨지고 최종 점수(Final Score)가 화면 중앙에 출력됩니다.

---

## 📂 스크립트 구조 (Scripts)

- **`GameManager.cs`**: 게임 흐름 총괄, 타이머 감소, 싱글톤 인스턴스 관리, 게임 종료 및 점수 합산 처리.
- **`Crystal.cs`**: 수정 개별 오브젝트 제어. 마우스 입력 감지(`OnMouseDown`), 크기 애니메이션 및 디졸브 수치 제어, 자동 제거 타이머 작동.
- **`CrystalSpawner.cs`**: `List<Crystal>` 기반의 오브젝트 풀 생성 및 관리, 랜덤 스폰 로직 및 씬 기즈모 드로잉.
- **`GameUI.cs`**: 실시간 점수판 갱신 및 `Mathf.Ceil`을 통한 깔끔한 정수형 시간 올림 표시.
- **`ResultUI.cs`**: 게임 종료 후 비활성화 상태에서 활성화되며 최종 점수 팝업 UI 연출.

---

## 🚀 시작 가이드 (Getting Started)

1. **프로젝트 복제**:
   ```bash
   git clone [https://github.com/YourGitHubID/RepositoryName.git](https://github.com/YourGitHubID/RepositoryName.git)
