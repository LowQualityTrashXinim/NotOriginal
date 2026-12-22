using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Templates;

namespace NotOriginal.Common.Players
{
	/// <summary>Sends hits, hurts and deaths to the Relic weapons the player carries (see <see cref="RelicWeapon"/>).</summary>
	public class RelicPlayer : ModPlayer
	{
		/// <summary>The carried copy of a Relic weapon of this type (the held one first).</summary>
		public RelicWeapon Find(int type) {
			if (type <= 0) return null;
			if (Player.HeldItem.type == type && Player.HeldItem.ModItem is RelicWeapon held) return held;
			for (int i = 0; i < 58; i++) {
				if (Player.inventory[i].type == type && Player.inventory[i].ModItem is RelicWeapon r) return r;
			}
			return null;
		}

		static int Source(Projectile proj) => proj.TryGetGlobalProjectile(out ResonanceGlobalProjectile g) ? g.sourceItem : 0;

		public override void PostUpdate() {
			for (int i = 0; i < 58; i++) {
				if (Player.inventory[i].ModItem is RelicWeapon r) r.RelicUpdate(Player, i == Player.selectedItem);
			}
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) {
			if (item.ModItem is RelicWeapon r) r.ModifyRelicHit(Player, target, ref modifiers, null);
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			Find(Source(proj))?.ModifyRelicHit(Player, target, ref modifiers, proj);
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Player.whoAmI == Main.myPlayer && item.ModItem is RelicWeapon r) Hit(r, target, hit, damageDone, null);
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Player.whoAmI != Main.myPlayer) return;
			RelicWeapon r = Find(Source(proj));
			if (r != null) Hit(r, target, hit, damageDone, proj);
		}

		void Hit(RelicWeapon r, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			r.OnRelicHit(Player, target, hit, damageDone, proj);
			if (target.life <= 0) r.OnRelicKill(Player, target, damageDone, proj);
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			for (int i = 0; i < 58; i++) {
				if (Player.inventory[i].ModItem is RelicWeapon r) r.ModifyRelicHurt(Player, ref modifiers, i == Player.selectedItem);
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			for (int i = 0; i < 58; i++) {
				if (Player.inventory[i].ModItem is RelicWeapon r) r.OnRelicHurt(Player, info, i == Player.selectedItem);
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			for (int i = 0; i < 58; i++) {
				if (Player.inventory[i].ModItem is RelicWeapon r && !r.RelicPreKill(Player, i == Player.selectedItem)) return false;
			}
			return true;
		}
	}
}
