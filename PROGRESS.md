# 프로젝트 진행 현황

## 목적

현재 Unity 콘텐츠의 진행 중인 작업과 구현 스크립트를 정리하여 프로젝트 진행 상황을 파악한다. 완료한 작업의 이력은 `work-logs/` 디렉터리가 담당한다.

## 현재 진행 중인 작업

<!--
작업마다 아래 형식을 반복한다.
상태: 진행 중 / 사용자 결정 대기 / 사용자 작업 대기 / 사용자 확인 대기 / 중단
진행 중인 작업이 없으면 '- 없음.'으로 작성한다.

- 작업: 플레이어 키보드 조작 구현
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/YYYY-MM-DD-NN-작업명.md)
-->

- 작업: T07 총알
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/2026-12-18-11-T07-총알.md)

- 작업: T21 처치수 표시
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/2026-12-21-10-T21-처치수표시.md)

- 작업: T30 최초 스폰 대기 시간
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/2026-12-22-09-T30-최초스폰대기시간.md)

- 작업: Enemy_ai 외형 텍스처 연결
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/2026-12-22-10-Enemy_ai텍스처.md)

- 작업: Enemy_ai 외형과 애니메이션 적용
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/2026-12-22-11-Enemy_ai애니메이션.md)

## 작업 이력

<!--
작업 이력은 이 문서에 나열하지 않는다. 같은  목록이 두 곳에 있으면 어긋나기 때문이다.
-->
- 완료된 작업의 이력은 `work-logs/`에서 `TEMPLATE.md`와 위 「현재 진행 중인 작업」에 연결된 문서를 제외한 작업 문서로 확인한다.
- 각 작업의 완료 여부와 완료일은 문서 상단의 `상태`에서 확인하고, 진행 및 사용자 확인 결과는 `진행 현황`과 `사용자 작업`에서 확인한다.


## 구현 스크립트

<!--
직접 구현한 C# 파일을 아래 형식으로 기록한다.
파일 경로는 프로젝트 루트 기준의 링크로 작성하고, 역할은 핵심 책임을 한 문장으로 요약한다.
아래 파일은 형식 예시이며, 실제 목록에는 존재하는 파일만 등록한다.

| 파일 | 역할 |
|---|---|
| [Assets/Editor/WhiteCubeGalleryBuilder.cs](Assets/Editor/WhiteCubeGalleryBuilder.cs) | 화이트 큐브 전시공간의 씬, 머티리얼, 조명과 프리뷰를 생성한다. |
| [Assets/Scripts/CarController.cs](Assets/Scripts/CarController.cs) | 플레이어의 가속·제동·조향을 처리한다. |
-->

| 파일 | 역할 |
|---|---|
| [CamRotate.cs](Assets/Blackcream/Scripts/CamRotate.cs) | 테스트 씬의 마우스 회전, 커서 표시와 우클릭 확대를 제어한다. |
| [GunRecoil.cs](Assets/Blackcream/Scripts/GunRecoil.cs) | 1인칭 총의 화면 배치와 발사 반동을 처리한다. |
| [ResearcherDialogue.cs](Assets/Blackcream/Scripts/ResearcherDialogue.cs) | 연구원 대화 안내, 대사 표시와 대화 중의 조작 정지를 처리한다. |
| [MissionDoor.cs](Assets/Blackcream/Scripts/MissionDoor.cs) | 문과 충돌체를 위로 움직여 전투실 통로를 연다. |
| [MissionResultScreen.cs](Assets/Blackcream/Scripts/MissionResultScreen.cs) | 임무 결과와 연구원 대사를 표시하고 다시 시작과 종료 입력을 처리한다. |
| [PlayerMove.cs](Assets/Blackcream/Scripts/PlayerMove.cs) | 테스트 플레이어의 수평 이동, 중력과 점프를 처리한다. |
| [Bullet.cs](Assets/Blackcream/Scripts/Bullet.cs) | 물리 총알의 초기 속도, 충돌 피해, 폭발 효과와 제거를 처리한다. |
| [PlayerFire.cs](Assets/Blackcream/Scripts/PlayerFire.cs) | Raycast 사격과 피격음, G 키 물리 총알 발사를 처리한다. |
| [Enemy.cs](Assets/Blackcream/Scripts/Enemy.cs) | 테스트 적의 대기, 추적, 공격, 피격과 제거를 처리한다. |
| [EnemyAttackAnimationEvent.cs](Assets/Blackcream/Scripts/EnemyAttackAnimationEvent.cs) | 적 모델의 타격 프레임 이벤트를 Enemy에 전달한다. |
| [PlayerHealth.cs](Assets/Blackcream/Scripts/PlayerHealth.cs) | 플레이어 체력, 화면 표시와 게임 종료 시 조작 잠금을 처리한다. |
| [EnemyManager.cs](Assets/Blackcream/Scripts/EnemyManager.cs) | 생성 지점에서 무작위 간격으로 적 프리팹을 생성한다. |
| [GameManager.cs](Assets/Blackcream/Scripts/GameManager.cs) | 테스트 씬의 게임 상태와 처치수를 관리하고 성공·실패를 처리한다. |

