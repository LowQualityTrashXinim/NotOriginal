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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>Magic hits restore 2 mana (CD: 0.3s).</summary>
	public class SapphireRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Restored => 2;
		int rest;

		protected override void Update(Player p) {
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!Is(hit.DamageType, DamageClass.Magic) || !Real(target)) return;
			MagicHit(p, target, dmg, rest <= 0);
			if (rest <= 0) rest = 18;
		}

		/// <summary>ready: the restore is off cooldown.</summary>
		protected virtual void MagicHit(Player p, NPC target, int dmg, bool ready) {
			if (ready) Mana(p, Restored);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Sapphire, 6).AddIngredient(ItemID.SilverBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Sapphire, 6).AddIngredient(ItemID.TungstenBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
