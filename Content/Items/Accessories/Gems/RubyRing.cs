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
	/// <summary>Hitting an enemy heals you 1 life (CD: 1s).</summary>
	public class RubyRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Healed => 1;
		protected virtual int Rest => 60;
		int rest;

		protected override void Update(Player p) {
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (rest > 0 || !Real(target)) return;
			rest = Rest;
			Drink(p, hit, Healed);
		}

		protected virtual void Drink(Player p, NPC.HitInfo hit, int life) => Heal(p, life);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ruby, 6).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Ruby, 6).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
