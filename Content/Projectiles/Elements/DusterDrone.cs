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
	/// <summary>Housekeeper's Storm Pole's skill: a brass helper that sweeps enemies with lightning for 20 seconds.</summary>
	public class DusterDrone : ArmEntity
	{
		protected override int Life => 1200;
		public void Recall(Vector2 at) {
			Projectile.timeLeft = Life;
			Projectile.Center = at;
		}

		protected override void Step(Player p, int t) {
			Follow(p, 44f, -50f, 0.09f);
			var near = Near(Projectile.Center, 32f);
			if (t % 100 != 0 || near.Count == 0 || !Mine) return;
			NPC n = near[0];
			Arms.Beam(Projectile, Projectile.Center, n.Center, 0.7f, true);
			if (ElementNPC.Of(n).charged > 0) BlastAt(n.Center, 4f, 0.4f, 1f, false);
			SoundEngine.PlaySound(SoundID.Item94 with { Volume = 0.35f }, n.Center);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(1)) e.moonBoost += 0.3f;
		}
	}
}
