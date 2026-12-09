# 평가 항목별 증거 및 재평가 안내

평가 대상: [https://github.com/ddaeg2sister-art/Cortis](https://github.com/ddaeg2sister-art/Cortis)의 기본 브랜치 **master**. 학교 저장소 [KYU-SW/4-](https://github.com/KYU-SW/4-)는 원본 개발 이력이다. 12월 8일 평가 보고서의 대상 커밋 `9d62b24`는 이전 버전이며, 현재는 최신 개선본으로 동기화되었다. 재평가 시 최신 master HEAD를 사용한다.

| 배점 | 반영한 내용 | 증거 | 남은 검증 |
|---|---|---|---|
| 10 배경 | 학습 대상·목표, 환자안전 및 반복 학습의 필요성 | [README](../README.md), [선행연구](RESEARCH_BASIS.md) | 최신 홈 화면 및 실제 대상자 요구 확인 |
| 20 기술 | 기술 선정 이유, 랜덤 출제 알고리즘, REST·UID·예외 흐름 | [기술 설계](TECHNICAL_DESIGN.md), [Cortis 소스](../Cortis) | 실제 기능 및 보안 시험 |
| 10 근거 | 20문항별 기기 자료, 교육 설계 논문, 문헌의 적용 범위 | [문항 근거](CONTENT_REVIEW.md), [선행연구](RESEARCH_BASIS.md) | 전문가 문항 검수 |
| 20 차별성·기여 | VenTrainer, Smart Pump App, RhythmPath 비교 및 실제 커밋 연결 | [평가 및 기여](EVALUATION.md), [사전·사후 문제](PILOT_QUIZ.md) | 학생 평가 결과 및 팀별 역할 확정 |
| 40 완성도 | 8개 데이터 검사, Android 자동 빌드, APK 배포, 설치 안내 | [테스트 기록](TEST_REPORT.md), [개인 CI](https://github.com/ddaeg2sister-art/Cortis/actions/runs/48284012176), [개인 Releases](https://github.com/ddaeg2sister-art/Cortis/releases/latest) | APK 설치, 최신 시연 화면·영상 및 수동 시험 |

자동 검증 성공 커밋: `a9d02d3a69636b7f05b3dd5a73cb94661ad01323`. 실제 측정되지 않은 결과는 PASS 또는 교육 효과 입증으로 표시하지 않는다. 점수는 교수 평가로 확정된다.
