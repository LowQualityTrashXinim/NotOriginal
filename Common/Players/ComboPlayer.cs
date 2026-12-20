using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Common.Players
{
	/// <summary>Synergy flags and hooks for the combo accessories (<see cref="Templates.ComboAccessory"/>).</summary>
	public class ComboPlayer : ModPlayer
	{
		public bool gamblersKit, misersTooth, brambleMantle, venomousGrip, stormfrostSpurs, hoarfrostBand, atlasPrism;

		public override void ResetEffects() {
			gamblersKit = misersTooth = brambleMantle = venomousGrip = stormfrostSpurs = hoarfrostBand = atlasPrism = false;
		}

		static readonly DamageClass[] Cycle = { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon };

		public override void PostUpdateEquips() {
			// Atlas Prism: a second, slower cycle on the same world clock as Fragment Prism's (every 20s instead of 10s),
			// so the two line up on the same class for 10s out of every 40s.
			if (atlasPrism) {
				Player.GetDamage(Cycle[(int)(Main.GameUpdateCount / 1200 % 4)]) += 0.3f;
				Player.GetArmorPenetration(DamageClass.Summon) += 10;
			}
			// 20 mph is about 3.9 pixels per tick.
			if (stormfrostSpurs && Player.velocity.Length() > 3.9f) {
				Player.GetDamage(DamageClass.Generic) += 0.15f;
			}
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => Modify(target, item.DamageType, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => Modify(target, proj.DamageType, ref modifiers);

		void Modify(NPC target, DamageClass type, ref NPC.HitModifiers modifiers) {
			if (venomousGrip && target.HasBuff(BuffID.Venom) && (type.CountsAsClass(DamageClass.Melee) || type.CountsAsClass(DamageClass.SummonMeleeSpeed))) {
				modifiers.SourceDamage *= 1.2f;
			}
			if (hoarfrostBand && target.HasBuff(ModContent.BuffType<Chilled>())) {
				modifiers.SourceDamage *= 1.25f;
			}
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			if (brambleMantle) {
				npc.AddBuff(BuffID.Poisoned, 300);
			}
		}
	}
}
