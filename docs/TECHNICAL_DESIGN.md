# 기술 설계 및 구현 근거

기준 소스: [개인 저장소 master 동기화 커밋](https://github.com/ddaeg2sister-art/Cortis/commit/a9d02d3a69636b7f05b3dd5a73cb94661ad01323). 문서 설명은 해당 소스의 실행 경로를 기준으로 한다. 코드 변경 없이 문서만 개선한다.

## 1. 기술 선정과 트레이드오프

| 기술 | 선택 목적 | 대안 및 한계 |
|---|---|---|
| .NET MAUI / C# / XAML | 수업 환경에서 모바일 화면과 이벤트 로직을 구현하고 Android로 빌드 | 네이티브 Android와 달리 플랫폼 공통 코드 활용 가능. 현재 검증 대상은 Android만 해당 |
| 코드 비하인드 + 서비스 클래스 | 초급 프로젝트의 화면 이벤트와 인증·HTTP 책임 분리 | MVVM 전용 프레임워크는 미사용. 화면 의존 로직의 단위 테스트가 어려움 |
| Firebase Authentication REST | 이메일 로그인 및 UID·ID 토큰 획득 | 직접 REST 연동으로 요청 구조 파악 가능. 토큰 자동 갱신 미구현 |
| Firebase Realtime Database | 문항과 사용자별 날짜 기록을 JSON으로 저장·조회 | 로컬 Preferences보다 계정별 기록 관리에 적합. 네트워크 의존, 오프라인 대체 미구현 |
| GitHub Actions + Python unittest | 데이터 계약 검사 및 Android 빌드 재현성 확보 | C# 실행 로직·UI·실제 서버 통합 시험을 대체하지 않음 |

## 2. 핵심 코드 및 데이터 흐름

| 책임 | 파일·함수 | 실제 동작 |
|---|---|---|
| 인증 | [AuthService.cs](../Cortis/AuthService.cs) | Email/Password REST 인증, CurrentUser에 UID·ID/refresh token 저장. 로그아웃 시 CurrentUser 초기화 |
| 원격 조회 | [FirebaseService.cs](../Cortis/FirebaseService.cs) | HTTP GET 및 JSON 역직렬화. 실패 시 null 반환 |
| 실습 | [PracticePage.xaml.cs](../Cortis/PracticePage.xaml.cs) / OnAppearing, ShowQuestion, OnAnswerClicked, OnNextClicked, Shuffle | 문항 구성, 보기 섞기, 정오답, 마지막 문제 완료 후 저장 |
| 기록 | [StudyService.cs](../Cortis/StudyService.cs) / SaveResultAsync, GetTodayAsync, GetHistoryAsync | 인증 UID 경로에 PATCH, 날짜별 서버 increment, GET 조회 |
| 홈·마이 | [HomePage.xaml.cs](../Cortis/HomePage.xaml.cs), [MyPage.xaml.cs](../Cortis/MyPage.xaml.cs) | 화면 진입 시 오늘/최근 7일 학습 기록 조회 |
| 가이드 | [GuidePage.xaml.cs](../Cortis/GuidePage.xaml.cs) | 기기·오류 선택 및 상세 해설 조회, 새로고침 |

```mermaid
sequenceDiagram
    participant U as 학습자
    participant P as PracticePage
    participant F as FirebaseService
    participant D as Realtime Database
    participant T as StudyService
    U->>P: 실습 시작
    P->>F: 문항 조회
    F->>D: GET medicalDevices.json
    D-->>F: JSON
    F-->>P: 기기 및 오류 모델
    P-->>U: 랜덤 3문항과 4개 보기
    loop 문제 풀이 및 재시도
        U->>P: 답 선택
        P-->>U: 오답 안내 또는 상세 가이드
    end
    U->>P: 실습 완료
    P->>T: SaveResultAsync
    T->>D: 인증 UID 경로 PATCH / increment
    D-->>T: HTTP 응답
    T-->>P: 성공 또는 예외
    P-->>U: 완료 또는 저장 실패 안내
```

## 3. 랜덤 출제 알고리즘

1. 원격 데이터에서 오류 목록이 비어 있지 않은 기기만 선택한다. 기기 3종 이상 및 전체 고유 오류명 4개 이상인지 검사한다.
2. `Shuffle<T>`는 뒤에서부터 현재 위치까지 균등한 인덱스를 `Random.Shared.Next(i+1)`로 뽑아 교환하는 Fisher–Yates 방식이다.
3. 섞인 기기 목록에서 처음 3종을 선택하고 각 기기에서 오류 하나를 무작위로 선택한다.
4. 동일 기기 내 정답과 다른 고유 오류명을 우선 섞고, 부족하면 다른 기기의 고유 오류명을 추가하여 앞의 3개를 오답으로 사용한다.
5. 정답 1개와 오답 3개를 다시 섞어 버튼에 표시한다. 오답 선택 횟수는 누적하고 선택된 오답 버튼은 비활성화한다. 정답은 모든 보기 비활성화 및 해설 표시로 연결한다.

정상 스냅샷(5종, 기기당 4문항)의 가능한 기기 조합은 5C3=10, 순서를 무시한 문항 조합은 10×4³=640이다. 기기 순서까지 구분하면 3,840개이다. 이는 데이터가 조건을 충족할 때의 이론적 조합 수이며, 사용 기록에 따라 중복을 방지하는 알고리즘이나 통계적 무작위성 시험은 구현하지 않았다.

## 4. 학습 기록과 보안

`users/{uid}/studyHistory/{yyyy-MM-dd}`에 완료 실습 수, 해결 문제 수, 오답 선택 수를 서버 increment로 누적한다. 실습을 완전히 종료한 시점에 저장하며 날짜는 기기의 로컬 날짜를 사용한다. 예를 들어 기존 기록이 sessions=2, solved=6, wrong=4인 상태에서 3문항을 해결하고 오답을 2회 선택하면 예상 저장 결과는 3, 9, 6이다. 이는 코드에 근거한 예시이며 실측값이 아니다. 해결 수는 재선택 후 정답을 포함하므로 최초 정답률 지표가 아니다.

Firebase 규칙의 의도는 공개 문항 읽기와 인증 UID 본인 기록의 읽기·쓰기를 분리하는 것이다. [설정 예시](SETUP.md)는 실제 서버 검증 결과가 아니다. ID 토큰·계정 이메일·비밀번호를 시연 자료에 공개하지 않는다. 사용자 자신이 기록을 변경하는 것을 막는 서버 측 검증 및 앱 무결성 검증은 구현하지 않았다.

## 5. 예외 및 기술적 한계

| 조건 | 현재 코드 | 남은 검증 또는 개선 |
|---|---|---|
| Firebase 조회 실패 | 연결 실패 안내, 실습 선택 버튼 비활성화 | 네트워크 끊김 수동 시험 |
| 기기 또는 전체 고유 오류 부족 | 예외 처리로 문제 출제 중단 | 실제 잘못된 데이터의 UI 시험 |
| 저장 실패 | 완료 버튼 다시 활성화, 실패 메시지 | 응답 유실 후 재시도 시 중복 증가 위험; 세션 ID 기반 멱등 저장 향후 개선 |
| 인증 만료 | HTTP 실패 가능 | 자동 토큰 갱신 및 재로그인 UX 개선 |
| 비정상 원격 데이터 | 최소 개수 검사 | 필수 필드·빈 오류명 등 원격 데이터 전체 검사 추가 필요 |
| 오프라인 | 자동 로컬 대체 없음 | 캐시 및 동기화 정책 향후 개선 |

이전 로컬 `CreateDevices()` 및 Preferences `SaveStudyResult()`는 잔존 함수이며 현재 실습의 자동 fallback이 아니다. 따라서 과거 발표 자료의 로컬 저장 설명 대신 현재 원격 실행 경로를 기준으로 설명한다.

## 6. 시험과 배포의 범위

[개인 저장소 CI 성공 기록](https://github.com/ddaeg2sister-art/Cortis/actions/runs/48284012176)에서 데이터 검사와 Android Debug 빌드가 모두 성공했다. [테스트 보고서](TEST_REPORT.md)에 실제 기능 시험 항목을 별도로 관리한다. 배포 APK는 학교 저장소 APK와 동일 해시인 평가용 Debug APK이다. 환자 안전 효과, 실제 장비 제어, 모든 기기의 임상 정확성은 검증하지 않았다.
