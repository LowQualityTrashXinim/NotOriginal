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
	/// <summary>Rust of Ages, made from the Blightcopper Torc.</summary>
	public class RustOfAges : BlightcopperTorc
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int OneIn => 2;
		protected override float SickBonus => 0.15f;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			base.ModifyHit(p, target, ref m, proj);
			int rust = Marks(target).rust;
			m.ArmorPenetration += 2 * rust;
			m.SourceDamage += 0.01f * rust;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (Sick(target)) Marks(target).AddRust();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlightcopperTorc>().AddIngredient(ItemID.FragmentVortex, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
