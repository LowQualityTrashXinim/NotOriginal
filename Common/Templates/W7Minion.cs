using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Templates
{
	/// <summary>Wave 7 flying minion loop: stay alive, idle behind the owner, and call <see cref="Attack"/> when there's a target.</summary>
	public abstract class W7Minion : FloatingMinion
	{
		protected virtual float Range => 700f;
		protected virtual float IdleSpeed => 10f;
		protected NPC Target { get; private set; }

		/// <summary>Ticks since the last attack (reset it yourself).</summary>
		protected ref float Timer => ref Projectile.ai[0];

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner);
			KeepTidy(owner, idle);
			Target = PickTarget(owner);
			Timer++;
			if (Target == null) {
				Idle(owner, idle);
			}
			else {
				Attack(owner, Target);
			}
			Animate();
		}

		/// <summary>Chooses what to attack this tick (default: the commanded target, else the nearest enemy in range).</summary>
		protected virtual NPC PickTarget(Player owner) => FindTarget(owner, Range);

		protected virtual void Idle(Player owner, Vector2 idle) {
			MoveTowards(idle, IdleSpeed, 20f);
			if (Vector2.Distance(idle, Projectile.Center) < 24f) {
				Projectile.velocity *= 0.9f;
			}
			Projectile.alpha = 0;
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			if (Math.Abs(Projectile.velocity.X) > 0.2f) {
				Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			}
		}

		protected abstract void Attack(Player owner, NPC target);

		protected virtual void Animate() {
			int frames = Main.projFrames[Type];
			if (frames > 1 && ++Projectile.frameCounter > 5) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % frames;
			}
		}

		/// <summary>Fires a projectile from the minion (owner's client only), carrying minion damage.</summary>
		protected Projectile Fire(Vector2 velocity, int type, float damageMult = 1f, float ai0 = 0f, float ai1 = 0f) {
			if (Projectile.owner != Main.myPlayer) {
				return null;
			}
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, velocity, type, (int)(Projectile.damage * damageMult), Projectile.knockBack, Projectile.owner, ai0, ai1);
			p.DamageType = DamageClass.Summon;
			return p;
		}
	}
}
