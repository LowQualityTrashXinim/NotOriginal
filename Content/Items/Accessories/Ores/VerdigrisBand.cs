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
	/// <summary>Hitting an enemy has a 1 in 6 chance to inflict Poisoned for 4s.</summary>
	public class VerdigrisBand : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int OneIn => 6;
		protected virtual int Sickness => BuffID.Poisoned;
		/// <summary>Extra damage to poisoned enemies.</summary>
		protected virtual float SickBonus => 0f;
		protected static bool Sick(NPC n) => n.HasBuff(BuffID.Poisoned) || n.HasBuff(BuffID.Venom);

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (Sick(target)) m.SourceDamage += SickBonus;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Main.rand.NextBool(OneIn)) target.AddBuff(Sickness, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 6).AddIngredient(ItemID.Stinger, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
