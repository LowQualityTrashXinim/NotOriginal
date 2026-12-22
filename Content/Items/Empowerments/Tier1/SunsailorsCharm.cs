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
	/// <summary>Sunbarge Bow sun arrows inflict Daybroken for 3s</summary>
	public class SunsailorsCharm : Empowerment
	{
		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Is<R.SunbargeArrow>(proj)) target.AddBuff(BuffID.Daybreak, 180);
		}
	}
}
