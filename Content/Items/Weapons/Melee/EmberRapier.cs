using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class EmberRapier : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 22;
			Item.knockBack = 3.5f;
			Item.useStyle = ItemUseStyleID.Rapier;
			Item.useAnimation = 11;
			Item.useTime = 11;
			Item.width = 32;
			Item.height = 32;
			Item.UseSound = SoundID.Item1;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.autoReuse = true;
			Item.noUseGraphic = true;
			Item.noMelee = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.shoot = ModContent.ProjectileType<EmberRapierProjectile>();
			Item.shootSpeed = 2.3f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Ember Rapier stab, based on ExampleMod's shortsword projectile. Every 5th hit bursts into embers.</summary>
	public class EmberRapierProjectile : ModProjectile
	{
		private const int FadeIn = 7;
		private const int FadeOut = 4;
		private const int Total = 16;
		private ref float Timer => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.Size = new Vector2(18);
			Projectile.aiStyle = -1;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.ownerHitCheck = true;
			Projectile.extraUpdates = 1;
			Projectile.timeLeft = 360;
			Projectile.hide = true;
		}

		public override void AI() {
			Player player = Main.player[Projectile.owner];
			Timer++;
			if (Timer >= Total) {
				Projectile.Kill();
				return;
			}
			player.heldProj = Projectile.whoAmI;
			Projectile.Opacity = Utils.GetLerpValue(0f, FadeIn, Timer, true) * Utils.GetLerpValue(Total, Total - FadeOut, Timer, true);
			Vector2 center = player.RotatedRelativePoint(player.MountedCenter, reverseRotation: false, addGfxOffY: false);
			Projectile.Center = center + Projectile.velocity * (Timer - 1f);
			Projectile.spriteDirection = (Vector2.Dot(Projectile.velocity, Vector2.UnitX) >= 0f).ToDirectionInt();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4 * Projectile.spriteDirection;
			DrawOffsetX = -(32 / 2 - Projectile.width / 2);
			DrawOriginOffsetY = -(32 / 2 - Projectile.height / 2);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity * 6f, 10f, ref point);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 180);
			Player owner = Main.player[Projectile.owner];
			var counter = owner.GetModPlayer<WeaponStatePlayer>();
			counter.rapierHits++;
			if (counter.rapierHits >= 5 && Projectile.owner == Main.myPlayer) {
				counter.rapierHits = 0;
				SoundEngine.PlaySound(SoundID.Item20, target.Center);
				for (int i = 0; i < 5; i++) {
					Vector2 vel = new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-7f, -3f));
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, vel, ModContent.ProjectileType<FriendlyEmber>(), (int)(Projectile.damage * 0.5f), 0f, Projectile.owner);
				}
			}
		}
	}

	/// <summary>Falling ember. The spawner sets DamageType.</summary>
	public class FriendlyEmber : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Cinderbell/HostileEmber";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.2f, 12f);
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
