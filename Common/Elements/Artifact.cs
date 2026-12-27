using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Content.Items.Artifacts;

namespace NotOriginal.Common.Elements
{
	public enum Piece { Bloom, Plume, Hourglass, Chalice, Crown }

	/// <summary>Stats an artifact can have. The last eight are damage of one element, in the order of <see cref="Element"/>. Saved by number: add new ones at the end.</summary>
	public enum ArtStat { None, Life, LifeShare, Defense, DefenseShare, Damage, Mastery, Mana, Crit, CritDamage, Healing, Plain, Fire, Water, Ice, Lightning, Wind, Stone, Grass }

	public readonly record struct SubStat(ArtStat Stat, float Value);

	/// <summary>
	/// An artifact: an accessory with a random main stat and up to 4 random substats, belonging to a set. Only one of each piece
	/// can be worn. Shift + right-click levels it with <see cref="GildedDust"/>, Ctrl + right-click breaks it into dust, and
	/// throwing it into Shimmer turns it into the next piece of its set with new stats.
	/// </summary>
	public abstract class Artifact : ModItem
	{
		public abstract ArtifactSet Set { get; }
		public abstract Piece Piece { get; }

		public const int MaxLevel = 20;

		// Values only: items are copied field by field.
		public int level;
		public ArtStat main;
		SubStat sub0, sub1, sub2, sub3;

		public SubStat Sub(int i) => i switch { 0 => sub0, 1 => sub1, 2 => sub2, _ => sub3 };

		void SetSub(int i, SubStat s) {
			switch (i) {
				case 0: sub0 = s; break;
				case 1: sub1 = s; break;
				case 2: sub2 = s; break;
				default: sub3 = s; break;
			}
		}

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
			Piece next = (Piece)(((int)Piece + 1) % 5);
			ItemID.Sets.ShimmerTransformToItem[Type] = Mod.Find<ModItem>(Set.Name + next).Type;
		}

