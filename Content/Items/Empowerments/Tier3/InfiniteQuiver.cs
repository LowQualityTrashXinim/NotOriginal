using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;
using M = NotOriginal.Content.Items.Weapons.Melee;
using R = NotOriginal.Content.Items.Weapons.Ranged;

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>You never use up ammo Every 5th shot of an ammo weapon fires 2 extra shots</summary>
	public class InfiniteQuiver : Empowerment
	{
		public override int Cost => 3;

		int shots;

		public override bool CanConsumeAmmo(Player player, Item weapon, Item ammo) => false;

		public override void OnShoot(Player player, Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (item.useAmmo <= 0 || item.channel || ++shots % 5 != 0) return;
			for (int i = -1; i <= 1; i += 2) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.1f), type, damage, knockback, player.whoAmI);
			}
		}
	}
}
