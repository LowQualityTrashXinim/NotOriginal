using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class PineconeSentryStaff : SentryStaff
	{
		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.damage = 9;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<PineSentry>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.Acorn, 5).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Pinecone Sentry: a little tree that lobs pinecones at enemies.</summary>
	public class PineSentry : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 44;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 10f);
			Projectile.ai[0]++;
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (target != null && Projectile.ai[0] >= 50) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					// Lob: reach the target in ~40 ticks under 0.3 gravity.
					Vector2 from = Projectile.Top;
					Vector2 d = target.Center - from;
					Vector2 vel = new Vector2(d.X / 40f, d.Y / 40f - 0.5f * 0.3f * 40f);
					bool cluster = ++Projectile.localAI[1] % 5 == 0;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, vel, ModContent.ProjectileType<Pinecone>(), cluster ? Projectile.damage * 2 : Projectile.damage, 2f,
						Projectile.owner, cluster ? 1 : 0);
				}
			}
		}
	}

	public class Pinecone : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.3f;
			Projectile.rotation += 0.2f;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.scale = 1.5f;
			}
		}

		public override void OnKill(int timeLeft) {
			// A cluster cone (ai[0] = 1) bursts into four small cones.
			if (Projectile.ai[0] == 1 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 4; i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(-3f + i * 2f, -5f), Type, Projectile.damage / 3, 1f, Projectile.owner);
					p.scale = 0.8f;
				}
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture);
			}
		}
	}
}
