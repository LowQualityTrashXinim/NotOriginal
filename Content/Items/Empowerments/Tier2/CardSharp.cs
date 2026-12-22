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
	/// <summary>Using a spell card gives your weapons +10% damage for 6s</summary>
	public class CardSharp : Empowerment
	{
		public override int Cost => 2;

		int timer;

		public override void OnCardCast(Player player, CardDef card) => timer = 360;

		public override void PostUpdate(Player player) {
			if (timer > 0) timer--;
		}

		public override void ModifyWeaponDamage(Player player, Item item, ref StatModifier damage) {
			if (timer > 0 && item.ModItem is not SpellCard) damage += 0.1f;
		}
	}
}
