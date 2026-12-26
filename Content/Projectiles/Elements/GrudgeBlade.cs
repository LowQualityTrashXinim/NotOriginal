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
	/// <summary>Winter's Grudge's burst: a blade of light over you that stores every hit you land for 7 seconds, then falls.</summary>
	public class GrudgeBlade : ArmEntity
	{
		protected override int Life => 420;
		public int stored;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center - new Vector2(p.direction * 26f, 58f);
			Projectile.scale = 0.8f + 0.02f * stored;
		}

		public override void OnKill(int timeLeft) {
			if (!Mine) return;
			Arms.Blast(Owner, Owner.Center, 11f, Tag, 3f + 0.35f * stored, Element.None, Attack.Burst, 9f);
			for (int i = 0; i < 40; i++) Dust.NewDustPerfect(Owner.Center, DustID.IceTorch, Main.rand.NextVector2CircularEdge(12f, 12f), 0, default, 2f).noGravity = true;
			SoundEngine.PlaySound(SoundID.Item122, Owner.Center);
		}
	}
}
