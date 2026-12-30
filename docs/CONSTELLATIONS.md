# Constellations (v0.37.0)

Every 5-star elemental weapon has six constellations. Each one is on while its partner item is in your inventory, worn, or in an open Void Bag. They work on their own, in any order, and the partner can be any weapon or accessory: it doesn't have to be used.

C3 is always "the skill deals 25% more damage" and C5 "the burst deals 25% more damage". In the game, a weapon's tooltip shows its six partners; hold Left Shift for what they do.

The list lives in `Common/Elements/ConstellationLinks.cs`, one line per weapon, and can be edited there without touching anything else.

## Mendfrost (Ice sword)

| | Partner | Effect |
|---|---|---|
| C1 | Ice Blade | Hits on marked enemies take 1s off the skill, once every 0.5s |
| C2 | Band of Regeneration | +20% normal and charged damage to enemies with Ice on them |
| C3 | Hoarfrost Band | skill +25% |
| C4 | Hand Warmer | The frost sprite heals twice as often |
| C5 | Frozen Tear | burst +25% |
| C6 | Permafrost Brooch | Once every 3 minutes, a killing blow leaves you with half your life |

## Popcracker Primer (Fire tome)

| | Partner | Effect |
|---|---|---|
| C1 | Sunfury | Normal and charged hits have a 25% chance to throw another cracker at the enemy for 60% |
| C2 | Ember Pouch | Skill hits halve the enemy's defense for 4s |
| C3 | Magma Stone | skill +25% |
| C4 | Imp's Matchbox | The cracker storm ends with a blast for 350% |
| C5 | Primordial Ember | burst +25% |
| C6 | Supernova Seed | +15% Fire damage and faster mana regeneration during the storm |

## Westwind Oath (Wind sword)

| | Partner | Effect |
|---|---|---|
| C1 | Sparrow Feather | The skill held with Down deals 40% more and draws from further |
| C2 | Cloud In A Bottle | The skill gives +15% movement and attack speed for 12s |
| C3 | Zephyr Charm | skill +25% |
| C4 | Paladin's Shield | Enemies in the field take 25% more Wind damage |
| C5 | Hurricane Plume | burst +25% |
| C6 | Aegis of Final Dawn | The field's protection is x0.65 damage taken, and stays 10s after you leave it |

## Violet Decree (Lightning sword)

| | Partner | Effect |
|---|---|---|
| C1 | Static Coil | Blinking also deals 70% where you left from |
| C2 | Magic Mirror | Hits on enemies with Lightning on them have a 30% chance to restore 6 mana |
| C3 | Muramasa | skill +25% |
| C4 | Livewire Bracelet | +20% damage for 10s after a reaction with Lightning |
| C5 | Tesla Heart | burst +25% |
| C6 | Vortex Static Crown | Each charged attack, skill and burst gives +8% Lightning damage for 8s, up to 4 times |

## Dawnwing (Fire greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Volcano | The damage bonus to enemies above half life is 30% instead of 15% |
| C2 | Magma Stone | Getting hit gives +10% damage and +5% attack speed for 10s, up to 3 times |
| C3 | Warrior Emblem | skill +25% |
| C4 | Phoenix Plume | A slash within 2s of the last one deals 40% more |
| C5 | Ember of Gods | burst +25% |
| C6 | Solar Reprisal Pendant | The attacks after a slash are 70% stronger instead of 30%, and faster |

## Chalkbloom (Stone sword)

| | Partner | Effect |
|---|---|---|
| C1 | Amber Brooch | Hits while the flower is out take 0.3s off the burst, once every second |
| C2 | Granite Core | While the flower is out, hits make the next burst 30% stronger, once every second, up to +120% |
| C3 | Flower Boots | skill +25% |
| C4 | Tungsten Bulwark | Plunges deal 60% more while the flower is out |
| C5 | Paladin's Shield | burst +25% |
| C6 | Genesis | +17% damage while you have a shield and the flower is out |

## Hymn of Breezes (Wind bow)

| | Partner | Effect |
|---|---|---|
| C1 | Bee's Knees | Charged arrows come with 2 more for 70% |
| C2 | Fairy Wings | The skill makes enemies take 25% more Wind damage for 10s |
| C3 | Feather Anklet | skill +25% |
| C4 | Daedalus Stormbow | A Swirl gives +25% Wind damage for 10s |
| C5 | Wind-up Mouse Key | burst +25% |
| C6 | Herald's Feather | The great wind makes enemies take 25% more damage of the element it took on, or Wind |

## Tidereader's Almanac (Water tome)

| | Partner | Effect |
|---|---|---|
| C1 | Water Bolt | Omens last 9s instead of 6s |
| C2 | Band of Starpower | Normal hits have a 20% chance to call a wave for 150% on the enemy |
| C3 | Sapphire Pendant | skill +25% |
| C4 | Celestial Magnet | +20% critical strike chance against enemies with an omen |
| C5 | Lunar Compass | burst +25% |
| C6 | Moonblight Eye | For 8s after the skill, charged attacks deal 120% more |

## Midsummer Flare (Fire bow)

| | Partner | Effect |
|---|---|---|
| C1 | Hellwing Bow | The burst's mark lasts 15s, and killing the enemy with it gives +20% damage for 20s |
| C2 | Flare Gun | Critical hits with Fire give +25% Fire damage for 6s |
| C3 | Flint Box | skill +25% |
| C4 | Magic Quiver | Each burst of the mark takes 1.2s off the skill |
| C5 | Solar Fever Heart | burst +25% |
| C6 | Ember of Gods | During the skill, arrows have a 50% chance to send a homing spark for 60% |

## Wandering Maple (Wind sword)

