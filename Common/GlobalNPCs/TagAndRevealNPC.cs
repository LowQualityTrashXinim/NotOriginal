using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Weapons.Summon;

namespace NotOriginal.Common.GlobalNPCs
{
	public class TagAndRevealNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated) {
				return;
			}
			float mult = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<BriarTag>()) {
				modifiers.FlatBonusDamage += BriarTag.TagDamage * mult;
			}
			if (npc.HasBuff<ErratumTag>()) {
				modifiers.FlatBonusDamage += ErratumTag.TagDamage * mult;
			}
			if (npc.HasBuff<Inscribed>()) {
				modifiers.FlatBonusDamage += Inscribed.TagDamage * mult;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (npc.HasBuff<Echolocated>()) {
				// Never darker than a soft cyan, so revealed enemies are visible even in pitch darkness.
				drawColor = new Color(
					System.Math.Max(drawColor.R, (byte)110),
					System.Math.Max(drawColor.G, (byte)200),
					System.Math.Max(drawColor.B, (byte)255),
					drawColor.A);
			}
		}
	}
}
