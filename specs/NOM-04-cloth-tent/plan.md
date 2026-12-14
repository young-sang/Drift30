# NOM-04 plan

NOM-01이 은신처를 `ShelterData` 단위로 만들어 두어(`Shelter.data`, `ShelterUser`가 `shelter.Data`로 문구·배율을 읽음, 저장은 `Shelter` 컴포넌트·`SaveTag`로 일반 처리) **코드 수정 없이 데이터만 더한다.**

- 데이터
  - `Item_ClothTent`(id `cloth_tent`, "천 텐트", 한 칸 1, `useCount` 15, `plantPrefab` = ClothTent, `firstPlaceLine` "이건 오래 쓰겠어.", 그림 임시 = 임시 은신처 아이콘).
  - `Recipe_ClothTent`(판자 4·천 6·밧줄 3·말뚝 4 → 천 텐트 1, 놓기 프리팹 없음 = 인벤토리로).
  - `CraftingConfig.workbenchRecipes` 맨 아래에 한 줄만 더함(제작대 창 6줄 — NOM-03 세션에 알림).
  - `ShelterData_ClothTent`(ShelterData 복제, item = 천 텐트, packedText "텐트를 챙겼어.", collapsedText "텐트가 해졌어.").
  - `Prefabs/ClothTent.prefab`(Shelter.prefab 복제, `Shelter.data` 교체, `SaveTag` "ClothTent", 그림 임시 = 임시 은신처). SaveCatalog는 자동 등록.
- 그림: `Drift30_ClothTent`(땅, 1.5칸)·`Drift30_ItemClothTent`(아이콘) 요청서 + artloop. 들어오면 격자 시트 → 사용자 확인 뒤 교체, [E]·막대 높이 맞춤.
- 확인: 콘솔 0건, 플레이 모드 상태 값으로 기준 1~3, 임시 은신처 3밤 회귀, 1920×1080·홀수 창 캡처. save.json 백업·복원.