| | Partner | Effect |
|---|---|---|
| C1 | Katana | The burst readies the skill, and the skill's cooldown is 10% shorter |
| C2 | Cloud In A Bottle | +100 Mastery while the autumn wind blows |
| C3 | Gale Saber | skill +25% |
| C4 | Cherry Blossom Fan | The skill restores 40 mana |
| C5 | Sunleaf Bloom | burst +25% |
| C6 | Petalstorm | For 6s after skill or burst, attacks are Wind and deal +0.15% damage for each Mastery |

## Two-Faced Tide (Water bow)

| | Partner | Effect |
|---|---|---|
| C1 | Trident | Changing back to the bow counts the time spent for 40% less |
| C2 | Siren's Call | Killing an enemy with a Riptide restores 20 mana and takes 1s off the burst |
| C3 | Daedalus Stormbow | skill +25% |
| C4 | Neptune's Shell | Riptides burst by themselves for 60% every 4s near you |
| C5 | Riptide Trident | burst +25% |
| C6 | Leviathan Scute | The burst with the blades readies the skill at once when you change back |

## Bedrock Contract (Stone spear)

| | Partner | Effect |
|---|---|---|
| C1 | Obsidian Shield | 2 pillars can stand at once |
| C2 | Mountain King's Belt | The burst also gives the shield |
| C3 | Cobalt Shield | skill +25% |
| C4 | Bedrock Boots | The mountain hits 20% wider and turns enemies to stone for 6s |
| C5 | Paladin's Shield | burst +25% |
| C6 | Heart of the World Turtle | 40% of what your shield takes heals you, up to 8% max life each time |

## Winter's Grudge (Ice greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Iron Knuckle | Spending Grudges gives +30% plain damage for 12s |
| C2 | Frostbrand | The skill with Down has the same cooldown as without |
| C3 | Frozen Turtle Shell | skill +25% |
| C4 | Rimecleaver | The blade of light deals 25% more to enemies below half life |
| C5 | Glacier Maul | burst +25% |
| C6 | Frozen Heart | The blade starts with 5 hits stored, and hits have a 50% chance to count twice |

## Nightbane Vigil (Wind spear)

| | Partner | Effect |
|---|---|---|
| C1 | Dark Lance | The skill has a 4th charge |
| C2 | Phantom Shroud | Without the mask, skill hits take 1s off the burst, once every 0.5s |
| C3 | Ectoplasm Veil | skill +25% |
| C4 | Master Ninja Gear | Below half life: +50% defense |
| C5 | Mothwing Scythe | burst +25% |
| C6 | Umbra Edge | With the mask on, a plunge that hits 2 or more enemies gives back a skill charge |

## First Snow (Ice sword)

| | Partner | Effect |
|---|---|---|
| C1 | Ice Sickle | Ice hits of normal and charged attacks have a 50% chance to take 0.3s off the skill |
| C2 | Icicle Pin | 2 smaller storms go with the burst, each dealing 25% of its damage |
| C3 | Blizzard in a Bottle | skill +25% |
| C4 | North Pole | Enemies in the storm keep half their defense lost for 6s |
| C5 | Absolute Zero Orb | burst +25% |
| C6 | Mirrorbreaker | Every 10s, the next charged attack deals 300% more |

## The Last Usher (Fire spear)

| | Partner | Effect |
|---|---|---|
| C1 | Soul Lantern | The skill costs 15% of your life instead of 30% |
| C2 | Charm of Myths | Blood Blossoms deal 60% more, and the burst plants them too |
| C3 | Phoenix Plume | skill +25% |
| C4 | Putrid Scent | Killing an enemy with a Blood Blossom gives +15% critical strike chance for 15s |
| C5 | Black Death Lantern | burst +25% |
| C6 | Heart of the World Turtle | Once every 2 minutes, a killing blow leaves you at a quarter of your life, with +50% critical strike chance for 10s |

## Frostlotus (Ice bow)

| | Partner | Effect |
|---|---|---|
| C1 | Ice Bow | Charged hits make enemies take 25% more Ice damage for 6s and restore 6 mana |
| C2 | Frozen Turtle Shell | The skill has a 3rd charge |
| C3 | Fractal Snowflake | skill +25% |
| C4 | Magic Quiver | Under the pearl, all your damage is 20% higher |
| C5 | Stardust Frostbite Fang | burst +25% |
| C6 | Firstlight | For 30s after the skill, your next charged attack is as quick as a normal one |

## Scraphunter's Bow (Ice bow)

| | Partner | Effect |
|---|---|---|
| C1 | Snowball Cannon | The bomb throws 7 small ones |
| C2 | Keen Lens | Frozen hands last 12s |
| C3 | Deep Winter Vial | skill +25% |
| C4 | Ice Bow | The burst gives 2 Coils |
| C5 | Frostbore Rifle | burst +25% |
| C6 | Permafrost Band | Arrows pierce 2 more enemies while your hands are frozen |

## Moonjelly Grimoire (Water tome)

| | Partner | Effect |
|---|---|---|
| C1 | Band of Regeneration | In the gown, every 3rd attack sends 2 more fish |
| C2 | Jellyfish Necklace | The moon jelly heals 60% more and attacks twice as much below half life |
| C3 | Siren's Lullaby | skill +25% |
| C4 | Tidepool Charm | In the gown: +15% attack speed, and healing hits restore 6 mana |
| C5 | Siren's Heart | burst +25% |
| C6 | Charm of Myths | In the gown, above 80% life: +30% Water damage |

## Thicket Warden (Grass bow)

| | Partner | Effect |
|---|---|---|
| C1 | Barkbow | +15% critical strike chance for charged arrows |
| C2 | Nature's Gift | +20% Grass damage while enemies are in the flowers |
| C3 | Pollinator's Wreath | skill +25% |
| C4 | Spore Sac | The burst gives +120 Mastery for 8s |
| C5 | Bloom Seed | burst +25% |
| C6 | Venomous Heartroot | Charged attacks are 25% faster and open into a 5th bud dealing 100% |

