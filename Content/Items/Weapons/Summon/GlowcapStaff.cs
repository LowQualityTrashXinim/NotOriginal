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
	public class GlowcapStaff : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 11;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<GlowcapBuff>();
			Item.shoot = ModContent.ProjectileType<GlowcapMinion>();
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
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class GlowcapBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<GlowcapMinion>();
	}

	/// <summary>Glowcap Staff minion: a floating mushroom that shoots spores.</summary>
	public class GlowcapMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<GlowcapBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 24;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 56f, 32f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			if (target != null) {
				MoveTowards(target.Center + new Vector2(Projectile.Center.X < target.Center.X ? -150 : 150, -110), 7f, 20f);
				Projectile.ai[0]++;
				if (Projectile.ai[0] >= 38) {
					Projectile.ai[0] = 0;
					if (Main.myPlayer == Projectile.owner) {
						Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 9f;
						Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, vel,
							ModContent.ProjectileType<FriendlySpore>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
						p.DamageType = DamageClass.Summon;
					}
					SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.4f, Pitch = -0.3f }, Projectile.Center);
				}
			}
			else {
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 12f : 5f, dist > 600 ? 40f : 25f);
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			if (++Projectile.frameCounter >= 8) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}
			Lighting.AddLight(Projectile.Center, 0.05f, 0.2f, 0.45f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f);
	}
}
