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

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>Killing an enemy with an ammo weapon has a 1 in 4 chance to drop 5 of the ammo you are using</summary>
	public class ScrapCollector : Empowerment
	{
		public override void OnKill(Player player, NPC target) {
			Item held = player.HeldItem;
			if (held.useAmmo <= 0 || !Main.rand.NextBool(4)) return;
			Item ammo = player.ChooseAmmo(held);
			if (ammo != null && !ammo.IsAir) Item.NewItem(target.GetSource_Loot(), target.Hitbox, ammo.type, 5);
		}
	}
}