## White Viper Pharmacopeia (Grass tome)

| | Partner | Effect |
|---|---|---|
| C1 | Bezoar | The skill has a second charge |
| C2 | Nature's Gift | While the viper is out, hits of any elemental weapon make it strike for 150% and heal 1.5% max life, once every 4s |
| C3 | Snake Tooth | skill +25% |
| C4 | Antidote Vial | The burst gives +80 Mastery for 15s |
| C5 | Venom Gland | burst +25% |
| C6 | Philosopher's Poison Vial | The burst's vines deal 150%, and the viper's bites give a small shield |

## Bubbling Dosage (Water bow)

| | Partner | Effect |
|---|---|---|
| C1 | Leaky Vial | The bubble bounces 8 times |
| C2 | Honeyed Heart | The skill gives a shield of 15% max life, and enemies hit by skill or burst take 25% more Water damage for 8s |
| C3 | Tidepool Charm | skill +25% |
| C4 | Undertow | The stream lasts 1.5s longer |
| C5 | Bubble Prison | burst +25% |
| C6 | Bubble Gun | For 15s after the bubble heals you, the stream has +20% critical strike chance and +50% critical damage |

## Ember Lioness (Fire greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Feral Claws | Skill and burst deal +1% damage for every 20 max life |
| C2 | Obsidian Skull | The coals last 6s longer and flare for 120% |
| C3 | Pyromancer's Kit | skill +25% |
| C4 | Cross Necklace | Fists heal 1.2% max life, once every 0.2s |
| C5 | Fire Gauntlet | burst +25% |
| C6 | Solar Reprisal Pendant | Burst: +10% critical strike chance. Critical hits make it 0.5s longer and add 15% critical damage, up to 4 times |

## Oni's Cudgel (Stone greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Boar Tusk Collar | The burst gives 2 Strength at once and 3 more soon after |
| C2 | Power Glove | The burst takes 5s off the skill and restores 40 mana |
| C3 | Berserker's Skull | skill +25% |
| C4 | Warlord's Standard Badge | When the rage ends: +20% damage for 10s, with any weapon |
| C5 | Mechanical Glove | burst +25% |
| C6 | Colossus Treads | Charged blows have +50% critical damage and a 50% chance to use no Strength |

## Severed Crane (Ice spear)

| | Partner | Effect |
|---|---|---|
| C1 | Hand Warmer | The skill has a second charge |
| C2 | Sparrow Feather | The burst lasts 6s longer and gives +30% Ice damage instead of 15% |
| C3 | Frozen Turtle Shell | skill +25% |
| C4 | Glacial Core | Each Quill used makes the next skill 5% stronger, up to +100% |
| C5 | Permafrost Band | burst +25% |
| C6 | Absolute Zero Orb | Normal and charged hits don't use up Quills |

## Foxfire Folio (Lightning tome)

| | Partner | Effect |
|---|---|---|
| C1 | Topaz Pendant | Each shrine used by the burst restores 40 mana |
| C2 | Mana Flower | Shrines strike 30% harder and reach 42 tiles |
| C3 | Ion Storm Pendant | skill +25% |
| C4 | Nimbus Rod | Shrine strikes give +20% Lightning damage for 5s |
| C5 | Conductor's Baton Pin | burst +25% |
| C6 | Stormcaller's Drum | Shrine strikes ignore 60% of defense |

## Lotus Dancer (Water sword)

| | Partner | Effect |
|---|---|---|
| C1 | Flower Boots | The moon deals 65% more, and the wheel lasts 6s longer |
| C2 | Jellyfish Necklace | Water hits make enemies take 25% more Water damage for 10s |
| C3 | Abyssal Conch | skill +25% |
| C4 | Dancing Skull | After a dance, the burst deals 50% more for 8s |
| C5 | Bloomheart Staff | burst +25% |
| C6 | Nebula Contagion Flower | +1% critical strike chance and +2% critical damage for every 25 max life, up to +25% and +50% |

## Cold Iron Knuckles (Ice fists)

| | Partner | Effect |
|---|---|---|
| C1 | Feral Claws | In the fury, every 5th punch also readies the healing blow, which deals 150% more and makes the fury 3s longer |
| C2 | Iron Knuckle | The burst deals 30% more for each stack of the fury |
| C3 | Shackle | skill +25% |
| C4 | Power Glove | The healing blow heals 35% max life and gives +20% attack speed for 4s |
| C5 | Berserker's Glove | burst +25% |
| C6 | Frostbite Spurs | Charged blows have +60% critical damage, and the healing one throws an icicle for 80% of its damage |

## Jackal's Verdict (Lightning spear)

| | Partner | Effect |
|---|---|---|
| C1 | Mirage Khopesh | +20% attack speed for 10s after the burst or a verdict in the open eye |
| C2 | Ankh Charm | As the jackal, normal hits give +8% Lightning damage for 4s, up to 5 times |
| C3 | Jackal Fangs | skill +25% |
| C4 | Eye of the Golem | As the jackal, reactions with Lightning restore 8 mana |
| C5 | Vortex Retort Bell | burst +25% |
| C6 | Khopesh of Kings | The burst and each verdict in the open eye give 4 more bolts, thrown by your normal hits |

## Sleight of Flame (Fire bow)

| | Partner | Effect |
|---|---|---|
| C1 | Magic Dagger | 2 hats can be out. Every 15s a trick arrow leaves 2 and gives 2 Tricks |
| C2 | Gambler's Kit | +15% critical damage for every 2s with the bow in hand, up to +45% |
| C3 | Molten Fury | skill +25% |
| C4 | Juggler's Knives Belt | Charged hits make enemies take 25% more Fire damage for 6s |
| C5 | Sorcerer Emblem | burst +25% |
| C6 | Doppelganger | Trick arrows are followed by a homing spark for 90% that bursts for 60% |

