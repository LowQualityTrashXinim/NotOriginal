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
	/// <summary>Severed Crane's burst: 12 seconds of still, cold air. Enemies inside lose half their defense, and your Ice grows.</summary>
	public class QuietRite : ArmEntity
	{
		public const float Radius = 13f;
		protected override int Life => 720;

		protected override void Step(Player p, int t) {
			if (t == 1 && Star(2)) Projectile.timeLeft += 360;
			Projectile.rotation += 0.01f;
			Edge(Radius, 4);
			if (t % 45 != 0) return;
			Blast(Radius, 0.35f, 0f, t % 135 == 0);
			foreach (NPC n in Near(Projectile.Center, Radius)) ElementNPC.Of(n).brittle = Math.Max(ElementNPC.Of(n).brittle, 60);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Inside(p, Radius)) e.element[(int)Element.Ice] += Star(2) ? 0.3f : 0.15f;
		}
	}
}
