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
	/// <summary>Fire greatsword of a mercenary: stands in the coals, then throws the weapon aside and uses her fists.</summary>
	public class EmberLioness : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Greatsword;
		protected override int Damage => 42;
		protected override int Speed => 32;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Spin, 1.3f, Attack.Charged, 36);

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || Find<EmberSanctum>(p) is { moved: false };

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (Find<EmberSanctum>(p) is { moved: false } ring) {
				ring.moved = true;
				p.velocity = aim * 13f;
				Later(p, 12, () => {
					ring.Projectile.Center = p.Center;
					Blast(p, p.Center, 7f, 1.6f, Attack.Skill, Element, 6f);
				});
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			Summon<EmberSanctum>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Blast(p, p.Center, 7f, 1.3f, Attack.Skill, Element, 5f);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.stance = 240;
			s.count[6] = 0;
			Sound(SoundID.Item73, p.Center);
		}

		public override bool CanUseItem(Player player) => S(player).stance <= 0 && base.CanUseItem(player);

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0 || s.stance % 15 != 0 || !Mine(p)) return;
			Vector2 aim = Aim(p);
			p.ChangeDir(aim.X >= 0f ? 1 : -1);
			p.velocity = Vector2.Lerp(p.velocity, aim * 7f, 0.4f);
			p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, aim.ToRotation() - MathHelper.PiOver2);
			Blast(p, p.MountedCenter + aim * 60f, 4.5f, 0.7f, Attack.Burst, Element, 3f);
		}

		public override void StanceEnd(Player p, ArmState s) => Blast(p, p.Center + new Vector2(p.direction * 40f, 0f), 7f, 2.4f, Attack.Burst, Element, 10f);

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) {
			if (s.time > 0 || p.statLife > p.statLifeMax2 * 0.4f) return;
			s.time = 1200;
			p.GetModPlayer<Common.Players.StylePlayer>().Mend(p.statLifeMax2 * 0.2f, 5f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (C(p, 1) && shot.kind is Attack.Skill or Attack.Burst) m.SourceDamage += p.statLifeMax2 / 20 * 0.01f;
			if (shot.kind == Attack.Burst && C(p, 6)) {
				if (Main.rand.NextBool(10)) m.SetCrit();
				m.CritDamage += 0.15f * S(p).count[6];
			}
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Burst || s.time2 > 0) return;
			s.time2 = 12;
			if (C(p, 4)) E(p).Heal(p.statLifeMax2 * 0.012f);
			if (C(p, 6) && hit.Crit && s.stance > 0 && s.count[6] < 4) {
				s.count[6]++;
				s.stance += 30;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 12).AddIngredient<MirageSilk>(8).AddIngredient(ItemID.AntlionMandible, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
