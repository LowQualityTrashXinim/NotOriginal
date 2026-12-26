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
	/// <summary>Your minions and sentries deal +3 damage to the last enemy you hit yourself.</summary>
	public class TinWhistle : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Flat => 3;
		int foe = -1;
		protected bool OnFoe(NPC target, Projectile proj) => IsMinion(proj) && target.whoAmI == foe;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (OnFoe(target, proj)) m.FlatBonusDamage += Flat * ProjectileID.Sets.SummonTagDamageMultiplier[proj.type];
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!IsMinion(proj)) foe = target.whoAmI;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.Cobweb, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
