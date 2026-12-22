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

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>While wearing the full Scrivener set: Magic hits write a letter on the enemy The 5th letter spells a word that explodes, dealing X damage to enemies within 5 tiles</summary>
	public class ScrivenerVerse : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 60f };

		readonly Dictionary<int, int> letters = new Dictionary<int, int>();

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Proc(proj) || !player.GetModPlayer<ArmorSetPlayer>().scrivenerSet || !hit.DamageType.CountsAsClass(DamageClass.Magic)) return;
			int n = (letters.TryGetValue(target.whoAmI, out int l) ? l : 0) + 1;
			if (n >= 5) {
				letters.Remove(target.whoAmI);
				Burst(player, target.Center, 5f, Scaled(60f), W5Style.Ink);
			}
			else {
				letters[target.whoAmI] = n;
			}
		}
	}
}