		public override void SetDefaults() {
			Item.width = Item.height = 26;
			Item.accessory = true;
			Item.rare = Set.Stage switch { 0 => ItemRarityID.Green, 1 => ItemRarityID.Orange, 2 => ItemRarityID.Pink, 3 => ItemRarityID.Yellow, _ => ItemRarityID.Red };
			Item.value = Item.sellPrice(silver: 50 + 50 * Set.Stage);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			if (main == ArtStat.None) Roll();
			player.GetModPlayer<ArtifactPlayer>().Wear(this);
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
			equippedItem.ModItem is not Artifact a || incomingItem.ModItem is not Artifact b || a.Piece != b.Piece;

		// Prefixes would be a second random stat on top.
		public override bool? PrefixChance(int pre, Terraria.Utilities.UnifiedRandom rand) => false;

		// ------------------------------------------------------------------ stats

		/// <summary>The main stat at level 20; it starts at a quarter of this.</summary>
		static float Full(ArtStat s) => s switch {
			ArtStat.Life => 60f, ArtStat.LifeShare => 15f, ArtStat.DefenseShare => 18f, ArtStat.Damage => 12f, ArtStat.Mastery => 187f, ArtStat.Mana => 80f,
			ArtStat.Crit => 14f, ArtStat.CritDamage => 32f, ArtStat.Healing => 30f, ArtStat.Defense => 10f, _ => 24f,
		};

		/// <summary>Most one substat roll gives; a roll is 70% to 100% of it.</summary>
		static float Best(ArtStat s) => s switch {
			ArtStat.Life => 8f, ArtStat.LifeShare => 2f, ArtStat.Defense => 2f, ArtStat.DefenseShare => 2.5f, ArtStat.Damage => 1.6f, ArtStat.Mastery => 23f, ArtStat.Mana => 10f,
			ArtStat.Crit => 1.8f, _ => 3.6f,
		};

		static readonly ArtStat[] Subs = { ArtStat.Life, ArtStat.LifeShare, ArtStat.Defense, ArtStat.DefenseShare, ArtStat.Damage, ArtStat.Mastery, ArtStat.Mana, ArtStat.Crit, ArtStat.CritDamage };

		static readonly ArtStat[][] Mains = {
			new[] { ArtStat.Life },
			new[] { ArtStat.Damage },
			new[] { ArtStat.Damage, ArtStat.LifeShare, ArtStat.DefenseShare, ArtStat.Mana, ArtStat.Mastery },
			new[] { ArtStat.Fire, ArtStat.Water, ArtStat.Ice, ArtStat.Lightning, ArtStat.Wind, ArtStat.Stone, ArtStat.Grass, ArtStat.Plain, ArtStat.Damage, ArtStat.Mastery, ArtStat.LifeShare },
			new[] { ArtStat.Crit, ArtStat.CritDamage, ArtStat.Healing, ArtStat.Damage, ArtStat.Mastery },
		};

		public float MainValue => Full(main) * (0.25f + 0.75f * level / MaxLevel);

		/// <summary>New main stat and 2 substats (sometimes 3).</summary>
		public void Roll() {
			level = 0;
			main = Main.rand.Next(Mains[(int)Piece]);
			sub0 = sub1 = sub2 = sub3 = default;
			int count = Main.rand.NextBool(4) ? 3 : 2;
			for (int i = 0; i < count; i++) Improve();
		}

		static float RollValue(ArtStat s) => Best(s) * Main.rand.Next(new[] { 0.7f, 0.8f, 0.9f, 1f });

		/// <summary>Adds a substat, or raises one of the four.</summary>
		void Improve() {
			for (int i = 0; i < 4; i++) {
				if (Sub(i).Stat != ArtStat.None) continue;
				ArtStat[] left = Subs.Where(s => s != main && s != sub0.Stat && s != sub1.Stat && s != sub2.Stat && s != sub3.Stat).ToArray();
				ArtStat pick = Main.rand.Next(left);
				SetSub(i, new SubStat(pick, RollValue(pick)));
				return;
			}
			int up = Main.rand.Next(4);
			SetSub(up, new SubStat(Sub(up).Stat, Sub(up).Value + RollValue(Sub(up).Stat)));
		}

		public override void OnCreated(ItemCreationContext context) => Roll();
		public override void OnSpawn(IEntitySource source) {
			if (main == ArtStat.None) Roll();
		}
		// Shimmer and journey mode make plain copies, which are rolled as soon as you hold them.
		public override void UpdateInventory(Player player) {
			if (main == ArtStat.None) Roll();
		}

		// ------------------------------------------------------------------ levels

		/// <summary>Highest level the world allows for now.</summary>
		public static int Cap => NPC.downedMoonlord ? 20 : NPC.downedPlantBoss ? 16 : Main.hardMode ? 12 : NPC.downedBoss2 || NPC.downedBoss3 ? 8 : 4;
		/// <summary>Dust for the next 4 levels.</summary>
		static int Cost(int level) => level switch { < 4 => 4, < 8 => 8, < 12 => 14, < 16 => 22, _ => 32 };
		/// <summary>Dust from breaking it: some for the piece, and three quarters of what went into it.</summary>
		int Worth {
			get {
				int spent = 0;
				for (int l = 0; l < level; l += 4) spent += Cost(l);
				return 4 + Set.Stage + spent * 3 / 4;
			}
		}

		static bool Shift => Main.keyState.IsKeyDown(Keys.LeftShift);
		static bool Control => Main.keyState.IsKeyDown(Keys.LeftControl);

		public override bool CanRightClick() => Shift || Control;
		public override bool ConsumeItem(Player player) => Control && !Shift && !Item.favorited;

		public override void RightClick(Player player) {
			if (main == ArtStat.None) Roll();
			if (!Shift) {
				if (Item.favorited) Say(player, "Favorite");
				else player.QuickSpawnItem(player.GetSource_OpenItem(Type), ModContent.ItemType<GildedDust>(), Worth);
				return;
			}
			if (level >= MaxLevel) return;
			int cost = Cost(level), dust = ModContent.ItemType<GildedDust>();
			if (level >= Cap) Say(player, "Capped", Cap);
			else if (player.CountItem(dust, cost) < cost) Say(player, "NoDust", cost);
			else {
				for (int i = 0; i < cost; i++) player.ConsumeItem(dust);
				level += 4;
				Improve();
				SoundEngine.PlaySound(SoundID.Item37, player.Center);
				Say(player, "Leveled", level);
			}
		}

		static string T(string key, params object[] args) => Language.GetTextValue("Mods.NotOriginal.Artifacts." + key, args);
		static void Say(Player p, string key, params object[] args) => CombatText.NewText(p.Hitbox, new Color(255, 220, 140), T(key, args));

		// ------------------------------------------------------------------ tooltip

		static string Line(ArtStat s, float v) => T("Stat." + s, v.ToString(s is ArtStat.Life or ArtStat.Defense or ArtStat.Mastery or ArtStat.Mana ? "0" : "0.0"));

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			void Add(string name, string text, Color color) => tooltips.Add(new TooltipLine(Mod, name, text) { OverrideColor = color });
			ArtifactPlayer a = Main.LocalPlayer.GetModPlayer<ArtifactPlayer>();
			Color gold = new(255, 214, 120), on = new(150, 255, 160), gray = Color.Gray;
			if (main == ArtStat.None) Add("Random", T("Random"), gray);
			else {
				Add("Level", T("Level", level, MaxLevel), gray);
				Add("Main", Line(main, MainValue), gold);
				for (int i = 0; i < 4; i++) if (Sub(i).Stat != ArtStat.None) Add("Sub" + i, Line(Sub(i).Stat, Sub(i).Value), Color.White);
			}
			int worn = a.Worn(Set);
			Add("Set", T("Worn", T(Set.Name + ".Name"), worn), gold);
			foreach (string l in T(Set.Name + ".Two").Split('\n')) Add("Two", Utilities.TextWrap.Wrap(T("TwoPieces", l)), worn >= 2 ? on : gray);
			string[] four = T(Set.Name + ".Four").Split('\n');
			for (int i = 0; i < four.Length; i++) Add("Four" + i, Utilities.TextWrap.Wrap(i == 0 ? T("FourPieces", four[i]) : four[i]), worn >= 4 ? on : gray);
			if (level < MaxLevel) Add("LevelHint", level >= Cap ? T("CapHint", Cap) : T("LevelHint", Cost(level)), gray);
			Add("BreakHint", T("BreakHint", Worth), gray);
		}

