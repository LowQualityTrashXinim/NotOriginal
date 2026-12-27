using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Newmoon Lullaby's burst: 20 seconds of moonlight. Moonlit reactions are much stronger inside.</summary>
	public class MoonDomain : ArmEntity
	{
		public const float Radius = 18f;
		protected override int Life => 1200;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) => Edge(Radius, 4);

		public override void Support(Player p, ElementPlayer e) {
			if (Inside(p, Radius)) e.moonBoost += Star(6) ? 0.9f : 0.5f;
		}
	}
}
