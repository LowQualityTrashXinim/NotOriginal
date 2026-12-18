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
	public class ConductorsBaton : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 85;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<ChoristerBuff>();
			Item.shoot = ModContent.ProjectileType<ChoristerMinion>();
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer).originalDamage = Item.damage;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient(ItemID.FragmentStardust, 10)
				.AddIngredient<ArchiveFragment>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class ChoristerBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ChoristerMinion>();
	}

	/// <summary>Conductor's Baton minion: a singing echo that fires piercing sound notes.</summary>
	public class ChoristerMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ChoristerBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 30;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 70f, 34f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 1000f);
			if (target != null) {
				float angle = Main.GameUpdateCount * 0.03f + Projectile.minionPos * 1.3f;
				MoveTowards(target.Center + angle.ToRotationVector2() * 220f, 16f, 15f);
				Projectile.ai[0]++;
				if (Projectile.ai[0] >= 24) {
					Projectile.ai[0] = 0;
					if (Main.myPlayer == Projectile.owner) {
						Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 13f;
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
							ModContent.ProjectileType<SonicNote>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
					}
					SoundEngine.PlaySound(SoundID.Item26 with { Volume = 0.3f, Pitch = Main.rand.NextFloat(-0.2f, 0.6f) }, Projectile.Center);
				}
			}
			else {
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 18f : 8f, 18f);
			}
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}
			Lighting.AddLight(Projectile.Center, 0.4f, 0.35f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * 0.9f;
	}
}