		// ------------------------------------------------------------------ saving

		public override void SaveData(TagCompound tag) {
			if (main == ArtStat.None) return;
			tag["level"] = level;
			tag["main"] = (int)main;
			for (int i = 0; i < 4; i++) {
				tag["s" + i] = (int)Sub(i).Stat;
				tag["v" + i] = Sub(i).Value;
			}
		}

		public override void LoadData(TagCompound tag) {
			level = tag.GetInt("level");
			main = (ArtStat)tag.GetInt("main");
			for (int i = 0; i < 4; i++) SetSub(i, new SubStat((ArtStat)tag.GetInt("s" + i), tag.GetFloat("v" + i)));
		}

		public override void AddRecipes() {
			// Any set can be worked toward: craft its Bloom, then Shimmer turns it into the other pieces.
			if (Piece != Piece.Bloom) return;
			Recipe r = CreateRecipe().AddIngredient<GildedDust>(12 + 6 * Set.Stage).AddIngredient(ItemID.Daybloom);
			r.AddIngredient(Set.Stage switch { 0 => ItemID.FallenStar, 1 => ItemID.Bone, 2 => ItemID.CrystalShard, 3 => ItemID.Ectoplasm, _ => ItemID.LunarBar }, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}

	/// <summary>An artifact of one set, so a piece only has to say which piece it is.</summary>
	public abstract class Artifact<TSet> : Artifact where TSet : ArtifactSet
	{
		public override ArtifactSet Set => ModContent.GetInstance<TSet>();
	}
}
