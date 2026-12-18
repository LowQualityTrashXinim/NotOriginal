using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class SproutlingStaff : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 8;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(silver: 50);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<SproutlingBuff>();
			Item.shoot = ModContent.ProjectileType<SproutlingMinion>();
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
			projectile.originalDamage = Item.damage;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Heartwood>(14)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}

	public class SproutlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<SproutlingMinion>();
	}

	/// <summary>Sproutling Staff minion: a little sapling that floats behind you and spits seeds.</summary>
	public class SproutlingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<SproutlingBuff>();
		private ref float ShootTimer => ref Projectile.ai[0];

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 26;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 600f);

			if (target != null) {
				// Hover a little above and to the side of the target and shoot at it.
				Vector2 spot = target.Center + new Vector2(Projectile.Center.X < target.Center.X ? -160 : 160, -90);
				MoveTowards(spot, 7f, 20f);
				ShootTimer++;
				if (ShootTimer >= 45) {
					ShootTimer = 0;
					if (Main.myPlayer == Projectile.owner) {
						Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f;
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
							ModContent.ProjectileType<SproutSeed>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
					}
					SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.5f }, Projectile.Center);
				}
				Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
			}
			else {
				ShootTimer = 0;
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 12f : 5f, dist > 600 ? 40f : 25f);
				Projectile.spriteDirection = owner.direction;
			}

			Projectile.rotation = Projectile.velocity.X * 0.04f;
			if (++Projectile.frameCounter >= 8) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
			}
			Lighting.AddLight(Projectile.Center, 0.1f, 0.25f, 0.08f);
		}
	}
}
