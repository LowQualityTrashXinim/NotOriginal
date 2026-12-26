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
	/// <summary>Landing hits builds heat: +2% damage per second, up to +10%.</summary>
	public class TungstenFilament : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual float Cap => 0.10f;
		float heat;
		int warm;
		protected bool Full => heat >= Cap - 0.001f;
		protected bool Warm => warm > 0;

		protected override void Update(Player p) {
			if (warm > 0) {
				warm--;
				heat = Math.Min(Cap, heat + 0.02f / 60f);
			}
			else heat = Math.Max(0f, heat - 0.06f / 60f);
			p.GetDamage(DamageClass.Generic) += heat;
			if (heat > 0f) Lighting.AddLight(p.Center, new Vector3(1f, 0.6f, 0.25f) * (0.4f + heat * 4f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) => warm = 120;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TungstenBar, 8).AddIngredient(ItemID.Glass, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
