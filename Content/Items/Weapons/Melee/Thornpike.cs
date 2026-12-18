using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Thornpike : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.SkipsInitialUseSound[Type] = true;
			ItemID.Sets.Spears[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 40);
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 26;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.damage = 14;
			Item.knockBack = 5f;
			Item.noUseGraphic = true;
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = true;
			Item.shootSpeed = 3.5f;
			Item.shoot = ModContent.ProjectileType<ThornpikeProjectile>();
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool? UseItem(Player player) {
			if (!Main.dedServ && Item.UseSound.HasValue) {
				SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
			}
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(12).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Thornpike's thrust. Same movement as ExampleMod's spear.</summary>
	public class ThornpikeProjectile : ModProjectile
	{
		private const float HoldoutRangeMin = 24f;
		private const float HoldoutRangeMax = 84f;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			int duration = player.itemAnimationMax;
			player.heldProj = Projectile.whoAmI;
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}
			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			float half = duration * 0.5f;
			float progress = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, progress);
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f));
			if (!Main.dedServ && Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0, 0, 100, default, 0.8f).noGravity = true;
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 180);
		}

		/// <summary>Tipper: hits near the full reach of the thrust deal 50% more.</summary>
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			Player player = Main.player[Projectile.owner];
			if (Vector2.Distance(player.MountedCenter, target.Hitbox.ClosestPointInRect(player.MountedCenter)) > 60f) {
				modifiers.SourceDamage *= 1.5f;
				for (int i = 0; i < 6; i++) {
					Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(player.MountedCenter), DustID.GreenFairy, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.1f).noGravity = true;
				}
			}
		}
	}
}
