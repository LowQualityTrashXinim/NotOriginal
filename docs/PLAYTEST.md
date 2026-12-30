# Playtest guide (v0.37.0, single player)

A checklist for a full single-player playthrough, in progression order. Each stage lists the bosses to fight and the gear to try,
with the things I'm least sure about marked **Check**. Multiplayer isn't covered.

Everything is built and compiles. Little of what came after v0.9 has a confirmed playtest, so the lists right below matter most. Tick things off as you go.

## Newest first

### v0.37: fairer enemy shots
Regular enemies and minibosses only; bosses are the same. A bot tried all 390 against a player behind a wall.
- [ ] Master mode caves: no circles, rings, beams or falling things from an enemy on the other side of a wall. A closed door counts as a wall.
- [ ] Ghosts still come through walls, but attack only once they're out in the open.
- [ ] Rings have gaps where a wall blocks them, and beams stop at the wall. **Check:** does it read well?
- [ ] **Check:** enemy shots hit for about two thirds of the enemy's touch now, on every difficulty. In Master that is a quarter of what it was. Too soft anywhere?

### v0.36.3: tested without graphics
A bot has played every dimension with the real bosses, so rules, doors, rewards and coming back work. **What it can't see is how things look and feel**, so look at that first:
- [ ] Doors, caps, bells, shells, lamps, pins and rings are drawn in the right place.
- [ ] Your echo in the Endless Archive, with armor, dyes and wings.
- [ ] A new small world has all ten structure icons on the map.

### v0.36.2: marks in rooms
- [ ] `/room load Undercap/Gulf1` shows red boxes with notes on the caps and the door. `/room mark test` adds one, the same again removes it.
- [ ] Save a room with marks and load it mirrored (`h`): the marks move along.
- [ ] Five shells in the Cantor's arena, five lamps in Penumbra's.

### v0.36: six more dimensions
Recipes and places are in `PROGRESSION.md`. For each: does the sign at the start explain enough, is the rule still fun in the fourth hall, and does the fight feel different from the one outside?
- [ ] **The Mirage Hall still plays as before.** Its code was moved around.
- [ ] **Undercap:** throws grow by 5 blocks a time up to 22, holding Down lands softly, no fall damage. The pit in the gulf and rotten floor in the fight sting. **Check:** the caps are easy to hit.
- [ ] **Belfry:** in the last 2 seconds a line shows whether the bell sees you (red) or not (blue). A toll costs 35% life. Slabs in the fight break and come back.
- [ ] **Drowned Choir:** shells sing, then "Your turn". A wrong note costs 12% and it sings again. **Check:** can you tell the notes apart, and is 15 seconds in the fight fair?
- [ ] **Endless Archive:** your echo appears after 3 seconds and looks like you. **Check:** it draws right with armor, dyes and wings. Plates, gates and pages work with it, and it hurts enemies and the boss.
- [ ] **Totality:** dark outside the lights, and half a second to get back in before you lose life. **Check:** can you still see enemies and the floor?
- [ ] **Blank Page:** pins show the distance in blocks. Two pins more than 26 apart start over. Enemies are ghosts until drawn. **Check:** dropping through platforms sets pins too. Is that annoying?
- [ ] In all: doors lock until the hall is solved (some never do), dying puts you back at the start of the hall, three rewards at the end, and you come out where you went in with the boss counted.
- [ ] The mushroom house of Gloomcap Sovereign holds a Cap Parasol.

### v0.35: structures lead to dimensions
- [ ] The Matriarch's desert pyramid holds a Mirage Doorknob, and the map shows that icon. In an existing world too, if its chest was never touched.
- [ ] The materials in the chest make one Shimmering Scarab, and that still calls her in the desert.
- [ ] Every other structure still holds its summon item.

### v0.34: the Mirage Hall
Needs **Subworld Library** enabled. Craft the Mirage Doorknob (5 gold or platinum bars, 50 sand, 10 glass, anvil) and use it in a desert after the evil boss.
- [ ] You arrive between two doors under an inscription. The one with a shadow leads home, the other bursts.
- [ ] **Check:** can you see the shadows? Under doors, chests, enemies, floors, platforms, and beside the plugs in the wall hall.
- [ ] Real and false stone look the same, also where they touch the bricks around them and on the map.
- [ ] Doors, Floor, Treasury, Pack and Wall each appear once, in a new order every visit.
- [ ] False door: back to the start of the hall with a pack, and the doors change places. False chest: scarabs.
- [ ] Copies of enemies can't be hurt, don't hurt on touch, and fade with the real one. Their shots are real, like the Matriarch's copies.
- [ ] Dying puts you at the start of the hall you were in.
- [ ] The fight starts by itself in the arena. Every 8 seconds platforms change after shimmering for 1 second.
- [ ] After the fight: three items, one to take, and a door out. Are the choices worth it?
- [ ] **Back home:** you stand where you used the knob, and the Matriarch counts as beaten (Boss Checklist, Underground Desert open).
- [ ] No block can be dug or placed in there, and nothing spawns by itself.
- [ ] **Fixed in v0.34.1:** no "not welcome" message and no life drain in there.
- [ ] Living On Edge: her extra attack stays on, the world hazards are off.
- [ ] `/room` commands, see `STRUCTURES.md`.
- [ ] **The question that matters:** would you go in a second time?

