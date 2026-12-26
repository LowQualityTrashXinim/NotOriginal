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
	/// <summary>Bedrock Contract's burst: a great rock from the sky. What it hits turns to stone for 4 seconds.</summary>
	public class FallingStone : ArmEntity
	{
		protected override int Life => 90;
		protected override int Size => 96;
		protected override bool Bob => false;
		/// <summary>Height at which it lands.</summary>
		public float ground;

		protected override void Step(Player p, int t) {
			Projectile.rotation += 0.03f;
			for (int i = 0; i < 3; i++) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(44f, 44f), DustID.GoldCoin, -Projectile.velocity * 0.1f, 0, default, 1.4f).noGravity = true;
			if (Projectile.Center.Y >= ground) Projectile.Kill();
		}

		public override void OnKill(int timeLeft) {
			float reach = Star(4) ? 17f : 14f;
			Blast(reach, 6f, 6f);
			foreach (NPC n in Near(Projectile.Center, reach)) {
				if (!n.boss) n.GetGlobalNPC<Common.Systems.CardNPC>().root = Star(4) ? 360 : 240;
			}
			SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
			Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(Projectile.Center, Vector2.UnitY, 14f, 8f, 26, 1400f, "FallingStone"));
		}
	}
}
