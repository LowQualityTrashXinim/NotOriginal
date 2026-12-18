using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// Every shot looses 3 to 5 random arrows from the bows that came after it. Each of those arrows that hits calls two more
	/// random arrows down from the sky onto the target (the sky arrows don't call more).
	/// </summary>
	public class PrimordialBow : ModItem, IAmmoHooks
	{
		private static int[] Arrows => new[] {
			ModContent.ProjectileType<SplinterArrow>(), ModContent.ProjectileType<SonicArrow>(), ModContent.ProjectileType<HailArrow>(),
			ModContent.ProjectileType<InkQuill>(), ModContent.ProjectileType<EchoArrow>(), ModContent.ProjectileType<MirageArrow>(),
		};

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 60;
			Item.damage = 150;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 16;
			Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 15f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int[] arrows = Arrows;
			int count = 3 + (Main.rand.NextBool() ? 1 : 0) + (Main.rand.NextBool(4) ? 1 : 0);
			for (int i = 0; i < count; i++) {
				float spread = (i - (count - 1) / 2f) * 0.07f;
				Projectile.NewProjectile(source, position, velocity.RotatedBy(spread) * Main.rand.NextFloat(0.92f, 1.05f), arrows[Main.rand.Next(arrows.Length)], damage, knockback, player.whoAmI);
			}
			return false;
		}

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			if (p.owner != Main.myPlayer) {
				return;
			}
			int[] arrows = Arrows;
			for (int i = 0; i < 2; i++) {
				Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-140f, 140f), -620f);
				Vector2 v = (target.Center - from).SafeNormalize(Vector2.UnitY) * 17f;
				Projectile s = Projectile.NewProjectileDirect(p.GetSource_FromThis(), from, v, arrows[Main.rand.Next(arrows.Length)], p.damage / 2, p.knockBack, p.owner);
				s.DamageType = DamageClass.Ranged;
				s.tileCollide = false;
				s.timeLeft = 60;
			}
			for (int i = 0; i < 4; i++) {
				Dust.NewDustPerfect(target.Center - new Vector2(0, 40f), DustID.RainbowMk2, new Vector2(Main.rand.NextFloat(-1f, 1f), -3f), 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.8f), 1.1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}
