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
	/// <summary>Colossus Cestus, made from the Gladiator's Cestus.</summary>
	public class ColossusCestus : GladiatorsCestus
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override float MeleeBonus => 0.12f;
		protected override int Every => 5;
		protected override float Punch => 0.9f;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) => m.ArmorPenetration += 4 * Marks(target).dents;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (Is(hit.DamageType, DamageClass.Melee)) Marks(target).AddDent();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GladiatorsCestus>().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.TurtleShell).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
