using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class VerdantWand : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.damage = 12;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 5;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item8;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<VerdantLeaf>();
			Item.shootSpeed = 8f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Verdant Wand leaf: weak homing.</summary>
	public class VerdantLeaf : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 10) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 300f, true);
				if (target != null) {
					float speed = Projectile.velocity.Length();
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.05f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 + (float)System.Math.Sin(Projectile.ai[0] * 0.3f) * 0.3f;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GrassBlades, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		/// <summary>Four leaves on one enemy within 3 seconds make it bloom: a burst of leaves, and 2 life for you.</summary>
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer || target.lifeMax <= 5 || target.friendly) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			r.leafHits++;
			r.leafTime = 180;
			if (r.leafHits >= 4) {
				r.leafHits = 0;
				Player owner = Main.player[Projectile.owner];
				owner.Heal(2);
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 50f, Projectile.damage, 1f, Projectile.owner, W5Style.Leaf, DamageClass.Magic);
			}
		}
	}
}
