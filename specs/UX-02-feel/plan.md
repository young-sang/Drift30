# UX-02 plan (피드백 ② 이후)

- 처음 구현(코드 움직임: FeelConfig·FeelTween·ChipBurst·NodeFeel·PlaceFeel, 커밋 2202444)은 피드백 ②로 되돌림(eeb3fca).
- `HitEffectData`(프레임·fps·가로 칸·높이·Sprites-Default 재질·카메라 설정), `HitEffect`(프리팹, `Choppable.Hit` 구독), `SpriteSheetPlayer`(한 번 재생 후 없어짐, 카메라 기울기만큼 세움).
- 데이터 `Data/Effects/HitEffect_Tree`·`HitEffect_Stone`, 프리팹 CoastalTree·StonePile.
- 그림이 오면: `Art/Sprites/Effects/`에 넣고 격자 시트로 확인 → 256×256 6장으로 잘라(Multiple) 데이터 frames에 넣는다.
