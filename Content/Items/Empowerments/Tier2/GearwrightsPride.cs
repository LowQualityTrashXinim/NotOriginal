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
	/// <summary>+2% spell card damage for each level of the spell card accessories you wear (up to +30%) A level 3 accessory counts 3</summary>
	public class GearwrightsPride : Empowerment
	{
		public override int Cost => 2;

		public override void ModifyCardDamage(Player player, CardDef card, ref float mult) {
			int levels = 0;
			for (int i = 3; i < 10; i++) {
				if (player.armor[i].ModItem is SpellCards.Gear.SpellGear g) levels += g.Def.Tier;
			}
			mult *= 1f + System.Math.Min(0.3f, levels * 0.02f);
		}
	}
}
