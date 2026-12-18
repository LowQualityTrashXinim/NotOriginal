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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Channel: a sun follows the cursor, growing (1x → 3x) over 2 s. Release: it falls and bursts (100% → 300%).</summary>
	public class SunDiscScepter : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() {
			Defaults(80, 20, 20, ModContent.ProjectileType<RisingSun>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), SoundID.Item73);
			Item.channel = true;
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Sun Disc sun. localAI[0] = growth ticks; ai[0] = 1 once released (falling).</summary>
	public class RisingSun : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		private float Grow => Math.Min(1f, Projectile.localAI[0] / 120f);

		public override bool? CanDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.ai[0] == 0f) {
				if (!owner.channel || owner.dead) {
					Projectile.ai[0] = 1f;
					Projectile.tileCollide = true;
					Projectile.velocity = new Vector2(0, 6f);
					Projectile.timeLeft = 90;
					Projectile.netUpdate = true;
					return;
				}
				owner.itemTime = owner.itemAnimation = 2;
				Projectile.localAI[0]++;
				Vector2 cursor = W7.Cursor(Projectile);
				Projectile.Center = Vector2.Lerp(Projectile.Center, cursor - new Vector2(0, 40f), Projectile.localAI[0] < 2 ? 1f : 0.2f);
			}
			else {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.6f, 18f);
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.CanBeChasedBy() && n.Hitbox.Intersects(Projectile.Hitbox)) {
						Projectile.Kill();
						return;
					}
				}
			}
			Projectile.scale = 1f + Grow * 2f;
			Lighting.AddLight(Projectile.Center, 1f * Projectile.scale, 0.8f * Projectile.scale, 0.3f);
			Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(12f, 12f) * Projectile.scale, DustID.SolarFlare, Vector2.Zero, 100, default, 1f).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[0] != 1f) {
				return;
			}
			SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f + Grow * 110f, (int)(Projectile.damage * (1f + Grow * 2f)), 8f, Projectile.owner, W5Style.Light, DamageClass.Magic);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 220, 110), 1.3f);
			return false;
		}
	}
}
