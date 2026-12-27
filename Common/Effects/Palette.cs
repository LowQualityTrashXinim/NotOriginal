using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Effects
{
	/// <summary>The small shape that flies around in an effect. Same order as Motifs.png.</summary>
	public enum Motif { Spark, Flame, Frost, Leaf, Drop, Bolt, Star, Note, Ink, Gear, Bone, Petal, Rune, Blood, Shadow, Coin, Sand, Gust, Feather, Bubble, Thorn, Moon, Heart, Gem }

	/// <summary>
	/// Finds out what an item's effects should look like, so nobody has to say it 2000 times: the color comes from its sprite and
	/// the shape from its name. New items need nothing. To correct one, add its class name to <see cref="Fixed"/>.
	/// </summary>
	public static class Palette
	{
		/// <summary>Items and projectiles whose name or sprite gives the wrong idea.</summary>
		static readonly Dictionary<string, Motif> Fixed = new() {
			["WindUpMouseKey"] = Motif.Gear, ["SeraphLongbow"] = Motif.Feather, ["GoldTooth"] = Motif.Coin, ["StarlingStaff"] = Motif.Feather, ["MoonsilverEarring"] = Motif.Moon,
			["LeafBlower"] = Motif.Leaf, ["FirstLightCharm"] = Motif.Star, ["SnowmanSentryStaff"] = Motif.Frost, ["FireflyJar"] = Motif.Spark, ["FireflyLocket"] = Motif.Spark,
		};

		static readonly (Motif motif, string words)[] Words = {
			(Motif.Flame, "Fire Ember Flame Magma Molten Solar Sun Candle Lantern Lamp Pyre Pyro Pyromancers Cinder Cinders Cinderbell Brimstone Brimfire Hellfire Hellforged Kindling Kindled Wildfire Phoenix Phoenixgem Coal Tinder Match Matchstick Matchbox Smoldering Everburning Noonfall Dawnwing Wick Wickblade Waxwick Torch Lava Hearth Hearthstone Hearthgem Chili Scorch Sunfire Heat Heatshimmer Burning Popcracker Censer Alembic"),
			(Motif.Frost, "Frost Ice Icicle Rime Rimeheart Rimeglass Snow Snowglobe Frozen Hoarfrost Hoar Winter Winters Glacial Glacier Permafrost Cryo Chill Chilled Chilblain Blizzard Hail Hailstorm Frostfire Frostbite Frostbore Cold Polar Thaw Swan Avalanche"),
			(Motif.Bolt, "Thunder Storm Volt Static Tesla Electric Galvanic Lightning Livewire Conductive Conductors Arcwire Stormcaller Stormcallers Thunderhead Circuit Capacitor Filament Coil Spark Sparkgem Stormgem Stormkeel Surge Ion Galvanic Tempest Tempests Dynamo"),
			(Motif.Drop, "Water Tide Tidal Tidepool Tidecaller Tidegem Tidebreaker Rain Raincourt Rainstick Ocean Sea Abyssal Siren Sirens Coral Shark Leviathan Monsoon Undertow Riptide Whirlpool Droplet Neptune Naiads Drowned Dew Current Torrent Spring Wave Jellyfish"),
			(Motif.Bubble, "Bubble Moonjelly Oil Oily Flask Vial Potion Tonic Elixir Draught Brew Bottle Juice Fluid Poison Poisoned Alchemists Toxicologists Philosophers"),
			(Motif.Star, "Star Stars Starfall Starlit Stardust Starfire Starlace Starlet Starchart Astral Celestial Constellation Comet Meteor Nova Supernova Cosmos Orrery Astrolabe Wishing Halo Radiant Hallowed Light Dawn Holy Seraph Glimmer Godspark Aurora First"),
			(Motif.Moon, "Moon Lunar Moonlit Moonblight Moonset Crescent Night Midnight Eclipse Dusk Duskgem Twilight Newmoon Nightshift Nightwatch"),
			(Motif.Note, "Note Notes Song Hymn Music Chorus Choir Melody Refrain Encore Coda Overture Aria Requiem Metronome Bell Bells Bellringer Chime Drum Horn Flute Gong Carillon Resonant Resonance Echo Echoing Rhythm Tuning Conductor Baton Score Ballad Sonic Reverb Fortissimo Crescendo Harmonic Duet Lullaby Nocturne Whistle Trumpet Harp"),
			(Motif.Ink, "Ink Inked Inkwell Quill Book Codex Page Pages Tome Scroll Ledger Index Archive Archivist Archivists Script Scripture Scrivener Paper Letter Footnote Epilogue Chapter Palimpsest Marginalia Manuscript Bookmark Typesetter Lexicon Edition Annotated Errata Erratum Grimoire Diary Primer"),
			(Motif.Gear, "Gear Gears Gearsaw Clock Clockwork Clockhand Cog Cogs Hourglass Pendulum Chrono Time Pocketwatch Watch Escapement Mainspring Perpetual Drone Gyro Gyroscope Machine Turret Detonator Siege Piston Tinkerers Dial Timer Sprocket Winding"),
			(Motif.Bone, "Bone Bones Skull Ossuary Marrow Rib Ribcage Tooth Fang Tusk Skeleton Grave Graverot Coffin Necromancers Dead Jaw Horned Fossil Liches"),
			(Motif.Blood, "Blood Bloody Bloodied Bloodletters Bloodgem Bloodthirst Crimson Sanguine Vampire Vampires Leech Hemorrhage Razor Butchers Barbers Headsmans Gore Wound Exsanguinators"),
			(Motif.Shadow, "Shadow Shade Umbral Umbra Penumbra Penumbral Void Phantom Ghost Ghostlight Wraith Spectral Wisp Specter Soul Souls Haunted Curse Cursed Hex Doom Dark Black Grudge Mourning Miasma Haze Smoke Shroud Veil Nightmare Eldritch Nebula Collapsar Singularity"),
			(Motif.Leaf, "Leaf Heartwood Bark Barkbow Wood Oak Oaken Acorn Seed Seedling Sprout Sapling Root Bramble Moss Mossheart Grass Verdant Overgrowth Branch Heartbloom Forest Jungle Vine Mandrake Herb Fern Twig Evergreen Heartroot"),
			(Motif.Petal, "Petal Bloom Blossom Flower Lotus Rose Garland Petalstorm Cherry Corsage Spore Spores Sporeweave Mushroom Glowcap Mycelial Mycelium Shroom Pollen Pollinators Dandelion Pixie Fairy"),
			(Motif.Thorn, "Thorn Thorns Thornhide Thornheart Thorny Briar Briarsteel Nettle Cactus Spike Spiked Barb Barbed Needle Venom Viper Snake Serpent Stinger Sting Porcupine Hedgehog Splinter Basilisk Scorpion Plague Fever Pox Toxin Pestilence Corroded Rust Rusty"),
			(Motif.Sand, "Sand Sandstone Dune Desert Mirage Pharaoh Pharaohs Scarab Sphinx Canopic Khopesh Dust Mirage Sovereign Stone Pebble Granite Marble Quake Boulder Rock Bedrock Geode Earth Loam Loamcaller Terra Mountain Mole"),
			(Motif.Coin, "Coin Coins Gold Golden Gilded Gilt Merchant Bankers Bank Signet Crown Royal Kings King Queen Queens Tycoons Midas Dice Gamblers Lucky Loaded Card Cards Trophy"),
			(Motif.Gem, "Gem Gems Ruby Sapphire Topaz Emerald Amethyst Diamond Amber Crystal Prism Prismatic Mirror Mirrors Glass Shatter Shard Jewel Jewelers Lens Refraction Refractor Spectrum Kaleidoscope Brooch Glyph Facet Jade"),
			(Motif.Gust, "Wind Gale Galegem Zephyr Squall Typhoon Hurricane Cyclone Vortex Tornado Breeze Breezes Cloud Cloudcrane Sky Skygem Skyrend Air Whirl Fan Sail Kite Skyfall Horizon"),
			(Motif.Feather, "Feather Feathers Plume Wing Wings Raven Crow Owl Owlet Bird Sparrow Hawk Kestrel Kestrels Crane Falcon Magpie Heralds Angel Moth Moths Duskwing Bat"),
			(Motif.Heart, "Heart Hearts Life Lifewardens Love Healing Restoration Medicine Saints Mercy Charm Regen Vital Martyr Martyrs Honey Honeyed Sweet"),
			(Motif.Rune, "Rune Runes Runic Arcane Sigil Magic Mages Archmage Archmages Oath Vow Spell Wizard Sorcerers Mana Relic Shrine Empower Empowerment Witch Witchs Artifact Unwritten"),
		};

		static Dictionary<string, Motif> lookup;
		static readonly Dictionary<string, Motif> motifs = new();
		static readonly Dictionary<int, Color> items = new(), shots = new();

		public static void Clear() {
			motifs.Clear();
			items.Clear();
			shots.Clear();
			shapes.Clear();
			lookup = null;
		}

		// ------------------------------------------------------------------ shape

		static bool Find(string name, out Motif motif) {
			if (Fixed.TryGetValue(name, out motif)) return true;
			if (lookup == null) {
				lookup = new Dictionary<string, Motif>();
				foreach (var (m, words) in Words) foreach (string w in words.Split(' ')) lookup.TryAdd(w, m);
			}
			// The first telling word wins: a Frost Rune is about frost.
			foreach (Match m in Regex.Matches(name, "[A-Z][a-z]+")) if (m.Value != "Rune" && lookup.TryGetValue(m.Value, out motif)) return true;
			// Runes and others run words together: Frostbarrage, Emberarc.
			foreach (Match m in Regex.Matches(name, "[A-Z][a-z]+")) {
				for (int n = m.Length - 1; n >= 4; n--) if (lookup.TryGetValue(m.Value[..n], out motif)) return true;
			}
			return false;
		}

		public static Motif MotifOf(string name, Color color) {
			if (motifs.TryGetValue(name, out Motif known)) return known;
			if (!Find(name, out Motif motif)) motif = Guess(color);
			return motifs[name] = motif;
		}

		/// <summary>From the color alone, when a name says nothing.</summary>
		static Motif Guess(Color c) {
			Vector3 h = Main.rgbToHsl(c);
			if (h.Y < 0.25f) return Motif.Spark;
			float hue = h.X * 360f;
			return hue switch { < 15f => Motif.Blood, < 45f => Motif.Flame, < 70f => Motif.Star, < 165f => Motif.Leaf, < 200f => Motif.Drop, < 250f => Motif.Rune, < 290f => Motif.Shadow, < 340f => Motif.Petal, _ => Motif.Blood };
		}

		public static Motif Of(Element e) => e switch {
			Element.Fire => Motif.Flame, Element.Water => Motif.Drop, Element.Ice => Motif.Frost, Element.Lightning => Motif.Bolt, Element.Wind => Motif.Gust, Element.Stone => Motif.Gem, Element.Grass => Motif.Leaf, _ => Motif.Spark,
		};

		public static Motif Of(W5Style s) => s switch {
			W5Style.Fire => Motif.Flame, W5Style.Ice => Motif.Frost, W5Style.Ink => Motif.Ink, W5Style.Star => Motif.Star, W5Style.Light => Motif.Star, W5Style.Void => Motif.Shadow, W5Style.Water => Motif.Drop, W5Style.Electric => Motif.Bolt,
			W5Style.Music => Motif.Note, W5Style.Spore => Motif.Petal, W5Style.Lunar => Motif.Moon, W5Style.Bone => Motif.Bone, W5Style.Sand => Motif.Sand, W5Style.Petal => Motif.Petal, W5Style.Brass => Motif.Gear, W5Style.Leaf => Motif.Leaf,
			W5Style.Wind => Motif.Gust, W5Style.Stone => Motif.Gem, W5Style.Volt => Motif.Bolt, _ => Motif.Spark,
		};

		// ------------------------------------------------------------------ color

		static readonly Dictionary<int, Motif> shapes = new();

		/// <summary>The shape of one of the mod's items.</summary>
		public static Motif ShapeOf(int type) {
			if (shapes.TryGetValue(type, out Motif m)) return m;
			return shapes[type] = ItemLoader.GetItem(type) is { } item ? MotifOf(item.Name, OfItem(type)) : Motif.Spark;
		}

		public static Color OfItem(int type) {
			if (type <= 0 || type >= TextureAssets.Item.Length) return Color.White;
			if (items.TryGetValue(type, out Color known)) return known;
			Main.instance.LoadItem(type);
			return items[type] = Read(TextureAssets.Item[type].Value, 1, out Color c) ? c : Color.White;
		}

		/// <summary>False for projectiles with an empty or colorless sprite, which draw themselves in some other way.</summary>
		public static bool OfProjectile(int type, out Color color) {
			if (!shots.TryGetValue(type, out color)) {
				Main.instance.LoadProjectile(type);
				if (!Read(TextureAssets.Projectile[type].Value, Math.Max(1, Main.projFrames[type]), out color)) color = Color.Transparent;
				shots[type] = color;
			}
			return color.A > 0;
		}

		/// <summary>The color that stands out in a sprite, at full brightness. Bright, saturated pixels count most; outlines and shading hardly do.</summary>
		static bool Read(Texture2D tex, int frames, out Color color) {
			color = Color.White;
			int h = tex.Height / frames;
			if (tex.Width < 2 || h < 2 || tex.Width * tex.Height > 400000) return false;
			Color[] data = new Color[tex.Width * h];
			tex.GetData(0, new Rectangle(0, 0, tex.Width, h), data, 0, data.Length);
			Vector3[] sum = new Vector3[12];
			float[] weight = new float[12];
			foreach (Color c in data) {
				if (c.A < 150) continue;
				int max = Math.Max(c.R, Math.Max(c.G, c.B)), min = Math.Min(c.R, Math.Min(c.G, c.B));
				if (max < 60) continue;
				float sat = (max - min) / (float)max, w = max / 255f * (0.08f + sat * sat);
				int slot = Math.Clamp((int)(Main.rgbToHsl(c).X * 12f), 0, 11);
				sum[slot] += c.ToVector3() * w;
				weight[slot] += w;
			}
			// The strongest hue instead of the average, which would turn a red and green item brown.
			int best = 0;
			for (int i = 1; i < 12; i++) if (weight[i] > weight[best]) best = i;
			if (weight[best] < 0.5f) return false;
			Vector3 v = sum[best] / weight[best];
			v /= Math.Max(0.01f, Math.Max(v.X, Math.Max(v.Y, v.Z)));
			color = new Color(Vector3.Lerp(v, Vector3.One, 0.12f));
			return true;
		}
	}
}
