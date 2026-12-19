using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Every third thrust rides the riptide: you surge forward with the thrust, briefly untouchable.</summary>
	public class RiptideTrident : W5SpearItem
	{
		public override void SetDefaults() => Spear(72, 24, ModContent.ProjectileType<RiptideTridentProjectile>(), ItemRarityID.Yellow, Item.sellPrice(gold: 3));

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.riptideCount % 3 == 0) {
				player.velocity = velocity.SafeNormalize(Vector2.UnitX) * 12f;
				player.GiveImmuneTimeForCollisionAttack(18);
				SoundEngine.PlaySound(SoundID.Item84 with { Volume = 0.6f }, player.Center);
				for (int k = 0; k < 14; k++) {
					Dust.NewDustDirect(player.position, player.width, player.height, DustID.Water, -player.velocity.X * 0.3f, -player.velocity.Y * 0.3f, 100, default, 1.3f).noGravity = true;
				}
				Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.3f), knockback, player.whoAmI);
				return false;
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(6).AddIngredient<SirenScale>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Riptide Trident thrust. Hits open a whirlpool on the target.</summary>
	public class RiptideTridentProjectile : W5Spear
	{
		protected override float MaxReach => 100f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int type = ModContent.ProjectileType<Whirlpool>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == Projectile.owner) {
					p.Kill();
				}
			}
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, type, Projectile.damage / 3, 0f, Projectile.owner);
		}
	}
}
