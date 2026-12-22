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
	/// <summary>While wearing the full Prism set: +5 defense for each damage class you hit with in the last 4s (melee, ranged, magic, summon)</summary>
	public class PrismSpectrum : Empowerment
	{
		public override int Cost => 2;

		readonly uint[] lastHit = new uint[4];

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			DamageClass[] classes = { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon };
			for (int i = 0; i < 4; i++) {
				if (hit.DamageType.CountsAsClass(classes[i])) lastHit[i] = Main.GameUpdateCount;
			}
		}

		public override void UpdateEmpowered(Player player) {
			if (!player.GetModPlayer<ArmorSetPlayer>().prismSet) return;
			foreach (uint t in lastHit) {
				if (t > 0 && Main.GameUpdateCount - t <= 240) player.statDefense += 5;
			}
		}
	}
}
