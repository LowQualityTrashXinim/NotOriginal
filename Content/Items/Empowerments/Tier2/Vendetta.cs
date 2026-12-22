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
	/// <summary>Each hit a boss lands on you gives +1% damage against that boss (up to +25%) Resets when the boss is gone</summary>
	public class Vendetta : Empowerment
	{
		public override int Cost => 2;

		readonly Dictionary<int, int> grudges = new Dictionary<int, int>();

		public override void OnHurt(Player player, Player.HurtInfo info) {
			int i = info.DamageSource.SourceNPCIndex;
			if (i < 0 || !Main.npc[i].boss) {
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.boss) {
						i = n.whoAmI;
						break;
					}
				}
			}
			if (i >= 0 && Main.npc[i].boss) grudges[i] = System.Math.Min(25, (grudges.TryGetValue(i, out int g) ? g : 0) + 1);
		}

		public override void PostUpdate(Player player) {
			if (Main.GameUpdateCount % 60 != 0) return;
			foreach (int i in new List<int>(grudges.Keys)) {
				if (!Main.npc[i].active || !Main.npc[i].boss) grudges.Remove(i);
			}
		}

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			int i = target.realLife >= 0 ? target.realLife : target.whoAmI;
			if (grudges.TryGetValue(i, out int g)) modifiers.FinalDamage *= 1f + g * 0.01f;
		}
	}
}
