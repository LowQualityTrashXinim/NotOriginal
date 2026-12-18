using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Spear. On each thrust: a sun ray (day) or three moon shards (night).</summary>
	public class Sunspear : W5SpearItem
	{
		public override void SetDefaults() => Spear(95, 22, ModContent.ProjectileType<SunspearProj>(), ItemRarityID.Yellow, Item.sellPrice(gold: 8));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SunspearProj : W5Spear
	{
		protected override void ExtraAI(Player player) {
			if (Projectile.localAI[1]++ != 4 || Projectile.owner != Main.myPlayer) {
				return;
			}
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			if (Main.dayTime) {
				W5.Beam(Projectile.GetSource_FromThis(), player.Center + dir * 40f, player.Center + dir * 460f, Projectile.damage * 3 / 5, Projectile.owner, W5Style.Light, DamageClass.Melee, 14);
			}
			else {
				for (int i = -1; i <= 1; i++) {
					W6Shoot.Bolt(Projectile.GetSource_FromThis(), player.Center + dir * 40f, dir.RotatedBy(i * 0.18f) * 13f, Projectile.damage / 2, 1f, Projectile.owner, 12, 0, 0, true);
				}
			}
		}
	}
}
