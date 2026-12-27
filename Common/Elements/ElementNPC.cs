using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles.Elements;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// The element on an enemy, and what reactions leave behind:
	///   Vaporize / Melt: the hit itself deals x2 (the strong way round) or x1.5
	///   Overload: a fiery blast that throws enemies back
	///   Superconduct: an icy blast; defense is halved for 8s
	///   Electrocharge: 4 shocks over 4s that also jump to another soaked enemy
	///   Freeze: stops non-boss enemies for 3s, slows bosses. A Stone hit or a heavy blow shatters it
	///   Swirl: the element bursts out and spreads
	///   Crystallize: drops a shard that shields you
	///   Burning: fire damage over 4s that keeps Fire on the enemy
	///   Bloom: drops a seed that bursts after 6s, or sooner: Lightning makes it a homing shot, Fire a bigger blast
	///   Quicken: for 8s, Lightning and Grass hits deal extra damage (Aggravate and Spread)
	/// Mastery raises all of them.
	/// </summary>
	public class ElementNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public Element aura;
		public int auraTime;
		public int frozen, charged, brittle, burning, quick;
		/// <summary>Takes 25% more damage of this element (Evergreen Hunter).</summary>
		public Element weak;
		public int weakTime;
		int chargedPower, chargedOwner, chargedArm, burnPower, burnArm, rest;
		/// <summary>Until Aggravate or Spread can happen again.</summary>
		int sharp;
		// How soon the next weak hit of each element applies it again (made on first use).
		int[] gap, hits;

		Reaction pending;

		/// <summary>Worm segments share one body, so elements sit on the head.</summary>
		public static ElementNPC Of(NPC n) => GlobalNPCs.AfflictionNPC.Body(n).GetGlobalNPC<ElementNPC>();
		static bool Boss(NPC n) => n.boss || NPCID.Sets.ShouldBeCountedAsBoss[n.type];

		public bool Has(Element e) => aura == e || e == Element.Ice && frozen > 0 || e == Element.Lightning && (charged > 0 || quick > 0) || e == Element.Grass && quick > 0 || e == Element.Fire && burning > 0;

		bool Applies(ElementShot s) {
			if (!s.applies || s.element == Element.None) return false;
			if (s.strong) return true;
			gap ??= new int[(int)Element.Count];
			hits ??= new int[(int)Element.Count];
			int e = (int)s.element;
			if (gap[e] > 0 && ++hits[e] % 3 != 0) return false;
			gap[e] = 150;
			hits[e] = 0;
			return true;
		}

		/// <summary>Before the damage is dealt: works out the reaction. Returns the hit's damage multiplier.</summary>
		public float Prepare(ElementPlayer p, ElementShot s, bool heavy) =>
			React(p, s, heavy) * (weakTime > 0 && s.element == weak ? 1.25f : 1f);

		float React(ElementPlayer p, ElementShot s, bool heavy) {
			pending = Reaction.None;
			if (frozen > 0 && (heavy || s.element == Element.Stone)) pending = Reaction.Shatter;
			else if (Applies(s)) {
				pending = ElementInfo.React(aura, s.element);
				if (pending == Reaction.None && s.element is Element.Fire or Element.Water or Element.Ice or Element.Lightning or Element.Grass) {
					aura = s.element;
					auraTime = s.strong ? 720 : 480;
				}
			}
			// A quickened enemy: these two add to the hit instead of using anything up.
			if (quick > 0 && sharp <= 0 && pending == Reaction.None && s.kind != Attack.Reaction && (s.element is Element.Lightning or Element.Grass)) {
				pending = s.element == Element.Lightning ? Reaction.Aggravate : Reaction.Spread;
				sharp = 20;
				return 1f + (s.element == Element.Lightning ? 0.5f : 0.55f) * (1f + ElementInfo.Sharpen(p.mastery) + p.reaction[(int)pending]);
			}
			if (pending is not (Reaction.Vaporize or Reaction.Melt)) return 1f;
			float strong = ElementInfo.Strong(s.element, pending) ? 2f : 1.5f;
			return strong * (1f + ElementInfo.Amplify(p.mastery) + p.reaction[(int)pending]);
		}

		/// <summary>After the hit: carries the reaction out.</summary>
		public void Resolve(NPC npc, ElementPlayer p, ElementShot s) {
			Reaction r = pending;
			pending = Reaction.None;
			if (r == Reaction.None) return;
			// Blasts would otherwise go off on every hit of a fast weapon.
			bool blast = r is Reaction.Overload or Reaction.Superconduct or Reaction.Swirl or Reaction.Crystallize;
			if (blast) {
				if (rest > 0 || p.budget <= 0) return;
				rest = 30;
				p.budget--;
			}

			Element was = aura;
			float grow = 1f + ElementInfo.Transform(p.mastery) + p.reaction[(int)r];
			bool moon = p.moon > 0 && (r is Reaction.Electrocharge or Reaction.Bloom || r == Reaction.Crystallize && was == Element.Water);
			bool star = p.star > 0 && (r == Reaction.Superconduct || r == Reaction.Swirl && was == Element.Ice);
			if (moon) grow *= 1.4f + p.moonBoost;
			if (star) grow *= 1.6f + p.starBoost;
			if (moon) Moonlit(npc, p, s, r, grow);
			if (star) Starlit(npc, p, s, r, grow);
			switch (r) {
				case Reaction.Vaporize:
				case Reaction.Melt:
					if (r == Reaction.Melt) frozen = 0;
					// The weak way round uses up only part of the element, so it can react again.
					if (ElementInfo.Strong(s.element, r)) Clear();
					else Use(300);
					break;
				case Reaction.Overload:
					Clear();
					Arms.Blast(p.Player, npc.Center, 5f, s, 1.6f * grow, Element.Fire, Attack.Reaction, 10f, applies: false);
					break;
				case Reaction.Superconduct:
					Clear();
					brittle = 480;
					Arms.Blast(p.Player, npc.Center, 6f, s, 0.6f * grow, Element.Ice, Attack.Reaction, 1f, applies: false);
					foreach (NPC n in SpellGearPlayer.Near(npc.Center, 6f)) Of(n).brittle = 480;
					break;
				case Reaction.Electrocharge:
					charged = 240;
					chargedPower = Math.Max(1, (int)(s.power * 0.7f * grow));
					chargedOwner = p.Player.whoAmI;
					chargedArm = s.arm;
					break;
				case Reaction.Freeze:
					aura = Element.Ice;
					auraTime = 240;
					frozen = 180;
					break;
				case Reaction.Shatter:
					frozen = 0;
					Clear();
					Arms.Blast(p.Player, npc.Center, 4f, s, 1.4f * grow, Element.None, Attack.Reaction, 4f, applies: false);
					Terraria.Audio.SoundEngine.PlaySound(SoundID.Item27, npc.Center);
					break;
				case Reaction.Swirl:
					Use(240);
					Arms.Blast(p.Player, npc.Center, 7f, s, 0.7f * grow, was, Attack.Reaction, 3f);
					break;
				case Reaction.Burning:
					aura = Element.Fire;
					auraTime = 300;
					burning = 240;
					burnPower = Math.Max(1, (int)(s.power * 0.35f * grow));
					burnArm = s.arm;
					chargedOwner = p.Player.whoAmI;
					break;
				case Reaction.Bloom:
					Use(300);
					SeedCore.Drop(p.Player, npc.Center, s, grow);
					break;
				case Reaction.Quicken:
					Clear();
					quick = 480;
					break;
				case Reaction.Crystallize:
					Use(240);
					int shield = (int)((12f + s.power * 0.25f) * (1f + ElementInfo.Harden(p.mastery) + p.reaction[(int)r]));
					Projectile.NewProjectile(p.Player.GetSource_Misc("Element"), npc.Center, new Vector2(Main.rand.NextFloat(-2f, 2f), -5f), ModContent.ProjectileType<ElementShard>(), 0, 0f, p.Player.whoAmI, (int)was, shield);
					break;
			}
			if (r is not (Reaction.Aggravate or Reaction.Spread) || Main.rand.NextBool(3)) CombatText.NewText(new Rectangle((int)npc.position.X, (int)npc.position.Y - 20, npc.width, 20), ElementInfo.ColorOf(r), moon || star ? Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Elements." + (moon ? "Moonlit" : "Starlit"), ElementInfo.Name(r)) : ElementInfo.Name(r));
			Fx.React(npc.Center, ElementInfo.ColorOf(r), ElementInfo.ColorOf(was), Palette.Of(was), moon ? Motif.Moon : star ? Motif.Star : Motif.Spark);
			p.blessed = moon || star;
			p.Reacted(r, was, npc, s);
			p.blessed = false;
		}

		static void Moonlit(NPC npc, ElementPlayer p, ElementShot s, Reaction r, float grow) {
			if (r == Reaction.Electrocharge) Arms.Blast(p.Player, npc.Center, 4f, s, 0.6f * grow, Element.Lightning, Attack.Reaction, 1f, applies: false);
			else if (r == Reaction.Bloom) p.dew = Math.Min(3, p.dew + 1);
			else Arms.Blast(p.Player, npc.Center, 5f, s, 0.9f * grow, Element.Stone, Attack.Reaction, 3f, applies: false);
		}

		static void Starlit(NPC npc, ElementPlayer p, ElementShot s, Reaction r, float grow) {
			Vector2 at = npc.Center;
			if (r == Reaction.Superconduct) StarField.Open(p.Player, at, s);
			else Arms.Later(p.Player, 30, () => Arms.Blast(p.Player, at, 7f, s, 0.7f * grow, Element.Ice, Attack.Reaction, 3f, applies: false));
		}

		void Clear() {
			aura = Element.None;
			auraTime = 0;
		}

		void Use(int ticks) {
			auraTime -= ticks;
			if (auraTime <= 0) Clear();
		}

		public override void PostAI(NPC npc) {
			if (rest > 0) rest--;
			if (sharp > 0) sharp--;
			if (quick > 0) quick--;
			if (burning > 0) {
				if (burning % 30 == 0 && chargedOwner == Main.myPlayer) Arms.Blast(Main.player[chargedOwner], npc.Center, 2.5f, burnPower, burnArm, 1f, Element.Fire, Attack.Reaction, 0f, applies: false);
				burning--;
				if (Main.rand.NextBool(3)) Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Torch, Scale: 1.4f).noGravity = true;
			}
			if (brittle > 0) brittle--;
			if (weakTime > 0) weakTime--;
			if (gap != null) for (int i = 0; i < gap.Length; i++) if (gap[i] > 0) gap[i]--;
			if (auraTime > 0 && --auraTime == 0) aura = Element.None;
			if (frozen > 0) {
				frozen--;
				if (Boss(npc)) npc.position -= npc.velocity * 0.35f;
				else npc.velocity = Vector2.Zero;
				if (Main.rand.NextBool(4)) Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.IceTorch).noGravity = true;
			}
			if (charged > 0) {
				if (charged % 60 == 0) Shock(npc);
				charged--;
			}
			if (aura != Element.None && Main.rand.NextBool(12)) Dust.NewDustDirect(npc.position, npc.width, npc.height, W5.DustOf(ElementInfo.StyleOf(aura)), Scale: 0.9f).noGravity = true;
		}

		void Shock(NPC npc) {
			if (chargedOwner != Main.myPlayer) return;
			Player p = Main.player[chargedOwner];
			Arms.Zap(p, npc, chargedPower, chargedArm);
			NPC next = SpellGearPlayer.Near(npc.Center, 16f, npc.whoAmI).Find(n => Of(n).aura == Element.Water);
			if (next == null) return;
			Arms.Zap(p, next, chargedPower, chargedArm);
			for (int i = 0; i < 14; i++) Dust.NewDustPerfect(Vector2.Lerp(npc.Center, next.Center, i / 14f), DustID.WitherLightning, Vector2.Zero, 0, default, 0.7f).noGravity = true;
		}

		public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
			if (Of(npc).brittle > 0) modifiers.Defense *= 0.5f;
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (frozen > 0) drawColor = Color.Lerp(drawColor, new Color(120, 210, 255), 0.6f);
		}

		public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			int count = (aura != Element.None ? 1 : 0) + (quick > 0 ? 1 : 0) + (charged > 0 && aura != Element.Lightning ? 1 : 0);
			if (count == 0) return;
			Texture2D icons = ModContent.Request<Texture2D>("NotOriginal/Common/Elements/ElementIcons").Value;
			Vector2 at = new Vector2(npc.Center.X - screenPos.X - (count - 1) * 9f, npc.position.Y - screenPos.Y - 30f);
			void Icon(Element e, float alpha) {
				spriteBatch.Draw(icons, at, new Rectangle(((int)e - 1) * 16, 0, 16, 16), Color.White * alpha, 0f, new Vector2(8f), 1f, SpriteEffects.None, 0f);
				at.X += 18f;
			}
			// The icon blinks when the element is about to wear off.
			if (aura != Element.None) Icon(aura, auraTime > 90 || Main.GameUpdateCount % 20 < 10 ? 1f : 0.35f);
			if (charged > 0 && aura != Element.Lightning) Icon(Element.Lightning, 1f);
			// Quicken looks like Grass with a violet edge: the 8th icon.
			if (quick > 0) spriteBatch.Draw(icons, at, new Rectangle(112, 0, 16, 16), Color.White * (quick > 90 || Main.GameUpdateCount % 20 < 10 ? 1f : 0.35f), 0f, new Vector2(8f), 1f, SpriteEffects.None, 0f);
		}
	}
}
