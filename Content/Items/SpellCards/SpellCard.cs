using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Buffs;
using NotOriginal.Common.Effects;

namespace NotOriginal.Content.Items.SpellCards
{
	[Flags]
	public enum CardType { Offensive = 1, Defensive = 2, Utility = 4 }

	/// <summary>One spell card: name, types, cooldown in seconds, rarity (0 common to 3 legendary), base damage and effect.</summary>
	public sealed class CardDef
	{
		public string Name;
		public CardType Types;
		public float Cooldown;
		public int Rarity;
		public float BaseDamage;
		public Action<CardCtx> Effect;
		/// <summary>The playstyle it is made for, if any (shown in the tooltip).</summary>
		public Common.Templates.Playstyle? Style;
		public int Index;
		public int ItemType;
	}

	/// <summary>
	/// A spell card. No mana cost; using any card starts the shared <see cref="SpellCooldown"/> for that card's cooldown.
	/// One instance is added per <see cref="CardDef"/> (see <see cref="SpellCardLoader"/>); the sprite is Cards/{Name}.png.
	/// Tooltip text can use {0} for the card's damage at the current world progress.
	/// </summary>
	[Autoload(false)]
	public class SpellCard : ModItem
	{
		readonly CardDef def;

		public SpellCard(CardDef def) {
			this.def = def;
		}

		public CardDef Def => def;
		public override string Name => def.Name;
		public override string Texture => "NotOriginal/Content/Items/SpellCards/Cards/" + def.Name;
		protected override bool CloneNewInstances => true;

		static readonly int[] RarityColor = { ItemRarityID.Blue, ItemRarityID.Green, ItemRarityID.Pink, ItemRarityID.Yellow };

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 30;
			Item.maxStack = Item.CommonMaxStack;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 20;
			Item.UseSound = SoundID.Item4;
			Item.rare = RarityColor[def.Rarity];
			Item.value = Item.sellPrice(silver: 20 + 40 * def.Rarity * def.Rarity);
			Item.noMelee = true;
		}

