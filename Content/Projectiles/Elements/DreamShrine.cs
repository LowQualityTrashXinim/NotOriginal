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
	/// <summary>Dreamseed Codex's burst: a dream of 15 seconds that raises your Mastery and hastens the seeds.</summary>
	public class DreamShrine : ArmEntity
	{
		public const float Radius = 17f;
		protected override int Life => 900;

		protected override void Step(Player p, int t) {
			if (t == 1 && Star(1)) Projectile.timeLeft += 300;
			Projectile.rotation += 0.015f;
			Edge(Radius, 4);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Inside(p, Radius)) e.mastery += 100f;
		}
	}
}
