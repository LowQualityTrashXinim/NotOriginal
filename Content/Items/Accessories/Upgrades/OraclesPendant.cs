using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Oracle's Pendant, made from the Seer's Pendant.</summary>
	public class OraclesPendant : SeersPendant
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int MaxMana => 60;
		protected override int MagicCrit => 6;
		int rest;

		protected override void Update(Player p) {
			base.Update(p);
			p.manaRegenDelayBonus += 1f;
			p.manaRegenBonus += 25;
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (rest > 0 || !hit.Crit || !Is(hit.DamageType, DamageClass.Magic) || !Real(target)) return;
			rest = 30;
			Mana(p, 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SeersPendant>().AddIngredient(ItemID.ManaRegenerationBand).AddIngredient(ItemID.SoulofLight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
