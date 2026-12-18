using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class GyroDroneStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 40;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<GyroDroneBuff>();
			Item.shoot = ModContent.ProjectileType<GyroDrone>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class GyroDroneBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<GyroDrone>();
	}

	/// <summary>Gyro Drone: orbits its owner and fires lasers.</summary>
	public class GyroDrone : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<GyroDroneBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 18;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Projectile.ai[0]++;
			float angle = Projectile.ai[0] * 0.04f + Projectile.minionPos * 1.1f;
			Vector2 spot = owner.Center + angle.ToRotationVector2() * new Vector2(90f, 50f) + new Vector2(0, -40f);
			MoveTowards(spot, 16f, 8f);
			NPC target = FindTarget(owner, 750f);
			if (target != null && Projectile.ai[0] % 25 == 0 && Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f,
					ModContent.ProjectileType<DroneLaser>(), Projectile.damage, 1f, Projectile.owner);
				SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.3f }, Projectile.Center);
			}
			Projectile.frame = (int)(Projectile.ai[0] / 3) % 2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.2f, 0.2f);
		}
	}

	public class DroneLaser : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Ranged/AstrolabeShot";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionShot[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 110, 110);
	}
}
