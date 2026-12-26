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
	/// <summary>Westwind Oath's burst: 10 seconds of healing and safety, and wind cuts whatever crosses its edge.</summary>
	public class BreezeField : ArmEntity
	{
		public const float Radius = 11f;
		protected override int Life => 600;
		readonly System.Collections.Generic.HashSet<int> inside = new();

		protected override void Step(Player p, int t) {
			Edge(Radius, 4);
			if (p.Distance(Projectile.Center) < Radius * 16f && t % 60 == 0) p.GetModPlayer<ElementPlayer>().Heal(p.statLifeMax2 * 0.015f);
			if (t % 10 != 0) return;
			foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy()) continue;
				bool now = n.Distance(Projectile.Center) < Radius * 16f;
				if (now ? inside.Add(n.whoAmI) : inside.Remove(n.whoAmI)) BlastAt(n.Center, 1.5f, 0.8f, 4f);
			}
		}
	}
}
