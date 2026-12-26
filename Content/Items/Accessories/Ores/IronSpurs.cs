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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>After running for 1s, your next hit deals +30% damage.</summary>
	public class IronSpurs : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int run;

		protected override void Update(Player p) {
			if (Math.Abs(p.velocity.X) > 2.5f && p.velocity.Y == 0f) run = Math.Min(60, run + 1);
			else if (run < 60) run = 0;
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (run >= 60 && !IsMinion(proj)) m.SourceDamage += 0.3f;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!IsMinion(proj)) run = 0;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Chain, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
