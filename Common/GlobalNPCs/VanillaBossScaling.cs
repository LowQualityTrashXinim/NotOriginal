using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Makes vanilla bosses tougher, since players now reach each of them with this mod's key bosses' gear on.
	/// Each boss (and all of its parts) gets a life and a damage multiplier; the config sets how much of the extra
	/// applies (100% = as listed, 0% = vanilla). Projectiles the boss fires get the damage multiplier too.
	/// </summary>
	public class VanillaBossScaling : GlobalNPC
	{
		/// <summary>Life and damage multipliers at 100% strength, per NPC type.</summary>
		static readonly Dictionary<int, (float life, float damage)> scale = Build();

		static void Add(Dictionary<int, (float, float)> scale, float life, float damage, params int[] types) {
			foreach (int t in types) {
				scale[t] = (life, damage);
			}
		}

		static Dictionary<int, (float, float)> Build() {
			Dictionary<int, (float, float)> scale = new Dictionary<int, (float, float)>();
			// Pre-Hardmode
			Add(scale, 1.40f, 1.15f, NPCID.KingSlime);
			Add(scale, 1.40f, 1.15f, NPCID.EyeofCthulhu, NPCID.ServantofCthulhu);
			Add(scale, 1.35f, 1.15f, NPCID.EaterofWorldsHead, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail);
			Add(scale, 1.35f, 1.15f, NPCID.BrainofCthulhu, NPCID.Creeper);
			Add(scale, 1.30f, 1.15f, NPCID.QueenBee);
			Add(scale, 1.30f, 1.15f, NPCID.SkeletronHead, NPCID.SkeletronHand);
			Add(scale, 1.30f, 1.15f, NPCID.Deerclops);
			Add(scale, 1.35f, 1.15f, NPCID.WallofFlesh, NPCID.WallofFleshEye, NPCID.TheHungry, NPCID.TheHungryII,
				NPCID.LeechHead, NPCID.LeechBody, NPCID.LeechTail);
			// Hardmode
			Add(scale, 1.30f, 1.15f, NPCID.QueenSlimeBoss, NPCID.QueenSlimeMinionBlue, NPCID.QueenSlimeMinionPink, NPCID.QueenSlimeMinionPurple);
			Add(scale, 1.30f, 1.15f, NPCID.Retinazer, NPCID.Spazmatism);
			Add(scale, 1.30f, 1.15f, NPCID.TheDestroyer, NPCID.TheDestroyerBody, NPCID.TheDestroyerTail, NPCID.Probe);
			Add(scale, 1.30f, 1.15f, NPCID.SkeletronPrime, NPCID.PrimeCannon, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.PrimeLaser);
			Add(scale, 1.30f, 1.15f, NPCID.Plantera, NPCID.PlanterasHook, NPCID.PlanterasTentacle);
			Add(scale, 1.35f, 1.15f, NPCID.Golem, NPCID.GolemHead, NPCID.GolemHeadFree, NPCID.GolemFistLeft, NPCID.GolemFistRight);
			Add(scale, 1.20f, 1.10f, NPCID.DukeFishron, NPCID.Sharkron, NPCID.Sharkron2);
			Add(scale, 1.20f, 1.10f, NPCID.HallowBoss);
			Add(scale, 1.40f, 1.15f, NPCID.CultistBoss, NPCID.CultistBossClone, NPCID.CultistDragonHead, NPCID.CultistDragonBody1,
				NPCID.CultistDragonBody2, NPCID.CultistDragonBody3, NPCID.CultistDragonBody4, NPCID.CultistDragonTail,
				NPCID.AncientCultistSquidhead);
			Add(scale, 1.25f, 1.10f, NPCID.MoonLordCore, NPCID.MoonLordHand, NPCID.MoonLordHead, NPCID.MoonLordFreeEye, NPCID.MoonLordLeechBlob);
			return scale;
		}

		/// <summary>The multipliers for this NPC type with the config's strength applied, or (1, 1).</summary>
		public static (float life, float damage) For(int type) {
			int strength = ProgressionConfig.Instance.VanillaBossScaling;
			if (strength <= 0 || !scale.TryGetValue(type, out var s)) {
				return (1f, 1f);
			}
			float f = strength / 100f;
			return (1f + (s.life - 1f) * f, 1f + (s.damage - 1f) * f);
		}

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => scale.ContainsKey(entity.type);

		public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment) {
			(float life, float damage) = For(npc.type);
			npc.lifeMax = (int)(npc.lifeMax * life);
			npc.damage = (int)(npc.damage * damage);
		}
	}

	/// <summary>Hostile projectiles fired by a scaled vanilla boss hit as much harder as the boss itself.</summary>
	public class VanillaBossProjectileScaling : GlobalProjectile
	{
		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (projectile.hostile && source is EntitySource_Parent { Entity: NPC npc }) {
				float damage = VanillaBossScaling.For(npc.type).damage;
				if (damage != 1f) {
					projectile.damage = (int)(projectile.damage * damage);
				}
			}
		}
	}
}
