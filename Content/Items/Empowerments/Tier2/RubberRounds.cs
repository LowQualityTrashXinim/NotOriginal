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
	/// <summary>Your projectiles bounce off walls once instead of breaking A bounced projectile deals +15% damage (Not minions, sentries or spears)</summary>
	public class RubberRounds : Empowerment
	{
		public override int Cost => 2;

		// The bounce itself is done by Common/GlobalProjectiles/EmpowermentShot.cs.
	}
}