### v0.33: dust stars, rings and blasts
- [ ] Slow weapons (0.65s or more a shot): rings, streaks and a star at the muzzle, and up to 3 rings behind the shot in flight.
- [ ] Two slow guns next to each other look different. The same gun always looks the same.
- [ ] Fast weapons: one small ring every third shot. **Check:** not annoying after a minute of firing.
- [ ] Right-clicks of normal weapons show the full picture.
- [ ] Hits leave a small star, critical hits a larger one, kills a star in a ring.
- [ ] Dark weapons (shadow, ink, blood) draw their rings with small crosses that hang in the air.
- [ ] Skills, bursts, spell cards, drinks and summons have rings of their own.
- [ ] **Check:** frame rate with several bursts on many enemies. The dust thins out above 900 and stops at 1800.
- [ ] Config > Effects > Dust turns only this off.

### v0.32: effects
Settings > Mod Configuration > Effects. Nothing in this wave changes a number.
- [ ] **Check:** can you still read a busy fight (Refractor, The Original, a roguelike arena)? Enemy shots are always drawn on top. If it is too much, tell me which part.
- [ ] **Check:** frame rate with a fast gun, 6 minions and an area burst on every hit.
- [ ] Area blasts: the ring stops where the damage stops.
- [ ] Trails, muzzle flashes and hits: one old weapon of each class, one elemental weapon, one whip.
- [ ] Swung weapons without a slash of their own have an arc. **Check:** it sits on the blade facing left and right.
- [ ] Item pictures: accessories, runes, empowerments and held items pop up above you when they go off, not all the time.
- [ ] Worn items give off small shapes, and stop when the eye next to the slot is closed.
- [ ] Spell cards, elemental skills and bursts open a circle around you. Reactions flash in two colors.
- [ ] Healing, mana, shield, barrier, a finished armor set, a dropped item: each shows something.
- [ ] Strength 0 turns all of it off, 150 is brighter.

