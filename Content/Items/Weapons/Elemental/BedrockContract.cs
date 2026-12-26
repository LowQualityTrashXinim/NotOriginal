using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Buffs.Elements;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>Stone spear that keeps its word: a pillar, a shield, and at last a falling mountain.</summary>
	public class BedrockContract : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 94;
		protected override int Speed => 22;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 5f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 6;
		protected override int ChargedMana => 12;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 10f;
			Swing(p, aim, SwingMode.Thrust, 1.4f, Attack.Charged, reach: 1.1f);
			for (int i = 1; i <= 4; i++) {
				Vector2 at = p.MountedCenter + aim * i * 55f - new Vector2(0f, 260f);
				Later(p, i * 5, () => Bolt(p, at, new Vector2(0f, 20f), 0.5f, Attack.Charged, Element.None, Look.Spike).Projectile.tileCollide = false);
			}
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (!down) {
				s.skill = Cool(p, SkillCooldown);
				Vector2 at = Cursor(p, 30f);
				if (C(p, 1)) {
					Projectile first = null;
					int count = 0;
					foreach (Projectile o in Main.ActiveProjectiles) {
						if (o.owner != p.whoAmI || o.ModProjectile is not StonePillar) continue;
						count++;
						if (first == null || o.timeLeft < first.timeLeft) first = o;
					}
					if (count >= 2) first.Kill();
				}
				Summon<StonePillar>(p, at, Vector2.Zero, 0f, Attack.Skill, one: !C(p, 1));
				Blast(p, at, 5f, 0.8f, Attack.Skill, Element, 3f);
				return;
			}
			s.skill = Cool(p, 12f);
			Guard(p, s);
			Blast(p, p.Center, 7f, 1.2f, Attack.Skill, Element, 5f);
			Sound(SoundID.Item70, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			Summon<FallingStone>(p, at + new Vector2(-260f, -760f), new Vector2(260f, 760f) / 45f, 0f, Attack.Burst).ground = at.Y;
			Sound(SoundID.Item88 with { Pitch = -0.6f }, at);
			if (C(p, 2)) Guard(p, s);
		}

		void Guard(Player p, ArmState s) {
			E(p).Shield(p.statLifeMax2 / 4, 1200);
			s.time = 1200;
		}

		public override void OnAbsorb(Player p, ArmState s, int damage) {
			if (C(p, 6)) p.Heal(Math.Max(1, Math.Min(p.statLifeMax2 * 8 / 100, damage * 2 / 5)));
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time <= 0 || E(p).shield <= 0) return;
			E(p).shieldStrength += 0.2f;
			foreach (NPC n in Near(p.Center, 15f)) {
				Common.Systems.CardNPC c = n.GetGlobalNPC<Common.Systems.CardNPC>();
				c.sunder = 20;
				c.sunderTime = 60;
			}
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) => m.SourceDamage += p.statLifeMax2 / 25 * 0.01f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddIngredient(ItemID.LunarTabletFragment, 10).AddIngredient(ItemID.StoneBlock, 200).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
