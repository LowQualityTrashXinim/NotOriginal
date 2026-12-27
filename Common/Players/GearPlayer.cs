using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Players
{
	/// <summary>Forwards hooks to every <see cref="IGear"/> in use: worn accessories, the held tool, potion buffs and empowerments. The list
	/// is rebuilt every tick.</summary>
	public class GearPlayer : ModPlayer
	{
		public readonly List<IGear> active = new List<IGear>();

		public override void ResetEffects() => active.Clear();

		public override void PostUpdateMiscEffects() {
			foreach (IGear g in active) using (Fx.As(Player, g)) g.Late(Player);
		}

		/// <summary>The held tool, and how long it keeps working after you switch to something else.</summary>
		public HeldTool tool;
		public int toolTime;

		public override void UpdateEquips() {
			if (Player.HeldItem.ModItem is HeldTool held) {
				tool = held;
				toolTime = HeldTool.Linger;
			}
			else if (toolTime > 0) toolTime--;
			if (tool == null || toolTime <= 0 || Player.dead) return;
			active.Add(tool);
			using (Fx.As(Player, tool)) tool.UpdateHeld(Player);
		}

		static bool Proc(Projectile proj) => proj.TryGetGlobalProjectile(out GearShot s) && s.proc;

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
			foreach (IGear g in active) g.ModifyHit(Player, target, ref modifiers, null);
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (Proc(proj)) return;
			foreach (IGear g in active) g.ModifyHit(Player, target, ref modifiers, proj);
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => Hit(target, hit, damageDone, null);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!Proc(proj)) Hit(target, hit, damageDone, proj);
		}

		void Hit(NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer) return;
			foreach (IGear g in active) using (Fx.As(Player, g, true, target)) g.OnHit(Player, target, hit, damageDone, proj);
			if (target.life > 0) return;
			foreach (IGear g in active) using (Fx.As(Player, g, true, target)) g.OnKill(Player, target, hit, proj);
		}

		/// <summary>A healing potion was drunk.</summary>
		public void Drink() {
			foreach (IGear g in active) using (Fx.As(Player, g, true)) g.OnDrink(Player);
		}

		/// <summary>Any kill credited to the player, whatever dealt it (weapon, passive attack, affliction).</summary>
		public void Slay(NPC target) {
			foreach (IGear g in active) using (Fx.As(Player, g, true, target)) g.OnSlay(Player, target);
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			foreach (IGear g in active) g.ModifyHurt(Player, ref modifiers);
		}

		public override void OnHurt(Player.HurtInfo info) {
			foreach (IGear g in active) using (Fx.As(Player, g, true)) g.OnHurt(Player, info);
		}

		public override bool FreeDodge(Player.HurtInfo info) {
			foreach (IGear g in active) {
				bool dodged;
				using (Fx.As(Player, g)) dodged = g.Dodge(Player, info);
				if (!dodged) continue;
				Fx.Trigger(Player, g is ModItem m ? m.Type : g is ModBuff b ? -b.Type : 0);
				Player.SetImmuneTimeForAllTypes(Player.longInvince ? 90 : 60);
				return true;
			}
			return false;
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			foreach (IGear g in active) {
				bool dies;
				using (Fx.As(Player, g, true)) dies = g.PreKill(Player);
				if (!dies) return false;
			}
			return true;
		}

		public override void OnConsumeMana(Item item, int manaConsumed) {
			foreach (IGear g in active) using (Fx.As(Player, g, true)) g.OnMana(Player, item, manaConsumed);
		}

		public override void GetHealLife(Item item, bool quickHeal, ref int healValue) {
			foreach (IGear g in active) g.ModifyPotion(Player, ref healValue);
		}
	}
}