## Raincourt Blade (Water sword)

| | Partner | Effect |
|---|---|---|
| C1 | Umbrella | Quick cuts deal 40% more to enemies below half life |
| C2 | Katana | Up to 5 Waves, and +20% damage with 3 or more |
| C3 | Tidebreaker | skill +25% |
| C4 | Nimbus Rod | The burst gives +15% attack speed for 15s |
| C5 | Spectrum Katana | burst +25% |
| C6 | Storm Jar | The first quick cut after the skill sends 2 great cuts for 220% each |

## Dreamseed Codex (Grass tome)

| | Partner | Effect |
|---|---|---|
| C1 | Nature's Gift | The dream lasts 5s longer |
| C2 | Seedling Pouch | Seeds that go off halve their enemy's defense for 3s |
| C3 | Leaf Blower | skill +25% |
| C4 | Bloom Sceptre | +100 Mastery while a seeded enemy is near, up to +160 with 4 |
| C5 | Codex of Every Curse | burst +25% |
| C6 | Polymath's Spark | After the burst, 6 normal or charged hits on seeded enemies deal 200% weapon damage + 0.4% per Mastery more |

## Drifter's Halo (Wind tome)

| | Partner | Effect |
|---|---|---|
| C1 | Lucky Horseshoe | +15% attack speed while floating |
| C2 | Fairy Wings | The burst deals 12% more for each second you floated, up to +100% |
| C3 | Herald's Feather | skill +25% |
| C4 | Celestial Magnet | You also take on one of the four elements at random |
| C5 | Zephyr Charm | burst +25% |
| C6 | Nebula Penance Skull | While floating, each blade is followed by another for 50% |

## Mirrored Syllogism (Grass sword)

| | Partner | Effect |
|---|---|---|
| C1 | Magic Mirror | Each flash of the mirrors takes 1.2s off the skill |
| C2 | Mirror of Reprisal | Each mirror you get gives +50 Mastery for 8s, up to +200 |
| C3 | Chlorophyte Claymore | skill +25% |
| C4 | Annotated Codex | The burst gives +60 Mastery for each mirror used and +20% Grass damage, for 15s |
| C5 | Looking Glass | burst +25% |
| C6 | Mirrorpike | The burst always gives 3 mirrors. A mirror too many gives +10% critical strike chance and +50% critical damage for 6s |

## Vinehook Cleaver (Grass greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Ivy Whip | +60% critical damage for hunting shots and the cannon, and +30% movement speed for 6s after the hook |
| C2 | Hunter's Snare | The first cannon of a hunt deals 80% more within 8 tiles, and the skill makes enemies take 25% more Grass damage for 6s |
| C3 | Living Ecosystem | skill +25% |
| C4 | Chlorophyte Claymore | The burst and the mask's breath deal 70% more |
| C5 | Static Hook | burst +25% |
| C6 | Mossheart Claymore | The cannon jumps to another enemy for 300% |

## Loaded Dice (Water bow)

| | Partner | Effect |
|---|---|---|
| C1 | Magic Dagger | The skill has a second charge |
| C2 | Bone Dice | The dice throw 4 shots |
| C3 | Gambler's Kit | skill +25% |
| C4 | Putrid Scent | Each enemy marked by a sprint gives +10% Water damage for 25s, up to +40% |
| C5 | Marksman's Ghost Eye | burst +25% |
| C6 | Orrery Orb | After the burst, your next 5 normal arrows are instant shots that deal 50% more |

## Rosethorn Parasol (Stone greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Umbrella | Each Shell fired takes 1s off the burst, up to 3s |
| C2 | Shotgun | Each Shell gives the shot +10% critical strike chance, up to +30%, and the first hit calls a cannon shot |
| C3 | Ruby Brooch | skill +25% |
| C4 | Tactical Shotgun | Burst hits make enemies take 25% more Stone damage for 8s |
| C5 | Thorny Corsage | burst +25% |
| C6 | Genesis | Shells beyond 3 give the shot +35% critical damage each, and come back to you |

## Cloudcrane Fan (Wind tome)

| | Partner | Effect |
|---|---|---|
| C1 | Cloud In A Bottle | The skill has a second charge |
| C2 | Shiny Red Balloon | +20% damage for 15s after a leap, and the crane's part deals 260% |
| C3 | Comet Stompers | skill +25% |
| C4 | Gravity Globe | Landing after leaps heals 3% max life for each (CD: 5s) |
| C5 | Sunbloom Corsage | burst +25% |
| C6 | Starfire Plume | +20% critical damage for a plunge per leap, and for 16s after the burst, 8 skills don't go on cooldown |

## Perfumer's Lamp (Grass spear)

| | Partner | Effect |
|---|---|---|
| C1 | Flower of Fire | The lamp deals 20% more and gathers scents every 1.25s |
| C2 | Plague Censer | What the lamp hits takes 25% more Grass damage for 10s |
| C3 | Hel-Fire | skill +25% |
| C4 | Pollen Sachet | The rain lasts 2s longer and falls 50% faster |
| C5 | Cursed Flame Censer | burst +25% |
| C6 | Solar Fever Heart | For 5s after skill or burst (CD: 12s), attacks are Grass, deal 100% more and give the lamp up to 4 scents |

## Sharkwake Almanac (Water tome)

| | Partner | Effect |
|---|---|---|
| C1 | Shark Tooth Necklace | The first great bite of a ride deals 250% more weapon damage |
| C2 | Water Walking Boots | A ride starts with 2 Momentum |
| C3 | Abyssal Conch | skill +25% |
| C4 | Flipper | The burst deals 75% more, and great bites restore 40 mana |
| C5 | Razorblade Typhoon | burst +25% |
| C6 | Leviathan Harpoon | Every great bite deals the 250% more |