		public override bool CanUseItem(Player player) =>
			!player.HasBuff(ModContent.BuffType<SpellCooldown>()) || player.GetModPlayer<SpellGearPlayer>().CanBypass();

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				CardPlayer c = player.GetModPlayer<CardPlayer>();
				// Meta cards (Quickdraw, Double Cast, Amplify) change the next card; they never apply to themselves.
				bool meta = def.Name is "Quickdraw" or "DoubleCast" or "Amplify";
				int ticks = player.GetModPlayer<SpellGearPlayer>().UseCard(def, meta, !meta && c.doubleCast, !meta && c.quickdraw);
				if (!meta) {
					c.quickdraw = c.doubleCast = c.amplify = false;
				}
				// -1: used during the cooldown (spare charge, Blood Contract...), which keeps running as it was.
				if (ticks > 0) {
					player.AddBuff(ModContent.BuffType<SpellCooldown>(), ticks);
				}
			}
			return true;
		}

		/// <summary>Runs a card's effect (also used by the Wild Card, the Copy Card and spell card accessories).</summary>
		public static void Cast(Player player, CardDef card, bool remember = true) {
			using (Fx.As(player, card.ItemType)) {
				Fx.Trigger(player, card.ItemType);
				Color look = Palette.OfItem(card.ItemType);
				Fx.Cast(player, look, Palette.MotifOf(card.Name, look), remember, card.ItemType);
				card.Effect(new CardCtx(player, card));
			}
			if (remember && card.Name != "CopyCard") {
				player.GetModPlayer<CardPlayer>().lastCard = card.Index;
			}
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			int damage = SpellCardLoader.Scaled(def.BaseDamage);
			foreach (TooltipLine line in tooltips) {
				if (line.Mod == "Terraria" && line.Name.StartsWith("Tooltip")) {
					line.Text = line.Text.Replace("{0}", damage.ToString());
				}
			}
			List<string> types = new List<string>();
			foreach (CardType t in new[] { CardType.Offensive, CardType.Defensive, CardType.Utility }) {
				if (def.Types.HasFlag(t)) {
					types.Add(Language.GetTextValue("Mods.NotOriginal.Misc.CardType." + t));
				}
			}
			int at = tooltips.FindIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
			TooltipLine head = new TooltipLine(Mod, "CardTypes", string.Join(" | ", types)) { OverrideColor = TypeColor(def.Types) };
			if (at >= 0) {
				tooltips.Insert(at, head);
			}
			else {
				tooltips.Add(head);
			}
			tooltips.Add(new TooltipLine(Mod, "CardCooldown", Language.GetTextValue("Mods.NotOriginal.Misc.CardShared")) { OverrideColor = Color.Gray });
			if (def.BaseDamage > 0f) {
				tooltips.Add(new TooltipLine(Mod, "CardScale", Language.GetTextValue("Mods.NotOriginal.Misc.CardScale")) { OverrideColor = Color.Gray });
			}
			if (def.Style is Common.Templates.Playstyle style) Common.Templates.StyleTip.Add(Mod, tooltips, style, Common.Utilities.Kit.WorldTier());
		}

		static Color TypeColor(CardType t) {
			if (t.HasFlag(CardType.Offensive) && t.HasFlag(CardType.Defensive) && t.HasFlag(CardType.Utility)) {
				return new Color(255, 220, 120);
			}
			if (t.HasFlag(CardType.Offensive)) {
				return t.HasFlag(CardType.Defensive) ? new Color(230, 140, 230) : t.HasFlag(CardType.Utility) ? new Color(240, 200, 90) : new Color(255, 110, 90);
			}
			if (t.HasFlag(CardType.Defensive)) {
				return t.HasFlag(CardType.Utility) ? new Color(110, 220, 210) : new Color(110, 170, 255);
			}
			return new Color(120, 230, 120);
		}
	}

	/// <summary>Adds one <see cref="SpellCard"/> per definition in <see cref="SpellCardList"/>, and holds the damage scale.</summary>
	public class SpellCardLoader : ILoadable
	{
		public static readonly List<CardDef> Cards = new List<CardDef>();

		public void Load(Mod mod) {
			Cards.Clear();
			foreach (CardDef d in SpellCardList.All().Concat(StyleCardList.All())) {
				d.Index = Cards.Count;
				Cards.Add(d);
				SpellCard item = new SpellCard(d);
				mod.AddContent(item);
				d.ItemType = item.Type;
			}
		}

		public void Unload() => Cards.Clear();

		/// <summary>
		/// Damage multiplier from world progress, so a card never goes stale: x1 at the start, up to x10 after the Moon Lord.
		/// </summary>
		public static float Scale() {
			if (NPC.downedMoonlord) return 10f;
			if (NPC.downedAncientCultist) return 8f;
			if (NPC.downedGolemBoss) return 7f;
			if (NPC.downedPlantBoss) return 6f;
			if (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3) return 5f;
			if (NPC.downedMechBossAny) return 4f;
			if (Main.hardMode) return 3f;
			if (NPC.downedBoss3) return 2f;
			if (NPC.downedBoss1 || NPC.downedBoss2 || NPC.downedSlimeKing || NPC.downedQueenBee) return 1.4f;
			return 1f;
		}

		public static int Scaled(float baseDamage) => (int)Math.Round(baseDamage * Scale());

		/// <summary>A random card, weighted by rarity (common 60, uncommon 28, rare 10, legendary 2).</summary>
		public static CardDef Random(Terraria.Utilities.UnifiedRandom rand) {
			int roll = rand.Next(100);
			int rarity = roll < 60 ? 0 : roll < 88 ? 1 : roll < 98 ? 2 : 3;
			List<CardDef> pool = Cards.FindAll(c => c.Rarity == rarity);
			return pool[rand.Next(pool.Count)];
		}
	}
}
