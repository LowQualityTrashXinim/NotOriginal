using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class SentryStaff : ModItem
	{
		protected virtual bool PlaceInAir => false;

		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 spot;
			if (PlaceInAir) {
				spot = Main.MouseWorld;
				player.LimitPointToPlayerReachableArea(ref spot);
			}
			else {
				player.FindSentryRestingSpot(type, out int worldX, out int worldY, out int _);
				spot = new Vector2(worldX, worldY - ContentSamples.ProjectilesByType[type].height / 2);
			}
			Projectile.NewProjectileDirect(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
			player.UpdateMaxTurrets();
			return false;
		}
	}
}
