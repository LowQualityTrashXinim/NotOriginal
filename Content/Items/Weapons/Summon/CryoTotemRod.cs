using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class CryoTotemRod : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(50, ModContent.ProjectileType<CryoTotem>(), ItemRarityID.Pink, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Cryo Totem: releases a freezing pulse every second while enemies are near.</summary>
	public class CryoTotem : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 44;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			Projectile.ai[0]++;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.6f);
			if (Projectile.ai[0] >= 60 && SentryTarget(220f) != null) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 200f, Projectile.damage, 1f, Projectile.owner, W5Style.Ice, DamageClass.Summon);
				}
			}
		}
	}
}
