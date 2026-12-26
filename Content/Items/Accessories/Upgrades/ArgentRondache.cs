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
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Argent Rondache, made from the Platinum Rondache.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class ArgentRondache : PlatinumRondache
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;
		protected override int Defense => 6;

		protected override int Guard => 8;
		protected override int GuardTime => 300;
		protected virtual float Answer => 0.4f;
		int ready;

		protected override void Update(Player p) {
			base.Update(p);
			if (ready > 0) ready--;
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (ready > 0 && !IsMinion(proj)) m.SourceDamage += Answer;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!IsMinion(proj)) ready = 0;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			ready = 300;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PlatinumRondache>().AddRecipeGroup("NotOriginal:EvilBar", 10).AddIngredient(ItemID.Bone, 20).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
