using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Buffs
{
	public class BurrowlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<BurrowlingMinion>();
	}

	public class MosslingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MosslingMinion>();
	}

	public class SquireBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<SquireMinion>();
	}

	public class MothBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MothMinion>();
	}

	public class ChoirBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ChoirAngel>();
	}

	public class RemoteDroneBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<RemoteDrone>();
	}

	/// <summary>Shade Whip tag: +25 minion damage, and minion hits on the target have a 25% chance to strike again for half.</summary>
	public class ShadeTag : W5Tag
	{
		public const int TagDamage = 25;
	}

	/// <summary>Penumbra's darkness: you lose life quickly unless you're inside one of her light circles.</summary>
	public class Umbral : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.GetModPlayer<UmbralPlayer>().umbral = true;
			player.blind = true;
		}
	}

	public class UmbralPlayer : ModPlayer
	{
		public bool umbral;

		public override void ResetEffects() => umbral = false;

		public override void UpdateBadLifeRegen() {
			if (umbral) {
				if (Player.lifeRegen > 0) {
					Player.lifeRegen = 0;
				}
				Player.lifeRegenTime = 0;
				Player.lifeRegen -= 60;
			}
		}
	}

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
