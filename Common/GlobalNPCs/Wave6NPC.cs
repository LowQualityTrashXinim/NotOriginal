using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalNPCs
{
	public class Wave6NPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (!projectile.npcProj && !projectile.trap && projectile.IsMinionOrSentryRelated && npc.HasBuff<ShadeTag>()) {
				modifiers.FlatBonusDamage += ShadeTag.TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			}
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (projectile.IsMinionOrSentryRelated && !projectile.npcProj && projectile.owner == Main.myPlayer && npc.HasBuff<ShadeTag>() && Main.rand.NextBool(4)) {
				Projectile p = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					System.Math.Max(1, hit.Damage / 2), 0f, projectile.owner, npc.whoAmI);
				p.DamageType = DamageClass.Summon;
			}
		}
	}
}
