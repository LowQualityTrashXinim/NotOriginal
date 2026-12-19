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
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Bow. Right-click places one prism (10 s). Arrows passing within 3 tiles of it split once into three bolts (70% each).</summary>
	public class RefractionLongbow : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(74, 22, AmmoID.Arrow, 11f, ItemRarityID.Yellow, Item.sellPrice(gold: 4), SoundID.Item5, 24, 54);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				if (player.whoAmI == Main.myPlayer) {
					int type = ModContent.ProjectileType<LongbowPrism>();
					R2.Cap(player.whoAmI, type, 1);
					Projectile.NewProjectile(player.GetSource_ItemUse(Item), Main.MouseWorld, Vector2.Zero, type, 0, 0f, player.whoAmI);
					SoundEngine.PlaySound(SoundID.Item25, Main.MouseWorld);
				}
				return false;
			}
			return true;
		}

		public void AmmoAI(Projectile p) {
			Wave7AmmoProjectile g = Wave7AmmoProjectile.Of(p);
			if (g.generation > 0 || p.owner != Main.myPlayer) {
				return;
			}
			int type = ModContent.ProjectileType<LongbowPrism>();
			foreach (Projectile prism in Main.ActiveProjectiles) {
				if (prism.type == type && prism.owner == p.owner && prism.Distance(p.Center) < 48f) {
					g.generation = 1;
					int[] colors = { 10, 2, 8 };
					for (int i = 0; i < 3; i++) {
						W6Shoot.Bolt(p.GetSource_FromThis(), prism.Center, p.velocity.RotatedBy((i - 1) * 0.25f), p.damage * 7 / 10, p.knockBack, p.owner, colors[i], 3);
					}
					SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = 0.4f }, prism.Center);
					return;
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RadiantWingscale>(6).AddIngredient<PrismShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class LongbowPrism : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HShard";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.timeLeft = 600;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.rotation += 0.05f;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.6f);
			if (Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), DustID.RainbowMk2, Vector2.Zero, 100, Main.hslToRgb(Main.rand.NextFloat(), 1f, 0.7f), 0.8f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.4f % 1f, 0.8f, 0.75f), 1.4f);
			return false;
		}
	}
}
