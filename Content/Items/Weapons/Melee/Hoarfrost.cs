using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Hoarfrost : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.Yoyo[Type] = true;
			ItemID.Sets.GamepadExtraRange[Type] = 15;
			ItemID.Sets.GamepadSmartQuickReach[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 25;
			Item.useAnimation = 25;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.UseSound = SoundID.Item1;
			Item.damage = 56;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.knockBack = 3f;
			Item.channel = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 5);
			Item.shoot = ModContent.ProjectileType<HoarfrostYoyo>();
			Item.shootSpeed = 16f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Hoarfrost yoyo. Hangs icicles in the air as it spins.</summary>
	public class HoarfrostYoyo : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 10f;
			ProjectileID.Sets.YoyosMaximumRange[Type] = 260f;
			ProjectileID.Sets.YoyosTopSpeed[Type] = 14f;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.aiStyle = ProjAIStyleID.Yoyo;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
		}

		public override void PostAI() {
			Projectile.localAI[1]++;
			int icicle = ModContent.ProjectileType<HangingIcicle>();
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[1] % 30 == 0 && Main.player[Projectile.owner].ownedProjectileCounts[icicle] < 6) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, icicle, (int)(Projectile.damage * 0.8f), 1f, Projectile.owner);
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.7f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 90);
	}

	/// <summary>An icicle hanging in the air. Drops when an enemy passes beneath it. ai[0] = 1 once falling.</summary>
	public class HangingIcicle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override bool? CanDamage() => Projectile.ai[0] == 1f ? null : false;

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Math.Min(1f, (300 - Projectile.timeLeft) / 10f);
				if (Projectile.owner == Main.myPlayer) {
					foreach (NPC npc in Main.ActiveNPCs) {
						if (npc.CanBeChasedBy() && Math.Abs(npc.Center.X - Projectile.Center.X) < npc.width / 2f + 10f
							&& npc.Center.Y > Projectile.Center.Y && npc.Center.Y - Projectile.Center.Y < 320f) {
							Projectile.ai[0] = 1f;
							Projectile.timeLeft = 60;
							Projectile.netUpdate = true;
							break;
						}
					}
				}
			}
			else {
				Projectile.tileCollide = true;
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.8f, 18f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 120);

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.35f }, Projectile.Center);
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Ice).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f) * Projectile.Opacity;
	}
}
