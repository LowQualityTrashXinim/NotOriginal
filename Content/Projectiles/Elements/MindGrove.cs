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
	/// <summary>Thicket Warden's skill: 8 seconds of drowsy flowers that slow what walks in.</summary>
	public class MindGrove : ArmEntity
	{
		public const float Radius = 9f;
		protected override int Life => 480;

		protected override void Step(Player p, int t) {
			Edge(Radius, 3);
			foreach (NPC n in Near(Projectile.Center, Radius)) if (!n.boss) n.velocity *= 0.92f;
			if (t % 90 == 0) Blast(Radius, 0.3f, 0f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(2) && Near(Projectile.Center, Radius).Count > 0) e.element[(int)Element.Grass] += 0.2f;
		}
	}
}
