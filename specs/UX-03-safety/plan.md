# UX-03 plan

- `GameSpeed`에 `keysEnabled`(Awake에서 `Application.isEditor`)를 두고, 꺼져 있으면 키 입력과 `Set`을 받지 않는다. 배속 표시는 `Changed` 신호로만 뜨므로 따로 고칠 것 없음.
- 빌드 확인은 실제 빌드 대신 `keysEnabled`를 false로 바꿔 같은 분기를 시험한다.
