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
	/// <summary>A spell card you haven't used in the last 2 minutes has a 25% shorter cooldown</summary>
	public class DeckMemory : Empowerment
	{
		public override int Cost => 2;

		readonly Dictionary<int, uint> lastUsed = new Dictionary<int, uint>();

		public override void ModifyCardCooldown(Player player, CardDef card, ref float seconds) {
			if (!lastUsed.TryGetValue(card.Index, out uint t) || Main.GameUpdateCount - t > 7200) seconds *= 0.75f;
			lastUsed[card.Index] = Main.GameUpdateCount;
		}
	}
}