## Silken Shears (Stone sword)

| | Partner | Effect |
|---|---|---|
| C1 | Clothier Voodoo Doll | The dolls cut 50% wider, and there are always two |
| C2 | Granite Core | For 9s after the burst, a third doll cuts for 187% every 3s |
| C3 | Weeping Angel Doll | skill +25% |
| C4 | Marionette Ossuary | For 8s after the skill, 3 of your hits call a cut for 187% |
| C5 | Puppeteer's Strings | burst +25% |
| C6 | Matriarch's Veil | Normal hits add 150% of your defense, and the skill's cooldown is 5s shorter |

## Nightwatch Rapier (Lightning sword)

| | Partner | Effect |
|---|---|---|
| C1 | Phoenix Blaster | On watch, hits call a shade that cuts twice for 35%, once every 1.2s |
| C2 | Ember Rapier | Lightning reactions give +18% damage each instead of 10% |
| C3 | Riposte | skill +25% |
| C4 | Vampire Knives | The burst deals up to 100% more, depending on your Bond |
| C5 | Duelist's Sash | burst +25% |
| C6 | Vortex Retort Bell | For 12s after going on watch: +10% critical strike chance and +50% critical damage. On watch you take 25% less damage |

## Thunder's Repose (Lightning spear)

| | Partner | Effect |
|---|---|---|
| C1 | Static Coil | The eye gives twice as much Resolve |
| C2 | Thunderhead Launcher | Burst damage ignores 60% of defense |
| C3 | Avenger Emblem | skill +25% |
| C4 | Influx Waver | When the stillness ends: +25% damage for 10s, with any weapon |
| C5 | Stormcaller's Drum | burst +25% |
| C6 | Stardust Bastion Key | In the stillness, hits take 0.5s off the bursts of your other elemental weapons, up to 5s |

## Encore of Tears (Water sword)

| | Partner | Effect |
|---|---|---|
| C1 | Mana Thimble | The stage starts at +15% damage and can reach +60% |
| C2 | Cracked Bell | The stage counts changes of your life more than twice as much |
| C3 | Star Veil | skill +25% |
| C4 | Charm of Myths | Masks restore 20 mana, once every 4s |
| C5 | Choir of the Void Bell | burst +25% |
| C6 | Looking Glass | For 10s after the skill, attacks are Water, deal 60% more and heal 2.5% max life, once a second |

## Sovereign Tidecall (Water tome)

| | Partner | Effect |
|---|---|---|
| C1 | Neptune's Shell | You always have 1 Heirloom |
| C2 | Brimming Chalice | Each Heirloom gives the stream +14% critical damage |
| C3 | Siren's Heart | skill +25% |
| C4 | Abyssal Conch | Healing leaves a drop, once every 4s |
| C5 | Razorblade Typhoon | burst +25% |
| C6 | Amen | Drops picked up during a stream make it longer, and it sends 2 more currents for 90% every 1.5s |

## Crimson Debt (Fire spear)

| | Partner | Effect |
|---|---|---|
| C1 | Blood Oath Collar | Normal hits deal up to +180% with a Bond instead of 120% |
| C2 | Sanguine Staff | Debts are due at once, and collecting one lets loose a blast for 400% within 9 tiles (CD: 10s) |
| C3 | Sanguine Reliquary | skill +25% |
| C4 | Reaper's Ledger | Collecting takes 3s off the burst and restores 60 mana (CD: 10s) |
| C5 | Death Sickle | burst +25% |
| C6 | Apotheosis | The burst deals 400% more weapon damage per full Bond, and for 20s after the skill: +10% critical strike chance and +60% critical damage |

## Forgebeat Blade (Stone sword)

| | Partner | Effect |
|---|---|---|
| C1 | Rhythm Blade | The skates last 13s, and nothing knocks you back on them |
| C2 | Hermes Boots | While the record plays, all your damage is 15% higher |
| C3 | Tolling Charm | skill +25% |
| C4 | Beetle Carapace | After the skill, this weapon's next 6 hits within 15s add 65% of your defense |
| C5 | Stormcaller's Drum | burst +25% |
| C6 | Heart of the World Turtle | On skates, hits add 160% of your defense and heal 2% max life, once every 1.5s |

## Highrider's Bow (Wind bow)

| | Partner | Effect |
|---|---|---|
| C1 | Sparrow Feather | 5 of the 6 shells take the element instead of 3 |
| C2 | Cloud In A Bottle | The first shell with an element bursts for 120% within 4 tiles |
| C3 | Phoenix Blaster | skill +25% |
| C4 | Fairy Wings | The burst restores 40 mana and ends with a blast of that element for 160% |
| C5 | Starfire Plume | burst +25% |
| C6 | Vortex Retort Bell | Emptying the drum gives +40% critical damage for 3s |

## Noonfall Greatsword (Fire greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Volcano | Spirit builds 25% faster, and hits deal 15% more while it is full |
| C2 | Magma Stone | Enemies in the ring lose half their defense |
| C3 | Sun Disk Amulet | skill +25% |
| C4 | Warrior Emblem | The burst gives +20% damage for 10s, with any weapon |
| C5 | Phoenix Plume | burst +25% |
| C6 | Doll of the Burning Sun | Every 3rd turn of the ring also crashes into an enemy for 200% within 5 tiles |

## Obsidian Psalter (Ice tome)

| | Partner | Effect |
|---|---|---|
| C1 | Snowglobe | The owl brings 10 glass blades: each hit of yours uses one for 50% |
| C2 | Band of Starpower | +80 Mastery while the owl is out |
| C3 | Hoarfrost Pin | skill +25% |
| C4 | Rimecleaver | The owl drops a skull of ice for 180% within 6 tiles every 5s |
| C5 | Absolute Zero Orb | burst +25% |
| C6 | Frostfire Twin Orbs | +25% Fire and Water damage while the owl is out |

