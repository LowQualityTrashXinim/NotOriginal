using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Projectiles.Elements;
using NotOriginal.Content.Items.Empowerments;

namespace NotOriginal.Common.Effects
{
	/// <summary>What shows on the player: swings, worn items, healing, shields, new buffs and finished armor sets.</summary>
	public class FxPlayer : ModPlayer
	{
		static readonly Color Green = new(120, 255, 140), Blue = new(110, 170, 255), Gold = new(255, 225, 150);

		/// <summary>Items that leave a faint shape around you now and then.</summary>
		readonly List<int> worn = new();
		readonly HashSet<int> buffs = new();
		int life, mana, shield, moteRest, healRest, manaRest, firedRest, shots;
		float barrier;
		bool set, started;

		public void Wear(int type) {
			if (!Main.dedServ && worn.Count < 24) worn.Add(type);
		}

		public override void ResetEffects() => worn.Clear();

		public override void OnEnterWorld() => started = false;

		// Many runes only change damage, so this is the only way to see them work.
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.dedServ || !VisualConfig.Instance.Impacts || !Main.rand.NextBool(3) || !Player.HeldItem.TryGetGlobalItem(out RuneGlobalItem g)) return;
			int rune = g.runes[Main.rand.Next(g.runes.Length)];
			if (rune <= 0) return;
			for (int i = 0; i < 3; i++) Fx.Shed(target.Hitbox.ClosestPointInRect(Player.Center), Main.rand.NextVector2CircularEdge(4f, 4f), Palette.OfItem(rune), Palette.ShapeOf(rune));
		}

		/// <summary>The held weapon made this projectile. Several at once share one flash.</summary>
		public void Fired(Projectile p) {
			if (firedRest > 0) return;
			firedRest = 3;
			Item held = Player.HeldItem;
			Color c = Palette.OfItem(held.type);
			Motif m = Palette.ShapeOf(held.type);
			if (held.ModItem is ElementalArm { Element: not Element.None } arm) {
				c = ElementInfo.ColorOf(arm.Element);
				m = Palette.Of(arm.Element);
			}
			if (p.minion || p.sentry) Fx.Arrive(p.Center, 42f, c, m);
			else if (p.Center.Distance(Player.Center) > 130f) Fx.Arrive(p.Center, 24f, c, m);
			else if (p.velocity.LengthSquared() > 4f && held.useStyle == ItemUseStyleID.Shoot && !ProjectileID.Sets.IsAWhip[p.type] && p.aiStyle != ProjAIStyleID.Spear) {
				Vector2 dir = p.velocity.SafeNormalize(Vector2.UnitX * Player.direction);
				Vector2 tip = Player.MountedCenter + dir * MathHelper.Clamp(held.width * held.scale, 20f, 64f);
				Fx.Muzzle(tip, dir, c, m, held.CountsAsClass(DamageClass.Magic));
				// Elemental skills have their own circle already.
				DustArt.Shot(tip, dir, held, Player.altFunctionUse == 2 && held.ModItem is not ElementalArm, shots++, c, m);
			}
		}

		public override void PostUpdate() {
			if (Main.dedServ || Player.whoAmI != Main.myPlayer || Fx.Strength <= 0f) return;
			if (firedRest > 0) firedRest--;
			if (healRest > 0) healRest--;
			if (manaRest > 0) manaRest--;
			ElementPlayer e = Player.GetModPlayer<ElementPlayer>();
			AegisPlayer a = Player.GetModPlayer<AegisPlayer>();
			bool full = Player.armor[0].ModItem?.Mod == Mod && !string.IsNullOrEmpty(Player.setBonus);

			if (started && !Player.dead) {
				if (Player.statLife - life >= Math.Max(6, Player.statLifeMax2 / 50) && healRest == 0) {
					healRest = 25;
					Fx.Rise(Player, Green, Motif.Heart, Math.Clamp((Player.statLife - life) * 40 / Player.statLifeMax2, 3, 14));
				}
				if (Player.statMana - mana >= 20 && manaRest == 0) {
					manaRest = 25;
					Fx.Rise(Player, Blue, Motif.Star, 5);
				}
				if (shield > 0 && e.shield <= 0) Fx.Break(Player, Gold, Motif.Gem);
				if (barrier > 1f && a.barrier <= 0f && a.barrierMax > 0f) Fx.Break(Player, Blue, Motif.Gem);
				if (full && !set) {
					Color c = Palette.OfItem(Player.armor[0].type);
					Fx.Cast(Player, c, Palette.ShapeOf(Player.armor[0].type), true, Player.armor[0].type);
				}
			}
			NewBuffs();
			started = true;
			life = Player.statLife;
			mana = Player.statMana;
			shield = e.shield;
			barrier = a.barrier;
			set = full;
			Motes();
		}

		readonly HashSet<int> now = new();

		void NewBuffs() {
			now.Clear();
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int type = Player.buffType[i];
				if (Player.buffTime[i] <= 0 || type <= 0 || Main.debuff[type] || Main.buffNoTimeDisplay[type] || BuffLoader.GetBuff(type)?.Mod != Mod) continue;
				now.Add(type);
				if (started && Player.buffTime[i] > 60 && !buffs.Contains(type)) Fx.Trigger(Player, -type);
			}
			buffs.Clear();
			buffs.UnionWith(now);
		}

		void Motes() {
			if (!VisualConfig.Instance.Worn || Player.dead || Player.invis || --moteRest > 0) return;
			foreach (Empowerment m in Player.GetModPlayer<EmpowermentPlayer>().Active) Wear(m.Type);
			if (Player.HeldItem.TryGetGlobalItem(out RuneGlobalItem g)) foreach (int r in g.runes) if (r > 0) Wear(r);
			if (Player.HeldItem.ModItem is HeldTool) Wear(Player.HeldItem.type);
			moteRest = Math.Clamp(26 - worn.Count, 9, 26);
			if (worn.Count == 0) return;
			int type = worn[Main.rand.Next(worn.Count)];
			Fx.Mote(Player, Palette.OfItem(type), Palette.ShapeOf(type));
		}

		// ------------------------------------------------------------------ every frame, behind the player

		public void DrawBehind(SpriteBatch sb) {
			if (Player.dead || Player.invis) return;
			float time = Main.GameUpdateCount * 0.03f;
			ElementPlayer e = Player.GetModPlayer<ElementPlayer>();
			if (e.shield > 0) {
				float left = MathHelper.Clamp(e.shield / (float)Math.Max(1, e.shieldMax), 0f, 1f);
				Fx.DrawGlow(sb, Player.Center, 46f, Gold, 0.12f + 0.14f * left);
				Fx.DrawRing(sb, Player.Center, 38f + 1.5f * (float)Math.Sin(time * 2f), Gold, 0.3f + 0.5f * left, time);
			}
			AegisPlayer a = Player.GetModPlayer<AegisPlayer>();
			if (a.barrierMax > 0f && a.barrier > 0f) Fx.DrawRing(sb, Player.Center, 44f, Blue, 0.45f * MathHelper.Clamp(a.barrier / a.barrierMax, 0f, 1f), -time);
			Swing(sb);
		}

		/// <summary>An arc behind swung weapons of the mod. Those with a <see cref="SwordSlash"/> have a better one already.</summary>
		void Swing(SpriteBatch sb) {
			Item held = Player.HeldItem;
			if (held.ModItem?.Mod != Mod || held.useStyle != ItemUseStyleID.Swing || held.noMelee || held.noUseGraphic || held.damage <= 0 || Player.itemAnimation <= 0 || Player.itemAnimationMax <= 0 || !VisualConfig.Instance.Trails) return;
			if (SwordSlash.For(held.type) > 0 && Player.altFunctionUse != 2) return;
			float t = 1f - Player.itemAnimation / (float)Player.itemAnimationMax;
			Vector2 sprite = TextureAssets.Item[held.type].Size();
			if (Main.itemAnimations[held.type] != null) sprite = Main.itemAnimations[held.type].GetFrame(TextureAssets.Item[held.type].Value).Size();
			float reach = sprite.Length() * Player.GetAdjustedItemScale(held);
			// Sprites point up and to the side they face; the arc's bright end sits on the blade and its tail follows.
			float angle = Player.itemRotation + (Player.direction > 0 ? -MathHelper.PiOver4 : -3f * MathHelper.PiOver4) * Player.gravDir;
			Texture2D arc = TextureAssets.Projectile[ModContent.ProjectileType<ArmSwing>()].Value;
			if (arc.Width < 100) return;
			Color c = Fx.Light(Palette.OfItem(held.type), (float)Math.Sin(MathHelper.Pi * Math.Min(1f, t + 0.1f)) * 0.8f * Fx.Strength);
			bool flip = Player.direction * Player.gravDir < 0f;
			sb.Draw(arc, Player.itemLocation - Main.screenPosition, null, c, angle, arc.Size() / 2f, (reach + 6f) / 58f, flip ? SpriteEffects.FlipVertically : SpriteEffects.None, 0f);
		}
	}
}
