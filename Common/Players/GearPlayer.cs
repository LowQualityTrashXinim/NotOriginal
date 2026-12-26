using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Templates;

namespace NotOriginal.Common.Players
{
	/// <summary>Forwards hooks to the <see cref="GearAccessory"/> items being worn. The list is rebuilt every tick.</summary>
	public class GearPlayer : ModPlayer
	{
		public readonly List<GearAccessory> active = new List<GearAccessory>();

		public override void ResetEffects() => active.Clear();

		public override void PostUpdateMiscEffects() {
			foreach (GearAccessory g in active) g.Late(Player);
		}

		static bool Proc(Projectile proj) => proj.TryGetGlobalProjectile(out GearShot s) && s.proc;

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
			foreach (GearAccessory g in active) g.ModifyHit(Player, target, ref modifiers, null);
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (Proc(proj)) return;
			foreach (GearAccessory g in active) g.ModifyHit(Player, target, ref modifiers, proj);
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Hit(target, hit, damageDone, null);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!Proc(proj)) Hit(target, hit, damageDone, proj);
		}

		void Hit(NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer) return;
			foreach (GearAccessory g in active) g.OnHit(Player, target, hit, damageDone, proj);
			if (target.life > 0) return;
			foreach (GearAccessory g in active) g.OnKill(Player, target, hit, proj);
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			foreach (GearAccessory g in active) g.ModifyHurt(Player, ref modifiers);
		}

		public override void OnHurt(Player.HurtInfo info) {
			foreach (GearAccessory g in active) g.OnHurt(Player, info);
		}

		public override bool FreeDodge(Player.HurtInfo info) {
			foreach (GearAccessory g in active) {
				if (!g.Dodge(Player, info)) continue;
				Player.SetImmuneTimeForAllTypes(Player.longInvince ? 90 : 60);
				return true;
			}
			return false;
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			foreach (GearAccessory g in active) {
				if (!g.PreKill(Player)) return false;
			}
			return true;
		}

		public override void OnConsumeMana(Item item, int manaConsumed) {
			foreach (GearAccessory g in active) g.OnMana(Player, item, manaConsumed);
		}

		public override void GetHealLife(Item item, bool quickHeal, ref int healValue) {
			foreach (GearAccessory g in active) g.ModifyPotion(Player, ref healValue);
		}
	}
}
