using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Stacking damage over time, the Debuffer's main damage. Every stack deals damage each second, up to 10 stacks a kind:
	///   Bleed: 50% more while the enemy moves
	///   Burn: when the enemy dies, half its stacks jump to enemies within 12 tiles
	///   Toxin: up to 20 stacks, and lasts longer
	///   Frost: less damage, but each stack slows non-boss enemies by 4%
	///   Shock: each second, half its damage also hits another enemy within 14 tiles
	///   Rot: less damage, but each stack takes 2 defense and 1% of the enemy's contact damage
	///   Hex: deals nothing until it runs out, then everything at once and half again
	/// </summary>
	public enum Affliction { Bleed, Burn, Toxin, Frost, Shock, Rot, Hex, Count }

	public class AfflictionNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		const int Kinds = (int)Affliction.Count;
		// Made on first use: most enemies never get an affliction.
		int[] stacks, time;
		float[] power;
		float stored;
		int owner = -1;

		public static readonly Color[] Colors = {
			new(225, 45, 60), new(255, 140, 40), new(120, 215, 60), new(140, 215, 255), new(255, 235, 90), new(150, 120, 70), new(185, 90, 255),
		};

		public int Stacks(Affliction k) => stacks == null ? 0 : stacks[(int)k];

		public int Total {
			get {
				if (stacks == null) return 0;
				int n = 0;
				foreach (int s in stacks) n += s;
				return n;
			}
		}

		/// <summary>How many different afflictions are on it.</summary>
		public int Different {
			get {
				if (stacks == null) return 0;
				int n = 0;
				foreach (int s in stacks) if (s > 0) n++;
				return n;
			}
		}

		/// <summary>Worm segments share one body: afflictions always sit on the head, so long worms aren't hit dozens of times over.</summary>
		public static NPC Body(NPC n) => n.realLife >= 0 && n.realLife < Main.maxNPCs && Main.npc[n.realLife].active ? Main.npc[n.realLife] : n;
		public static AfflictionNPC Of(NPC n) => Body(n).GetGlobalNPC<AfflictionNPC>();

		static float Share(Affliction k) => k is Affliction.Frost or Affliction.Rot ? 0.6f : 1f;

		/// <summary>perStack: damage a second for each stack.</summary>
		public void Add(NPC npc, Player p, Affliction kind, int count, float perStack) {
			if (npc.immortal || npc.friendly || npc.dontTakeDamage || !npc.active) return;
			stacks ??= new int[Kinds];
			time ??= new int[Kinds];
			power ??= new float[Kinds];
			StylePlayer s = p.GetModPlayer<StylePlayer>();
			int k = (int)kind;
			int cap = (kind == Affliction.Toxin ? 20 : 10) + s.stacks;
			stacks[k] = Math.Max(stacks[k], Math.Min(cap, stacks[k] + count));
			power[k] = Math.Max(power[k], perStack * Share(kind));
			float ticks = (kind == Affliction.Toxin ? 480f : 300f) * (1f + s.lasting);
			time[k] = Math.Max(time[k], (int)p.ModPlayerStats().DebuffTime.ApplyTo(ticks));
			owner = p.whoAmI;
			npc.ApplyInteraction(p.whoAmI);
		}

		/// <summary>Damage a second from one kind right now.</summary>
		float Rate(NPC npc, int k) {
			float rate = stacks[k] * power[k];
			if (k == (int)Affliction.Bleed && npc.velocity.LengthSquared() > 1f) rate *= 1.5f;
			return rate;
		}

		public override void PostAI(NPC npc) {
			if (stacks == null) return;
			for (int k = 0; k < Kinds; k++) {
				if (stacks[k] <= 0) continue;
				if (k == (int)Affliction.Hex) stored += Rate(npc, k) / 60f;
				if (--time[k] > 0) continue;
				stacks[k] = 0;
				power[k] = 0f;
				if (k == (int)Affliction.Hex) Curse(npc);
			}
			int frost = stacks[(int)Affliction.Frost];
			if (frost > 0 && !npc.boss && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type]) npc.position -= npc.velocity * Math.Min(0.6f, 0.04f * frost);
			if (stacks[(int)Affliction.Shock] > 0 && Main.GameUpdateCount % 60 == npc.whoAmI % 60) Jolt(npc);
		}

		void Curse(NPC npc) {
			int damage = (int)(stored * 1.5f);
			stored = 0f;
			if (damage > 0) Hurt(npc, damage);
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(npc.Center, DustID.PurpleTorch, Main.rand.NextVector2CircularEdge(5f, 5f), 0, default, 1.6f).noGravity = true;
		}

		void Jolt(NPC npc) {
			foreach (NPC n in SpellGearPlayer.Near(npc.Center, 14f, npc.whoAmI)) {
				Hurt(n, (int)(Rate(npc, (int)Affliction.Shock) * 0.5f));
				for (int i = 0; i < 12; i++) Dust.NewDustPerfect(Vector2.Lerp(npc.Center, n.Center, i / 12f), DustID.Electric, Vector2.Zero, 0, default, 0.7f).noGravity = true;
				break;
			}
		}

		void Hurt(NPC n, int damage) {
			if (owner != Main.myPlayer || damage <= 0 || !n.active || n.dontTakeDamage) return;
			Player p = Main.player[owner];
			p.StrikeNPCDirect(n, n.CalculateHitInfo(damage, 0, false, 0f, DamageClass.Generic));
		}

		/// <summary>Sets every affliction off at once: a share of all the damage they had left, and they are used up. Returns the damage.</summary>
		public int Detonate(NPC npc, float share) {
			if (stacks == null) return 0;
			float left = stored * 1.5f;
			for (int k = 0; k < Kinds; k++) {
				left += Rate(npc, k) * time[k] / 60f * (k == (int)Affliction.Hex ? 1.5f : 1f);
				stacks[k] = time[k] = 0;
				power[k] = 0f;
			}
			stored = 0f;
			int damage = (int)(left * share);
			Hurt(npc, damage);
			return damage;
		}

		/// <summary>Gives a share of this enemy's stacks to others nearby.</summary>
		public void Spread(NPC npc, Player p, float tiles, float share, Affliction? only = null) {
			if (stacks == null) return;
			foreach (NPC n in SpellGearPlayer.Near(npc.Center, tiles, npc.whoAmI)) {
				for (int k = 0; k < Kinds; k++) {
					int give = (int)Math.Ceiling(stacks[k] * share);
					if (give > 0 && (only == null || (int)only == k)) Of(n).Add(Body(n), p, (Affliction)k, give, power[k] / Share((Affliction)k));
				}
			}
		}

		public override void UpdateLifeRegen(NPC npc, ref int damage) {
			if (stacks == null) return;
			float rate = 0f;
			for (int k = 0; k < Kinds; k++) if (k != (int)Affliction.Hex) rate += Rate(npc, k);
			if (rate < 1f) return;
			if (npc.lifeRegen > 0) npc.lifeRegen = 0;
			npc.lifeRegen -= (int)(rate * 2f);
			damage = Math.Max(damage, Math.Max(1, (int)(rate / 4f)));
		}

		public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
			int rot = Of(npc).Stacks(Affliction.Rot);
			if (rot > 0) modifiers.Defense.Flat -= 2 * rot;
		}

		public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
			int rot = Of(npc).Stacks(Affliction.Rot);
			if (rot > 0) modifiers.SourceDamage *= 1f - 0.01f * rot;
		}

		public override void OnKill(NPC npc) {
			if (npc.lastInteraction >= Main.maxPlayers || npc.CountsAsACritter || npc.SpawnedFromStatue || npc.lifeMax <= 5) return;
			Player p = Main.player[npc.lastInteraction];
			if (!p.active) return;
			p.GetModPlayer<GearPlayer>().Slay(npc);
			if (Stacks(Affliction.Burn) > 0) Spread(npc, p, 12f, 0.5f, Affliction.Burn);
		}

		public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			int kinds = Different;
			if (kinds == 0) return;
			float x = npc.Center.X - screenPos.X - kinds * 9f + 9f, y = npc.position.Y - screenPos.Y - 18f;
			for (int k = 0; k < Kinds; k++) {
				if (stacks[k] <= 0) continue;
				spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x - 7, (int)y - 5, 14, 12), new Rectangle(0, 0, 1, 1), Color.Black * 0.55f);
				string n = stacks[k].ToString();
				Vector2 size = FontAssets.MouseText.Value.MeasureString(n) * 0.6f;
				Terraria.Utils.DrawBorderString(spriteBatch, n, new Vector2(x - size.X / 2f, y - 6f), Colors[k], 0.6f);
				x += 18f;
			}
		}
	}
}