### v0.31: growth, 52 four-star kits, the Outlander swords
- [ ] Growth: the tooltip shows x1 before the mechanical bosses, and the right step after each boss. A 3-star says it never grows.
- [ ] **Check:** does a 5-star really keep up after Plantera, the Cultist and Moon Lord, without beating the crafted weapons of that stage? This is the number I'm least sure of.
- [ ] A 4-star feels fine through Plantera and is clearly behind after the Cultist. A 3-star is behind after the mechanical bosses.
- [ ] Collection: all 299 fit in the panel. **Check:** small windows and high UI scale, it is wider now.
- [ ] Guards (Dune Warden's Bulwark, Stormkeel Cleaver, Curtain-Call Banner): getting hit during the 0.75s makes the strike stronger.
- [ ] Second right-click: Diver's Pressure Hook, Witch-Hunter's Bell, Drowsing Leaf.
- [ ] Nightshift Lance steps behind the enemy, never into blocks or through walls.
- [ ] Hundred Trades and Outlander's Current cost life but never kill you.
- [ ] Tycoon's Abacus: the screen eats small hostile shots, large ones pass.
- [ ] Helpers that chase (hound, scrap mouse, stone top, pod) reach enemies and don't jitter. **Check:** they go through walls.
- [ ] Outlander's Verdure: the lamp changes with the first Water, Lightning or Fire hit near it.
- [ ] Healing: the ten 4-star Menders. **Check:** two or three healing helpers out at once may be too much.

### v0.30: 12 more artifact sets
- [ ] The new sets drop from Artifact Caches at their stage, show their bonuses, and light up at 2 and 4 pieces.
- [ ] Moonlit and starlit sets really raise those reactions. **Check:** Moonset Matins while another weapon is out, which should be the stronger half.
- [ ] Curtain of Hoar only works while the burst is on cooldown, and switches between normal and burst damage.
- [ ] Kestrel's Descent on Bullrush Gauntlets. **Check:** plunges at 5 stacks, +100% with the 2-piece, may be too much.
- [ ] Herald of Winter with a fast sword: the spark basically never goes out while you attack. Is that fine?

### v0.29.1: longer swords
- [ ] Elemental swords and greatswords swing larger and send a slash toward the cursor. **Check:** is 18 tiles at 80% damage right next to bows and tomes?
- [ ] One cut never hits the same enemy twice. **Check:** an enemy right at the tip of the blade, and one that gets knocked back.
- [ ] The slash stops at walls, but not at platforms. **Check:** cutting slightly downward on flat ground.
- [ ] Without an element, the slash has the color of the blade.
- [ ] The larger blades don't cover too much of the screen. **Check:** Nightwatch Rapier and Raincourt Blade during their skills, which add more reach.
- [ ] Fast swords (Flurry) in a crowd: passives with a chance on hit shouldn't go off all the time.

### v0.29: 26 five-stars, 33 four-stars, moonlight and starlight
You need particular weapons for this, so a cheat mod saves a lot of gems.
- [ ] Moonlight: with a moon weapon, Lightning on a wet enemy, Water + Grass, and Stone on a wet enemy say "Moonlit". Bloom gives Dew.
- [ ] Starlight: with a star weapon, Ice + Lightning leaves a field of stars, and Wind on an iced enemy hits twice. Both say "Starlit".
- [ ] The light lasts 15s after you switch, so an older weapon can set off the reaction.
- [ ] Flying (Highrider's Bow, Drowsy Pillow Book, Great Winding Key): steering feels controllable, landing never hurts, gravity is back when you switch in the air.
- [ ] Weapons with a second right-click do what the tooltip says: Lampkeeper's Halberd, White Steed Saber, Northwind Twinblade, Engraver's Lance, Banquet Blade, Swan-Ice Foil, Naturalist's Field Bow, Gradient Theorem, Palace Anchor.
- [ ] Naturalist's Field Bow: the stone puppy keeps up, gets over blocks, and the third treat lands it on an enemy.
- [ ] Great Winding Key: the gunner aims at the cursor and the heat bar under you matches how fast it fires.
- [ ] Bullrush Gauntlets: plunges chain from the headbutt. **Check:** Passion with C1 and C4 may hit too hard.
- [ ] Noonfall Greatsword at 100 Spirit, and Engraver's Lance at 100 Will: big, but not a boss kill. **Check:** these are the ones I'd watch most.
- [ ] 4-stars that ask for something: Stout Femur (running), Homecoming Fang (away 5s), Skeleton Key (two debuffs), Golden Cadenza (changes every 10s).

### v0.28: the Echo Well, 3 and 4 star weapons
- [ ] Every boss drops 1 to 3 Primal Gems. **Check:** the Twins, Tick & Tock and the Eater of Worlds give one drop per fight, not one per part.
- [ ] Before 5 bosses the Echo Well shows how many are beaten. At the fifth there is a message in chat, once.
- [ ] Right-click on a gem and K both open and close it. The gem isn't used up by opening.
- [ ] Pull 1 and Pull 10: the right number of gems is spent, cards turn over one by one, a click shows them all, and the weapons land in your inventory (or at your feet if it's full).
- [ ] The two counters go down and reset properly, and are still right after saving and loading.
- [ ] Collection: pulled ones light up, hovering shows the tooltip.
- [ ] Ctrl + right-click breaks a spare. Favorited ones, and your only copy of a 5-star, can't be broken.
- [ ] The first lines of every elemental weapon show its stars, type and style.
- [ ] Equal power: two weapons of different speed kill an early Hardmode enemy in about the same time. **Check:** Barrage bows (use time 10) against high defense.
- [ ] Kits at equal damage: which 5-stars feel clearly too strong or too weak now? Their kits were tuned for different stages, so this is the balance I'm least sure of.
- [ ] 4-star passives show on the gauge or as the Stance buff. **Check:** Backstreet Flash, Dockhand's Gaff, The Troubadour's Debut (on taking it out), Catch of the Day.
- [ ] Weak spots (the top third of an enemy) feel fair on small and flying enemies.

### v0.27: Grass, 29 more elemental weapons, constellations
Needs 5-stars of different elements, so use a cheat mod or a lucky well.
- [ ] Constellations: the row of six items shows in the tooltip, Left Shift lists the effects, active ones are gold. Carrying, wearing and an open Void Bag all count. **Check:** the tooltip still fits the screen with Shift held.
- [ ] The gauge under you is readable and matches what the weapon does. **Check:** Rosethorn Parasol (charges and Shells), Thunder's Repose, Crimson Debt.
- [ ] Seeds drop from Water + Grass, never more than 5. A Lightning hit near one sends a dart, a Fire hit sets it off.
- [ ] Quicken shows its own icon, and Lightning and Grass hits on it are clearly stronger.
- [ ] Burning ticks and stops after 4s.
- [ ] Drifter's Halo: floating feels controllable, landing never hurts, and gravity is back when you switch weapons in the air.
- [ ] Vinehook Cleaver's hook doesn't pull you into walls or get stuck. Cloudcrane Fan's leaps and plunge chain properly.
- [ ] Sovereign Tidecall and Bubbling Dosage: the stream follows the cursor and stops at walls the way you'd expect.
- [ ] Bond: Nightwatch Rapier and Crimson Debt don't get healed by elemental weapons until it's paid, and the debuff says how much is left.
- [ ] Cold Iron Knuckles, Encore of Tears and Sovereign Tidecall cost life but never kill you.
- [ ] Rosethorn Parasol fires Shells only after picking up crystal shards (any of the four elements + Stone).
- [ ] Scent Lamp, seeds, dolls, masks and shrines keep working after switching weapons. **Check:** frame rate with several out at once.
- [ ] New artifact sets: Tidal Nacre's burst, Ballad of Yore's extra damage, and Grand Tribunal counting life going up and down.

### v0.26: elemental weapons and artifacts
Set the Elemental Burst key in the controls menu if C is taken.
- [ ] Melee swings look right in both directions: the hand holds the grip, the slash follows the blade, small enemies aren't skipped. **Check:** greatswords and spears.
- [ ] Down + attack: charged attack on the ground, plunge in the air. It lands once, without fall damage. **Check:** on platforms, where Down also drops you through.
- [ ] Skill and burst cooldowns show as debuffs for the weapon in hand, and keep running while another is out.
- [ ] Element icons over enemies are readable, and the reaction's name shows when one happens.
- [ ] Only elemental weapons cause reactions; other weapons never do.
- [ ] Frozen enemies stop, bosses only slow down. Shards fly to you and the shield takes hits.
- [ ] Violet Decree never blinks you into a wall. Two-Faced Tide turns back into a bow with its normal look.
- [ ] Nightbane Vigil's mask and The Last Usher's skill cost life but never kill you.
- [ ] Artifacts: stats are rolled on pickup and stay after saving. Shift + right-click levels, Ctrl + right-click breaks (not favorited ones), plain right-click still equips. Two of the same piece can't be worn.
- [ ] Shimmer gives the next piece of the set with new stats.
- [ ] Set bonuses turn green in the tooltip at 2 and 4 pieces.

### v0.25: playstyles (Tank, Living Weapon, Debuffer)
Passive attacks and afflictions ignore Target Dummies, so test on real enemies.
- [ ] Tooltips: the playstyle's name under the item's name, damage per stack on afflicting items, keywords while holding Left Shift.
- [ ] Held items: work in hand and for 5s after switching, show in your hand at a good size, and put Spent Relic on you when used. Using one with no enemy near costs nothing.
- [ ] Tank: thorns and blasts after a hit feel strong for your defense. **Check:** bosses that touch you a lot (King Slime, Destroyer), and 5 or more Tank accessories at once.
- [ ] A block shows "Blocked" and Guard Broken; a last stand saves you once and shows Borrowed Time.
- [ ] Living Weapon: attacks start on their own when enemies come within 40 tiles. **Check:** frame rate and readability with 7 of them, +6 Amount and high Tempo.
- [ ] Debuffer: the numbers above enemies count up and match what you applied. **Check:** worms (stacks sit on the head), Hex bursting at the end, Burn jumping on death, detonators on a full boss.
- [ ] Afflictions alone kill at about the pace of a weapon of the same stage. This is the balance I'm least sure of.
- [ ] Kills by passive attacks and afflictions set off "Killing an enemy" effects once each.
- [ ] An upgrade line item replaces the one before it without doubling anything.
- [ ] Roguelike Run: held items and playstyle accessories show up as loot.

### v0.24: ore, gem and upgrade-line accessories
- [ ] Early on, the ore shields are worth a slot next to vanilla accessories but don't crowd them all out. **Check:** wearing 3 or 4 ore shields at once.
- [ ] Shields show on your character in their own color.
- [ ] An upgrade does everything the item before it did. Its tooltip lists it all, and the gold line names the next one.
- [ ] Two items of the same line can't be worn together; two of different lines can.
- [ ] Effects fire at a readable rate with very fast weapons. **Check:** Conductor's Cuff, Amethyst Ring and Topaz Ring lines on an 8 use time gun.
- [ ] Midas Signet counts coins right, and Dragon's Signet only charges when it softens a hit.
- [ ] Cooldown debuffs show: Dented Scutum, Spent Stillness, Spent Ember.
- [ ] Last upgrades (Heavenwire, Worldwall, Pendant of the Undying, Crown of All Colors) compare well with other post-Moon Lord accessories.

### v0.23: Living On Edge (new world, switch at world creation)
- [ ] The switch sits next to Roguelike Run without overlapping it, also in a small window.
- [ ] Above half life: potions are refused and not used up, regeneration stops, landing hits refills you. Below half: potions heal, but only up to half.
- [ ] A big hit from above half life leaves you at 1 life. The next one within 10 seconds can kill.
- [ ] Pounces, dives and volleys can be dodged after the red flash. **Check:** the first night with starting gear, and enemies in tight caves.
- [ ] Desperate enemies are scary but killable; a whole group crying at once isn't an instant death.
- [ ] Every boss's extra attack is readable on top of its own attacks. **Check:** Destroyer and Wall of Flesh (beams), Golem's room, Empress, Moon Lord.
- [ ] Each hazard: warning in chat, bar at the top, debuff when full, and the remedy works. **Check:** the dark isn't annoying while mining normally with torches.
- [ ] Cave-ins, lightning and falling stars always give time to move.
- [ ] Combined with Roguelike Run: no hazards there, the mode stays on after a death, and it's still possible.
- [ ] A normal world shows none of this.

### v0.22.3: spawns and runes
- [ ] Late game (caverns, night surface, underground jungle): vanilla enemies are the majority again, and this mod's still show up often enough.
- [ ] Dungeon: no cavern enemies inside, only Dungeon ones.
- [ ] Early game: enemy variety feels the same as before.
- [ ] Downpour, Patter, Clearbolt and Crimsonbolt runes are still worth a slot after their cut.

### v0.22: echo runes and four Relics
- [ ] Echo runes fire toward the cursor, hurt enemies and never hurt you. **Check:** ones that borrow a held or minion projectile (Pyrewhip, Wayfinder, Nightfall, Stardrift, Cyclone).
- [ ] Skyrend Halberd: held at the grip facing both ways, sweeps line up with the hits, the dash doesn't push you into walls, Down in the air slams once and gives no fall damage.
- [ ] Thunderclap Revolver: the last round hits harder, the reload always finishes, fanning uses ammo properly.
- [ ] Aurora Scepter: bolts fly to the cursor while weaving; crossing the curtain splits them once.
- [ ] Verdict Lash: stacks go up to 5, minions get the bonus, Judgment uses the stacks up.
- [ ] An older world gets the four new shrines on its first load.

### v0.21: runes and 120 enemies
- [ ] The Rune Etcher makes Blank Runes and runes; right-clicking etches the weapon in the selected hotbar slot; a fourth or duplicate rune is refused.
- [ ] The Runebreaker Chisel gives all runes back. Runes survive saving and reloading, and dropping the weapon.
- [ ] Rune attacks don't set off more runes.

### v0.19 to v0.20: Roguelike Run and combat potions
- [ ] World creation switch works; the dungeon has 3 chests, 1 shop and a boss room you can reach.
- [ ] Boss room seals when you walk in and opens on victory or if the boss leaves. The Descent Sigil builds the next depth.
- [ ] Difficulty with a Life Crystal and Mana Crystal in each chest: note the depth where you usually die and why.
- [ ] Death wipes the character and gives the starting kit, with a Grappling Hook.
- [ ] Rooms can't be dug out or softlock you. **Check:** bosses that need space (Destroyer, Duke Fishron, Wall of Flesh).
- [ ] The 40 combat potions brew at a bottle and their buffs do what they say.

### v0.17 to v0.18: Relics and the stat system
- [ ] Right-clicking a relic or a Relic Altar opens the panel; all 8 tabs fit, and holding a trophy near an altar installs it.
- [ ] Installing by crafting keeps the old upgrades.
- [ ] Build lines: one item per line; a Lens can't be worn with a Grip.
- [ ] Glyphs only change the held weapon's shots; no shots get stuck or multiply forever.
- [ ] Omen of Trials switches elites on and off; each affix is readable in a fight.
- [ ] Barrier and overheal bars match what you take and heal.

### v0.10 to v0.16: spell cards, Empowerments, Resonance, enemies
- [ ] Spell cards share one cooldown, even after changing accessories. The Copyist moves in and changes stock daily.
- [ ] Empowerments switch on when favorited, hotbar first, until power runs out. Power stops at 1 + different bosses beaten.
- [ ] Resonance tooltips turn gold with the partner carried or worn, and the effect shows.
- [ ] Minibosses are a rare surprise and drop their material, a packet and sometimes an Empowerment.

## World progression (new world)
The full map is in `PROGRESSION.md`. Old worlds keep the gates they were already past.
- [ ] Walk into the Corruption/Crimson before Rootwarden: chat warning, Unwelcome debuff, 3 s of grace, then a drain that grows. Leave and it fades.
- [ ] Same for the Underworld before Burrowmother and the Underground Jungle before Lanternkeeper.
- [ ] After beating the key boss, the biome is safe.
- [ ] A Rootwarden weapon's tooltip shows "Rootwarden's favour"; it hits Corruption/Crimson creatures (and the evil boss) harder. Minion and sentry shots too.
- [ ] Vanilla bosses feel a step tougher, not a wall. Note any that feel unfair.
- [ ] King Slime, the Eye, Skeletron, Deerclops etc. drop their new material (in the bag in Expert) and the moved weapons can be crafted.
- [ ] The Progression config: gates off removes the debuff; scaling at 0% gives vanilla bosses.
- [ ] A few seconds into a new world, the Rootwarden announcement appears. Later ones appear after King Slime, the evil boss, Hardmode, Plantera and Golem.
- [ ] The five pre-Hardmode structures exist (living wood stump, grey brick chapel, desert pyramid, burrow under spawn, mushroom house) and their chests hold the summon + materials. Tell me if one is missing, buried, floating or cut into something.
- [ ] Sealed Reliquaries (four on the surface, one on the sky island) can't be opened or mined before Hardmode, and turn into chests (with the chat line) when Hardmode starts.
- [ ] Area creatures drop the summon materials at a fair rate.

### Progression lines
- [ ] Each line boss drops its key (or the last boss its core), in Expert too.
- [ ] The next summon can't be crafted without the key in your inventory, and the key stays after crafting.
- [ ] The key's tooltip and the chat line after each boss tell you clearly where to go next.
- [ ] Line reward weapons feel worth the trip for their stage.
- [ ] Attunements: first use unlocks, next uses switch on/off; the perk shows on mod weapon tooltips and works with melee, projectiles and minions.

## How to report
For balance, compare against `docs/CLASS_GUIDE.md` (benchmarks and loadouts per stage) and use its run log template for bosses.

Anything works, but this shape is quickest for me to act on:

```
Item/boss: Gale Saber
What happened: the gust pushes enemies into me instead of away
Expected: pushed away
How often: every swing / sometimes / once
Feel (optional): too strong / too weak / boring / great
```

Crashes and errors: the tModLoader log is `Documents/My Games/Terraria/tModLoader/Logs/client.log`; the last ~50 lines are enough.

## Everywhere
- [ ] **Sword slashes** (34 swords, from Wickblade to The First Blade): the slash lines up with the blade in both directions and doesn't draw below it; right-click specials (Wickblade, Khopesh of Kings, Footnote, Wraith Reaver, Coronal Edge, Apotheosis) don't make one. **Check:** the sword's own on-hit effect still happens when the slash lands the hit (cracks, frost, footnotes, combos).
- [ ] **Beam attacks hit properly now** (Spectrum Katana, Seraph Longbow, Longitude, Unwritten Verdict, Sunspear, First Summoning, several accessories). They used to drop most hits; they may now feel a lot stronger.
- [ ] Every new item has a name, tooltip and sprite; nothing shows "Mods.NotOriginal..." text.
- [ ] Resonance tooltips turn gold when the partner is carried, and the perks fire.
- [ ] Owning a boss's trophy boosts its Expert accessory.
- [ ] Leaving a boss's arena enrages it (red tint, chat message); coming back calms it.
- [ ] Each boss's desperation attack triggers once, at 20%, and the fight continues afterwards.

## 1. First days (before King Slime)
**Boss: Rootwarden.** Beatable with wooden/copper gear but not trivial. Canopy Slam lands on the ground on uneven terrain.

**Gear to try**
- Melee: Pebblebreaker, Gale Saber. **Check:** Gale Saber's Tailwind isn't too strong this early.
- Ranged: Farshot Sling (Stone Pebbles), Acorn Slingshot (the bounce bonus is worth aiming for, not overpowered).
- Magic: Tinderwand, Glass Wand, Verdant Wand (+2 life shouldn't make Rootwarden trivial).
- Summon: Acorn Squirrel Staff, Dragonfly Staff.
- Accessories: Lucky Pebble, Feather Anklet, Static Coil, Bandolier, Mana Thimble, Hunter's Whistle, Mushroom Charm, Sandbag Belt, Firefly Locket, Heartbeat Drum, Granite Core, Cactus Shell, Gold Tooth, Marble Laurel, Rooted Sandals, Acorn Locket.
- **Check:** Feather Anklet glide (hold Up while falling) cancels fall damage; Granite Core's ambush crit after 5 s idle.

## 2. King Slime to the evil boss
**Bosses: Burrowmother, Gloomcap Sovereign (1–2 minutes with gold/platinum gear; spore clouds shouldn't fill the arena).** Fairy Ring gaps are wide enough, and the inner gap is on the far side.

**Gear to try**
- Tremor Cleaver, Burrow Bow, Loamcaller, Mole Whistle, Quake Boots (Loamhide).
- After King Slime: Slimesplitter, Gelshot Blaster. After the Eye: Tinkerer's Scattergun.
- Wishing Wand (stars circle you; right-click launches them), Mycelial Network (Glowcap).
- Swarmstring (bees), Apiary Staff (after Queen Bee).
- **Check:** Burrow Bow arrows that hit the floor come up under an enemy; Tremor Cleaver tremors follow slopes and steps.
- Glowcap Mace: batting caps feels intentional, not lucky. Spore Wand and Spore Mortar: right-click fires nothing extra.

## 3. Evil boss to Skeletron
**Bosses: Mirage Matriarch (the shadow is the only tell; is the second Mirage Beams volley too dense?), The Lanternkeeper.**

**Gear to try**
- Cratermaker (right-click midair dives; **Check:** no fall damage and the crater fires on landing), Waxwick Dirk, Candlelight Pistol, Candlelight Codex (hold), Siphon Rod (hold), Heatshimmer Tome, Candle Sentry Staff, Meteor Shard Staff.
- After Deerclops: Frostbite Blowgun (uses seeds), Leather Lash.
- Accessories: Wisp Ward (eats one enemy shot every 10 s), Mirage Cloak.
- **Check:** holding Candlelight Codex and Siphon Rod drains mana at a sensible rate and stops cleanly when you let go or switch items.

## 4. Skeletron to Wall of Flesh
**Bosses: Cinderbell (can you outrun Chime Cross?), Verdant Colossus.**

**Gear to try**
- Melee: Ossuary Pike, Brimstone Disc (returns; erupts on its 5th hit), Bramblespin (yoyo), Barkbiter.
- Ranged: Magma Repeater, Bellows Cannon (right-click pumps), Briarlash Crossbow (pin against walls).
- Magic: Necromancer's Primer, Brimfire Censer, Carillon Staff (new bells ring the old ones).
- Summon: Bellrope Whip, Skull Lantern Staff, Magma Wisp Staff.
- Accessories: Bone Dice, Obsidian Heart, Ember Pouch, Briar Mantle.
- Bellmouth's point-blank range; Thornpike's tipper triggers at the end of the thrust, not up close.

## 5. Early Hardmode
**Bosses: Cantor of the Deep (paired rings need a dodge window), Ser Mirrin (stance follows your weapon class; hitting Guard triggers a Counter), Refractor (Prism Cage is fair to stay inside).** Echo Chorus always has a safe pocket.

**Gear to try**
- Undertow, Coral Halberd, Nightjar Rifle (night), Riptide Speargun (**Check:** reeling light enemies vs being pulled to bosses), Twilight Duality (opposite orbs fuse), Abyssal Conch, Geomancer's Prism, Silkspinner Staff, Chainmail Whip.
- Accessories: Crystal Heart Locket, Pixie Charm, Venom Gland, Titan Grip, Tidepool Charm, Duelist's Sash, Challenge Gauntlet, Spectrum Lens.

## 6. After the mechanical bosses
**Bosses: Tick & Tock (loot only after both die; the survivor speeds up), Rimeheart (Frost Beams escapable in phase 2; Absolute Zero not too much).**

**Gear to try**
- Clockhand Blade (tick then tock), Penitent Blade (judgment blade falls 2 s later), Glacier Maul (freeze, then shatter), Gatling Crank (**Check:** is the overheat too punishing?), Pocketwatch Revolver (shots on the tick crit), Avalanche Launcher, Seraph Longbow, Fairy Ring Staff, Repeating Hymn, Blizzard Codex (hold), Unicorn Foal Staff, Pendulum Sentry Staff, Snowman Sentry Staff.
- Accessories: Retaliation Spring, Arcane Prism, Frost Core Pendant, Phoenix Plume (fire trail while flying), Gearbox, Echo Charm, Tuning Peg, Permafrost Band, Snowglobe.

## 7. After Plantera
**Bosses: The Archivist (Margin Notes: crossing through burst cells is an escape; desperation line appears once), Heartbloom (shield drops once all pods are dead).**

**Gear to try**
- Mossheart Claymore, Footnote (right-click cites), Thornbloom Scythe (hold to spin), Overgrowth Shotgun, Marginalia Crossbow, Nectar Sprayer (puddles heal), Mycelial Sniper, Photosynthesis Tome (light level), Erasure (hold), Flytrap Staff, Thornbloom Lash.
- After Duke Fishron: Riptide Trident (its surge shouldn't carry you into lava or off ledges too easily), Leviathan Harpoon, Anglerfish Staff.
- After the Empress: Spectrum Katana (all three colours on one enemy), Refraction Longbow (right-click prism), Spectral Lattice, Prism Familiar Staff.
- Accessories: Sunleaf Bloom, Turtle Shell Pendant, Ectoplasm Veil, Beetle Carapace, Index Card, Errant Quill, Pollinator's Wreath, Thorny Corsage.
- **Check:** Erasure's defense shred (up to 30) isn't too strong on bosses.

## 8. After Golem
**Bosses: The Dune Sovereign, Starfall Herald (Starfall column gaps wide enough).**

**Gear to try**
- Sunspear (day ray, night shards), Lihzahrd Crusher, Sandstorm Rifle, Sun Disc Scepter (hold to grow, release to drop), Sphinx Sentry Staff.
- Accessories: Scarab Brooch, Sand Timer, Comet Tail, Plume Quill.

## 9. Lunatic Cultist to Moon Lord
**Bosses: Penumbra (safe circles protect you in the dark half), The Cartographer.**

**Gear to try**
- After the Cultist: Wraith Reaver (right-click releases souls), Spectral Arbalest, Séance Tome, Haunted Lantern Staff.
- Eclipse Rend (gold and violet slashes alternate), Moth Lantern Tome, Duskwing Staff, Penumbral Shroud.
- Longitude (four points join into beams), Cartographer's Quill (**fixed:** hold to draw, release to burn; it should now hurt everything along the line), Surveyor Sentry Staff, Meridian Line.

## 10. After Moon Lord
**Bosses: Mimesis (Probe Barrage readable in the reflection phase), The Original (phase-two pairs: watch Prism Cage + Ink Lines, Fairy Ring + Prism Cage, Constellation + Mirage Beams), The Unwritten (Abandon phase with shades, then Last Prayer).**

**Gear to try**
- Coronal Edge (heat; right-click vents), Vortex Cascade, Nebula Cradle, Constellation Staff, Lunar Compass, Fragment Prism.
- Looking Glass (Mimesis), Primordial Ember and Prime Seed Staff (The Original).
- **The Original's reworked weapons:**
  - [ ] The First Blade: rainbow slash plus 2–5 extra attacks per swing.
  - [ ] Primordial Bow: 3–5 arrows per shot; hits call arrows from the sky. **Check:** damage after the change (190 → 150).
  - [ ] Codex of Firsts: spectral tomes and staves appear, cast twice, then fling themselves and burst. **Check:** screen clutter and damage.
  - [ ] First Summoning: a small Original fighting with the boss's attacks (two minion slots). **Check:** strength, clutter, and that it waits beside you with no enemies around.
- Post-Unwritten: Unwritten Verdict ("Thou", "Shalt", "Not"), Amen, Godspark Locket.

## Older notes worth a look on the way
- Riposte: right-click parry negates a hit and the next hit triples; is the 1 s cooldown right?
- Wickblade and Khopesh of Kings: orbiting projectiles vanish when you switch weapons.
- Pebble Shotsling and Sunbarge Bow: holding charges; one arrow per shot.
- Umbra Edge: eclipses happen often enough in normal use. Meridian: alternating swings still form star nodes.
- Corona Rifle overheat timing. Jackal Fangs and Shambler's Club: lodged projectiles follow the enemy.
- Wisp Lantern and Sunstaff: swapping items mid-hold leaves nothing stuck.
- Book of the Dead mummies rise only from kills; Canopic Staff fills from kills near a jar.
- Mirage Khopesh's triple crescent triggers while running and dashing, not walking. Dune Tome tornado vs crowds.
- Deferred Hourglass can kill you when the debt comes due (intended). Encore Potion doesn't stack with other revives.
- Execution Scroll with big weapons shouldn't feel automatic. Bouncecap stomps deal you no contact damage.
- Mimesis (220,000 HP, 80 defense): check fight length in Expert.
