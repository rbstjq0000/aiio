# 섬 키우는 게임 기획

`index.html` 열면 그림이랑 같이 볼 수 있어요. 게임은 아직 안 만들었어요.

## 말투
- `~합니다` 쓰지 말기. 번역투도 금지. 옆에서 말하듯이 짧게.
- 멋 부린 문장, 짝 맞춘 문장, 뜬구름 잡는 말 빼기.
- 기획 글, 게임 안에 나오는 글, 대화 전부 똑같이.

## 정해진 거
- 팰월드처럼 생활 게임들 재밌는 것만 섞기. 멀티 되게.
- 떠들고, 서로 돕고, 키우고, 희귀한 거 모으고, 탐험하는 힐링 게임.
- 웃어서 돼지 잡기 같은 건 추억 이벤트로만.

## 물어보는 중인 거
- 우리 섬(샌드박스) + 항구(온라인) + 먼바다(탐험)로 나누기
- 오래 쓴 물건이 눈 뜨고 일 도와주기. 확률은 다 보여주고, 계속 쓰면 무조건 뜸
- 위에서 내려다볼지, 뒤에서 따라갈지
- 처음 만들 건 우리 섬 하나랑 가까운 섬 하나. 항구는 그다음

## 찾아본 거 (2026-12-23)
- 팰월드 한 서버 32명: https://en.wikipedia.org/wiki/Palworld
- 포코피아 500만 장: https://www.businesswire.com/news/home/20260813580796/en/Global-Sales-of-Pokmon-Pokopia-for-Nintendo-Switch-2-Surpass-5-Million-Units
- 포코피아 같이 하는 건 4명까지: https://nintendolife.com/guides/pokemon-pokopia-multiplayer-guide-how-to-play-with-friends
- 뉴월드 2027-01-31 종료: https://www.pcgamer.com/games/mmo/new-world-will-join-the-graveyard-of-defunct-mmos-when-it-goes-offline-in-2027/
- 발하임, 다섯 명이 만들어서 일주일에 100만 장: https://www.pcgamer.com/uk/co-op-survival-game-valheim-sells-a-million-copies-in-a-week
- 엔씨랑 웹젠 2심 169억 (대법원 결과는 못 찾음): https://www.hankyung.com/article/202503273305i
- 닌텐도랑 팰월드 소송 (결과는 못 찾음): https://automaton-media.com/en/news/nintendo-and-the-pokemon-company-have-reportedly-narrowed-palworld-lawsuit-to-older-versions-of-the-game-only-likely-thanks-to-preventive-updates-by-pocketpair/
- 펄어비스 도깨비 2028년: https://gematsu.com/2026/12/dokev-launches-in-2028-for-ps5-xbox-series-and-pc-gameplay-trailer

## 그림 다시 그리려면
`draw/`에서 `npm i @fontsource/do-hyeon` 하고 `node shot.js 이름 가로 세로`.
캐릭터랑 도형은 `meari/src` 걸 가져다 써요. 플레이라이트랑 `meari/node_modules`가 있어야 돌아가요.

| 이름 | 크기 | 그림 |
|---|---|---|
| world | 1500 1240 | 세계 |
| a, b | 1400 1000 | 아침, 낮 |
| c, d | 1400 1130 | 노을, 밤 |
| e | 1400 520 | 눈 뜬 물건들 |
| f | 1400 470 | 물뿌리개 세 단계 |
