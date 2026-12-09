# 선행연구와 교육 설계 근거

최종 발표 자료(2026-12-10 발표 예정)의 선행연구 비교 및 학습 방식(p.5, p.8)을 현재 Cortis 구현과 연결한다. 발표 자료에서는 메디 서포트라는 이름을 사용한다. 아래 연구는 외부 연구의 결과이며 Cortis 자체의 효과를 측정한 결과가 아니다.

## 1. 환자 안전 및 교육의 필요성

- Dieckmann, Rall & Ostergaard (2009). The role of patient simulation and incident reporting in the development and evaluation of medical devices and the training of their users. *Work*, 33(2), 135–143. [DOI](https://doi.org/10.3233/WOR-2009-0860). 실제 사건 분석과 모의훈련을 결합해 기기 사용자의 오류와 교육 요구를 파악하는 방법을 제안한다. Cortis의 모의 오류 상황 구성에 대한 배경 근거로 활용한다.
- Shields & Latter (2019). Improving the uptake of medical device training to promote patient safety. *Nursing Standard*, 35(1), 31–34. [DOI](https://doi.org/10.7748/ns.2019.e11219). 의료기기 사용 역량 교육의 필요성을 설명한 현장 사례이다. 특정 학교 학생의 교육 부족 비율이나 Cortis의 사고 감소율을 의미하지 않는다.
- WHO (2011). [Patient safety curriculum guide: multi-professional edition](https://www.who.int/publications/i/item/9789241501958). 보건의료 전공 학생 및 현직자의 환자안전 교육을 위한 지침이다. 실제 환자 대신 모의 상황에서 안전한 판단을 익힌다는 교육 목적에 연결한다.

## 2. 최종 발표에서 사용한 학습 설계 논문

| 논문 | 연구 결과 및 한계 | Cortis 적용 |
|---|---|---|
| Aalaei et al. (2026). Design and evaluation of a gamified mobile application for teaching cardiac rhythm interpretation to nursing students: a quasi-experimental pre–post study. *BMC Medical Education*, 26, 882. [DOI](https://doi.org/10.1186/s12909-026-09138-2) | 간호학생 13명, RhythmPath 2주 사용 후 평균 지식 점수 39.48→51.79(p=0.03), 만족도 4.45/5. 대조군 없는 소규모 연구로 일반화 제한. | 모바일 반복 실습, 해설 및 학습 기록 설계의 참고. Cortis는 RhythmPath와 달리 ECG 판독이나 게임화 기능을 그대로 구현하지 않음. |
| Mertens & Lindner (2025). Computer-Based Answer-Until-Correct and Elaborated Feedback: Effects on Affective-Motivational and Performance Outcomes. *Journal of Computer Assisted Learning*, 41(2), e13112. [DOI](https://doi.org/10.1111/jcal.13112) | 대학생 97명 대상 과학 지식 문항 실험. 무피드백 대비 재시도·상세 피드백이 유익했고 상세 피드백의 사후 회상 성과가 재시도 피드백보다 높았다. 의료기기 교육에 직접 적용한 연구는 아님. | 오답 시 재선택, 정답 시 상세 판단 근거 및 대응 가이드 표시. 두 피드백을 결합한 Cortis의 효과는 별도로 검증해야 함. |

## 3. 비교 모델

| 비교 대상 | 목적·범위 | 방식 | Cortis와의 차이 |
|---|---|---|---|
| [Hamilton VenTrainer](https://www.hamilton-medical.com/en_US/Academy/VenTrainer.html) | Hamilton 인공호흡기 교육 | 장비 인터페이스와 환기 조작 학습 | Cortis는 5종 장비의 증상 기반 오류 판단에 집중하고 동적 조작 시뮬레이션은 제공하지 않음. |
| Quattromani et al. (2018). Smart Pump App for Infusion Pump Training. *Clinical Simulation in Nursing*. [DOI](https://doi.org/10.1016/j.ecns.2017.11.004) | 초보 스마트 수액펌프 사용자 교육 | 모바일 앱을 활용한 펌프 교육 연구 | Cortis는 수액펌프뿐 아니라 혈압계·심전도·산소포화도계·인공호흡기까지 한 앱에서 오류 판단을 학습. |
| RhythmPath (2026) | 심장 리듬 판독 | 게임화 모바일 학습 | Cortis는 오류 원인 및 대응 가이드와 개인별 학습 기록을 제공. |
| Cortis | 의료기기 5종, 오류 상황 20개(저장소 데이터 기준) | 4지선다, 오답 재시도, 상세 가이드, 일일 목표 및 7일 기록 | 실습 전 기초 이해와 반복 복습을 지원하는 교육용 앱. |

비교 대상의 학습 기록 유무나 기능 우월성은 확인하지 않은 경우 단정하지 않는다.

## 4. 근거 → 기능 → 검증 연결

| 교육적 요구 | 구현 | 확인할 증거 |
|---|---|---|
| 환자 없이 오류 판단 연습 | 가상 시나리오, 안전 주의사항 | 문항별 공식 매뉴얼 및 전문 검수 |
| 반복 학습 | 랜덤 3문항, 일일 목표 3문항 | 실습 완료 및 일일 기록 기능 시험 |
| 즉시 피드백 | 오답 비활성화 및 재시도, 정답 후 상세 해설 | 정오답 처리·가이드 화면 시험 |
| 자기주도 학습 | 계정별 최근 7일 학습 기록 | UID별 기록 분리 및 조회 시험 |
| 학습 효과 확인 | 사전·사후 문제 및 설문 계획 | 실제 참여자 측정 결과(아직 미확보) |

기기별 대응 근거는 [CONTENT_REVIEW.md](CONTENT_REVIEW.md), 학습 효과 측정은 [EVALUATION.md](EVALUATION.md), 기술 구현은 [TECHNICAL_DESIGN.md](TECHNICAL_DESIGN.md)를 참조한다. 외부 문헌의 효과 수치를 Cortis 결과로 사용하지 않는다.
