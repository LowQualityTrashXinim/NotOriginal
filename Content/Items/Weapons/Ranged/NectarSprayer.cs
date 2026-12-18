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
	/// <summary>Gel ammo, short-range spray. Coats enemies (+15% ranged damage from you, 3 s). Floor hits leave healing puddles (cap 3).</summary>
	public class NectarSprayer : W5Gun
	{
		public override void SetDefaults() {
			Gun(40, 6, AmmoID.Gel, 7f, ItemRarityID.Yellow, Item.sellPrice(gold: 6), SoundID.Item34, 50, 22);
			Item.shoot = ModContent.ProjectileType<NectarSpray>();
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => player.itemAnimation >= player.itemAnimationMax - 2 && Main.rand.NextBool(3);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<NectarSpray>();
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class NectarSpray : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 32;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.12f;
			for (int i = 0; i < 2; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Honey2, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Wave7NPC.Of(target).nectar = 180;

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(6) && WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Center.Y - 8f, out float gy)) {
				int type = ModContent.ProjectileType<NectarPuddle>();
				R2.Cap(Projectile.owner, type, 3);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(Projectile.Center.X, gy - 5f), Vector2.Zero, type, 0, 0f, Projectile.owner);
			}
			return true;
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>Nectar Sprayer puddle: heals its owner 1 life every 20 ticks while they stand in it (5 s).</summary>
	public class NectarPuddle : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Ranged/SapPuddle";

		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 12;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			Player owner = Main.player[Projectile.owner];
			if (owner.Hitbox.Intersects(Projectile.Hitbox.Modified(0, -16, 0, 16)) && ++Projectile.localAI[0] % 20 == 0 && Projectile.owner == Main.myPlayer) {
				owner.Heal(1);
			}
		}

		public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(255, 220, 140)) * Projectile.Opacity;
	}
}
