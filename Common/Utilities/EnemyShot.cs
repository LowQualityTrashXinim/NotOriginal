using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Utilities
{
	/// <summary>An enemy's ranged attack. Damage is the Normal-mode damage it should deal.</summary>
	public readonly struct EnemyShot
	{
		public readonly int Color, Damage, Rate, Count, Behaviour;
		public readonly float Speed, Spread;
		public readonly bool Shard;

		public EnemyShot(int color, int damage, int rate, float speed, int count = 1, float spread = 0f, int behaviour = 0, bool shard = false) {
			Color = color;
			Damage = damage;
			Rate = rate;
			Speed = speed;
			Count = count;
			Spread = spread;
			Behaviour = behaviour;
			Shard = shard;
		}
	}
}