## Drowsy Pillow Book (Wind tome)

| | Partner | Effect |
|---|---|---|
| C1 | Cloud In A Bottle | While drifting, a Swirl also hits for 140% within 4 tiles, once every 3s |
| C2 | Mana Flower | While drifting: +0.1% Fire, Water, Ice and Lightning damage for each Mastery, up to +30% |
| C3 | Wisp Lantern | skill +25% |
| C4 | Honey Comb | Sweets that heal also burst, and all of them restore 10 mana |
| C5 | Zephyr Charm | burst +25% |
| C6 | Stormglass Globe | While drifting, Swirl deals another 50% more |

## Bullrush Gauntlets (Lightning gauntlets)

| | Partner | Effect |
|---|---|---|
| C1 | Feral Claws | A plunge that hits gives the next one within 5s +80% |
| C2 | Static Coil | With Passion, nothing knocks you back and plunges restore 25 mana |
| C3 | Cobalt Shield | skill +25% |
| C4 | Power Glove | A burst with Passion deals 40% more. Without it, the next plunge within 15s deals 180% more |
| C5 | Thunderhead Scutum | burst +25% |
| C6 | Fire Gauntlet | Plunges and burst have +10% critical strike chance and +60% critical damage |

## Frosted Chef's Skewer (Ice spear)

| | Partner | Effect |
|---|---|---|
| C1 | Shiverthorn | For 15s after skill or burst, its Ice hits have +45% critical damage |
| C2 | Ice Sickle | The kitchen brings 5 cold plates: Ice hits of any weapon use one for 70% |
| C3 | Honeyed Heart | skill +25% |
| C4 | Philosopher's Stone | The burst heals 20% over 15s and restores 40 mana |
| C5 | Fractal Snowflake | burst +25% |
| C6 | Stardust Frostbite Fang | The kitchen answers 6 of your hits with a special dish for 120%, once every 0.5s |

## Voidfin Longsword (Ice sword)

| | Partner | Effect |
|---|---|---|
| C1 | Shark Tooth Necklace | Each Rift taken in sends a homing blade for 130% |
| C2 | Frostbrand | The burst deals 80% more weapon damage and gives +20% damage for 12s |
| C3 | Voidgem Ring | skill +25% |
| C4 | Ectoplasm Veil | Rifts give +18% normal damage each instead of 12% |
| C5 | Collapsar | burst +25% |
| C6 | Event Horizon | During the skill, the 3rd and 5th cut use up a Rift for 3 waves of 55% |

## Housekeeper's Storm Pole (Lightning spear)

| | Partner | Effect |
|---|---|---|
| C1 | Clay Drone Core | Moonlit reactions deal 30% more while the helper is out |
| C2 | Stormward Bell | The burst also gives a shield of 12% max life, and strikes again after 1s for 160% |
| C3 | Bronze Drone Core | skill +25% |
| C4 | Celestial Magnet | Moonlit reactions restore 20 mana, once every 4s |
| C5 | Crystal Drone Core | burst +25% |
| C6 | Vortex Static Crown | While the helper is out, moonlit reactions call lightning for 110% within 5 tiles, once every 3.5s |

## Moonhorn Hymnal (Grass tome)

| | Partner | Effect |
|---|---|---|
| C1 | Nature's Gift | Moonlit reactions heal 2.5% max life, once every 2s |
| C2 | Band of Regeneration | The hymn gives 100% instead of 60%, and moonlit reactions deal 30% more while it lasts |
| C3 | Seedling Pouch | skill +25% |
| C4 | Lunar Compass | The holy ground restores 15 mana every 5s |
| C5 | Bloomheart Staff | burst +25% |
| C6 | Nebula Contagion Flower | The holy ground strikes 8 more times for 80%, each adding 2 reactions to the hymn. Normal hits also use it up, for 70% within 3 tiles |

## Lampkeeper's Halberd (Lightning spear)

| | Partner | Effect |
|---|---|---|
| C1 | Copper Headlamp | The rain of spears has a cooldown of 3.5s |
| C2 | Glowworm Lantern | After the rain, the next normal hit strikes for 80% more, and enemies take 25% more Lightning damage for 7s |
| C3 | Grave Lantern | skill +25% |
| C4 | Dark Lance | +12% damage and +50 Mastery while you hold it |
| C5 | Watchman's Lantern | burst +25% |
| C6 | Tesla Heart | Moonlit reactions deal 35% more while you hold it, and the burst 20% more |

## Serpent's Wager (Grass tome)

| | Partner | Effect |
|---|---|---|
| C1 | Snake Tooth | Blasts and phantom deal 35% more |
| C2 | Bone Dice | Up to 5 Veils, for 14s, with +120 Mastery at 5. The skill gives 2 |
| C3 | Flower Boots | skill +25% |
| C4 | Gambler's Kit | In the dance, Dew comes every 3s, and enemies within 14 tiles take 25% more Grass damage |
| C5 | Two-Headed Snake Ring | burst +25% |
| C6 | Shade Whip | Another phantom for 150% within 7 tiles, and moonlit reactions deal 20% more while you hold it |

## Twin Wyrm Vow (Fire sword)

| | Partner | Effect |
|---|---|---|
| C1 | Emberheart Doll | The dragon's hits deal another 30% weapon damage |
| C2 | Obsidian Rose | +30% Fire damage while the dragon is out |
| C3 | Twilight Duality | skill +25% |
| C4 | Destroyer Emblem | The burst and the dragon deal 25% more |
| C5 | Dragon's Signet | burst +25% |
| C6 | Solar Fever Heart | The burst and the dragon ignore half of enemy defense |

## Newmoon Lullaby (Water tome)

