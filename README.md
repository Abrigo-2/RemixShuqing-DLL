Made using [the Slugbase project template](https://github.com/SlimeCubed/ExampleSlugBaseMod/archive/refs/heads/master.zip)!!
These are NOT the playable mod's files!! You can find those in [the other repository](https://github.com/Abrigo-2/RemixShuqing).

The DLL adds the following features for the Shuqing slugcat:
- Whenever the Shuqing is exhausted, it will emit LizardBubbles, matching its "Spot" color property! This makes the exhaustion state more telling, the only sign used to be the light radius narrowing, which isn't noticeable in lit up areas without a background.
- In-game tutorials regarding the jump boost mechanics! It plays upon entering LF_E05 during the story campaign.
- A Conversation class! It will trigger a hardcoded conversation, like echoes or iterators, upon entering its trigger radius.
- An "ending" character select scene.


Features left to implement:
- Prevent the Shuqing from getting exhausted during fast pole climbing.
- Disable the cyan light source during the vanilla ending cutscene.
- Allow DMS compatibility. (somehow...)
- Disable the Slugbase exception for reusing the Shuqing's slugcat ID.
- Enable flat Slugbase CustomScenes if not using high quality settings. (somehow...)