using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Casts a random earlier spell from the mod.</summary>
	public class CodexOfFirsts : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(240, 18, 18, ModContent.ProjectileType<ResonantBolt>(), 12f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item117);
			Item.width = 30;
			Item.height = 34;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 dir = velocity.SafeNormalize(Vector2.UnitX);
			(int t, float speed) = Main.rand.Next(6) switch {
				0 => (ModContent.ProjectileType<ResonantBolt>(), 11f),
				1 => (ModContent.ProjectileType<ParadoxOrb>(), 13f),
				2 => (ModContent.ProjectileType<HymnBubble>(), 7f),
				3 => (ModContent.ProjectileType<IceCrystalBolt>(), 14f),
				4 => (ModContent.ProjectileType<ChainBolt>(), 12f),
				_ => (ModContent.ProjectileType<RefractionBeam>(), 8f),
			};
			Projectile.NewProjectile(source, position, dir * speed, t, damage, knockback, player.whoAmI);
			return false;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}