| | Partner | Effect |
|---|---|---|
| C1 | Crescent Earring | The skill makes the rings pull at once, and every pull restores 15 mana |
| C2 | Band of Starpower | Every 4th moonlit reaction is enough, and a pull gives +15% damage for 8s |
| C3 | Moonsilver Earring | skill +25% |
| C4 | Moon Charm | A pull deals 340% |
| C5 | Siren's Heart | burst +25% |
| C6 | Moon Unending | In the moonlight, moonlit reactions deal 90% more instead of 50% |

## White Steed Saber (Stone sword)

| | Partner | Effect |
|---|---|---|
| C1 | Marble Laurel | The skill starts with 100 Radiance and allows 5 charges. The first one lands 50% harder |
| C2 | Moon Charm | Charges and burst add 200% of your defense, and moonlit reactions deal 30% more during the skill |
| C3 | Pebblebreaker | skill +25% |
| C4 | Champion's Sash | After a charge, the next 4th cut strikes again for 220% |
| C5 | Moon Stone | burst +25% |
| C6 | Celestial Abacus | Hits give 15 Radiance. A charge uses all of it, and lands 1.5% harder for each above 60 |

## Northwind Twinblade (Wind greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Gale Saber | The first double cut of each storm deals 80% more |
| C2 | Tsunami in a Bottle | The double cut and the burst end with another cut of Wind for 160% |
| C3 | Twin Splitter | skill +25% |
| C4 | Ring of Sudden Weather | Swirl gives +20% Wind damage and +20% of the swirled element for 10s |
| C5 | Hurricane Plume | burst +25% |
| C6 | Pendant of the Four Winds | The double cut is ready every 4s, and each stack from Swirl gives +12% critical damage |

## Naturalist's Field Bow (Stone bow)

| | Partner | Effect |
|---|---|---|
| C1 | Amber Ring | The skill, and moonlit Crystallize, make the next 6 hits add 80% of your defense |
| C2 | Apprentice's Diary | The puppy has +50% critical damage |
| C3 | Sandstone Idol | skill +25% |
| C4 | Granite Core | +25% defense while the puppy is out |
| C5 | Magic Quiver | burst +25% |
| C6 | Atlas Fragment | The grown puppy lands for 650%, and moonlit reactions deal 25% more while it is out |

## Stairway of Embers (Fire tome)

| | Partner | Effect |
|---|---|---|
| C1 | Flower of Fire | The lamp answers 7 times, every 2s |
| C2 | Hearthstone Charm | The skill gives +26% damage. The burst and lamp make enemies take 25% more damage of their element for 5s |
| C3 | Cinder Lantern | skill +25% |
| C4 | Angel Wings | The lamp's answers deal 270% |
| C5 | Keeper's Wick | burst +25% |
| C6 | Halo of the Forsaken | While the lamp is out, all your hits ignore 20 defense |

## Engraver's Lance (Ice spear)

| | Partner | Effect |
|---|---|---|
| C1 | Rusty Needle | Will builds twice as fast |
| C2 | Ice Blade | After a masterpiece or the burst, the next hit within 4s strikes for 150% more, and you get +80 Mastery for 8s |
| C3 | Surgeon's Razor | skill +25% |
| C4 | Whetted Buckle Belt | The skill restores 40 mana, and a burst during it counts as having 100 Will |
| C5 | North Pole | burst +25% |
| C6 | Razor of the Red Moon | Masterpieces use up no Will and can be made 5 times. Skill and burst have +50% critical damage |

## Great Winding Key (Ice greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Wind-up Mouse Key | The gunner heats up half as fast, and starlit reactions deal 30% more while it is out |
| C2 | Keen Lens | The gunner has +50% critical damage |
| C3 | Cog | skill +25% |
| C4 | Mainspring | Starlit reactions call a cannon shot for 120% within 5 tiles, once every 4s |
| C5 | Clockwork Gauntlet | burst +25% |
| C6 | Siege Engine Cog | Great beams burst 4 times along their way for 35% |

## Swan-Ice Foil (Ice sword)

| | Partner | Effect |
|---|---|---|
| C1 | Ice Skates | The last hit of a duet deals 350% |
| C2 | Icicle Pin | Enemies near the double take 25% more Ice damage |
| C3 | Dancing Blade Ring | skill +25% |
| C4 | Frozen Turtle Shell | Starlit reactions call the double for 120% within 5 tiles, once every 3.5s |
| C5 | Pin of the Long Winter | burst +25% |
| C6 | Twin Soul | Starlit reactions deal 45% more while the double dances |

## Banquet Blade (Wind sword)

| | Partner | Effect |
|---|---|---|
| C1 | Tin Soldier | The first wind cut costs no Essence, there is one more at full strength, and starlit reactions deal 20% more during the skill |
| C2 | Gold Pocket Dial | The skill makes spirit blades 60% stronger at once, and at 60% all your damage is 18% higher |
| C3 | Squall Stick | skill +25% |
| C4 | Shiny Red Balloon | Starlit reactions give +80 Mastery and +15% damage for 8s |
| C5 | Juggler's Knives Belt | burst +25% |
| C6 | Perpetual Gear | For 5s after a wind cut at full strength, hits send a spirit blade for 70%, once every 0.7s |

## Songbook Under Ice (Water tome)

| | Partner | Effect |
|---|---|---|
| C1 | Magical Harp | Each verse of the song also gives +10% damage for 3s |
| C2 | Siren's Lullaby | The song lasts 7s longer, and this weapon has +40% critical damage during it |
| C3 | Jellyfish Necklace | skill +25% |
| C4 | Frozen Tear | The song heals 50% more below 40% life |
| C5 | Charm of Myths | burst +25% |
| C6 | Choir of the Void Bell | During the song: +25% Water and Ice damage, and starlit reactions deal 25% more |

## Gradient Theorem (Lightning tome)

| | Partner | Effect |
|---|---|---|
| C1 | Sparkgem Ring | Up to 5 Beacons. The skill makes 1 at once, and this weapon has +30% critical damage while the core is out |
| C2 | Ion Storm Pendant | While the core is out: +60 Mastery, and enemies near it take 25% more Lightning damage, or Ice if they are iced |
| C3 | Tesla Regalia | skill +25% |
| C4 | Detonator Key | Every 5 Beacons set off end in a blast for 300% within 7 tiles |
| C5 | Unstable Isotope Vial | burst +25% |
| C6 | Gyroscope | A calm core deals 70%, an overloaded one gives back a third of the Beacons, and starlit reactions deal 20% more while you hold it |

## Everwinter Crown (Ice bow)

| | Partner | Effect |
|---|---|---|
| C1 | Frost Core Pendant | The 20s after the skill also give +12% Ice damage |
| C2 | Ice Bow | With Love, starlit reactions deal 25% more. With Honor, spears and burst deal 25% more |
| C3 | Frost Queen's Pin | skill +25% |
| C4 | Blizzard Globe | The bonuses after the skill are +30% critical damage and +16% Ice damage |
| C5 | Deep Winter Vial | burst +25% |
| C6 | Absolute Zero Orb | Once after each skill: with Love, putting the bow away strikes for 200% within 11 tiles. With Honor, right-click strikes ahead for 250% |

## Palace Anchor (Lightning greatsword)

| | Partner | Effect |
|---|---|---|
| C1 | Lead Sinker | Using 10 Resolve restores 40 mana, and Down gives +22% damage instead of 15% |
| C2 | Anklet of the Wind | The skill starts with 6 Resolve, and the strike for 10 deals 440% |
| C3 | Drowned Anchor | skill +25% |
| C4 | Stormwarden's Wall | The strike also gives the shield |
| C5 | Galvanic Shield | burst +25% |
| C6 | Eye of the Living Storm | Starlit reactions deal 30% more while the anchor is out. Skill hits have +10% critical strike chance and +50% critical damage |

## Outlander's Gale (Wind sword)

| | Partner | Effect |
|---|---|---|
| C1 | Sparrow Feather | The vortex draws ordinary enemies in |
| C2 | Cloud In A Bottle | The burst restores 60 mana |
| C3 | Squall Stick | skill +25% |
| C4 | Shiny Red Balloon | 25% less damage taken while the vortex turns |
| C5 | Gyroscope | burst +25% |
| C6 | Stormglass Globe | Enemies in the tornado take 25% more damage of Wind and of the element it found, in turns |

## Outlander's Bedrock (Stone sword)

| | Partner | Effect |
|---|---|---|
| C1 | Granite Core | In the ring: another +6% critical strike chance, and nothing knocks you back |
| C2 | Obsidian Shield | The boulder falls apart with a blast for 240% within 6 tiles |
| C3 | Amber Brooch | skill +25% |
| C4 | Sandstone Idol | Burst hits restore 15 mana, once a second |
| C5 | Paladin's Shield | burst +25% |
| C6 | Atlas Prism | The ring lasts 5s longer and the boulder 10s |

## Outlander's Thunder (Lightning sword)

| | Partner | Effect |
|---|---|---|
| C1 | Static Sock Doll | 3 amulets instead of 2 |
| C2 | Mana Regeneration Band | Thunder makes enemies take 25% more Lightning damage for 8s |
| C3 | Static Coil | skill +25% |
| C4 | Conductive Collar | Thunder restores 12 mana instead of 4 while you have less than 35% |
| C5 | Tesla Heart | burst +25% |
| C6 | Retribution Coil | Every 3rd thunder deals twice as much |

## Outlander's Verdure (Grass sword)

| | Partner | Effect |
|---|---|---|
| C1 | Nature's Gift | The skill restores 25 mana |
| C2 | Acorn Locket | The lamp lasts 4s longer |
| C3 | Flower Boots | skill +25% |
| C4 | Bloom Seed | The skill gives +35% damage to all Grass reactions for 8s, while you hold the sword |
| C5 | Pollinator's Wreath | burst +25% |
| C6 | Living Ecosystem | Near the lamp: +12% Grass damage, and +12% of the element that changed it |

## Outlander's Current (Water sword)

| | Partner | Effect |
|---|---|---|
| C1 | Band of Starpower | Skill hits restore 6 mana, 3 times a second at most |
| C2 | Jellyfish Necklace | The bubble is slower and lasts 3s longer |
| C3 | Sapphire Ring | skill +25% |
| C4 | Tidepool Charm | The torrent gives a shield of 10% max life for 10s |
| C5 | Tide Glyph | burst +25% |
| C6 | Ring of the Undertow | Skill hits heal 1% max life, 3 times a second at most |

## Outlander's Ember (Fire sword)

| | Partner | Effect |
|---|---|---|
| C1 | Ember Pouch | +8% damage while the halo burns, +15% if you are on fire |
| C2 | Lava Charm | The skill gives +80 Mastery for 13s, with any weapon |
| C3 | Magma Stone | skill +25% |
| C4 | Everburning Candle | The burst gives +20% damage for 9s, with any weapon |
| C5 | Incandescent Coil | burst +25% |
| C6 | Ember of Gods | Attacks are Fire while the halo burns, and Fire hits have +40% critical damage |

## Outlander's Frost (Ice sword)

| | Partner | Effect |
|---|---|---|
| C1 | Ice Skates | Starlit reactions restore 10 mana, twice a second at most |
| C2 | Frozen Ribs | Splinters give 2 Frostglow |
| C3 | Icicle Pin | skill +25% |
| C4 | Frozen Turtle Shell | The burst is followed by another blast for 120% |
| C5 | Frostbite Spurs | burst +25% |
| C6 | Deep Winter Vial | For 15s after the burst, starlit reactions deal 5% more for each Frostglow used, while you hold the sword |
