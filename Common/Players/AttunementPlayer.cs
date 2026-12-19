using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// The Attunements: Resonance perks that every weapon of this mod gains once a line is finished.
	///   Rhythm (Resonant): every 4th hit rings a shockwave for 40% of the hit.
	///   Annotate (Recorded): hits mark the enemy for 5 seconds; marked enemies take 8% more damage from you.
	///   Spore (Wild): kills burst into a spore cloud for 50% of the hit, and heal you 3 life.
	/// Each is unlocked for good by using its Attunement once, and switched on or off by using it again.
	/// </summary>
	public class AttunementPlayer : ModPlayer
	{
		public bool[] unlocked = new bool[(int)Line.Count];
		public bool[] enabled = new bool[(int)Line.Count];
		int rhythmCount;
		int rhythmCooldown;
		int sporeCooldown;

		public bool Active(Line line) => unlocked[(int)line] && enabled[(int)line];

		/// <summary>Unlocks the perk (and turns it on), or flips it. Returns "Unlocked", "On" or "Off" for the message.</summary>
		public string Toggle(Line line) {
			int i = (int)line;
			if (!unlocked[i]) {
				unlocked[i] = enabled[i] = true;
				return "Unlocked";
			}
			enabled[i] = !enabled[i];
			return enabled[i] ? "On" : "Off";
		}

		/// <summary>Whether an item is one of this mod's weapons.</summary>
		public static bool ModWeapon(int type) =>
			type > 0 && ContentSamples.ItemsByType.TryGetValue(type, out Item item) && item.damage > 0 && item.ModItem?.Mod == ModContent.GetInstance<NotOriginal>();

		public override void PostUpdate() {
			if (rhythmCooldown > 0) {
				rhythmCooldown--;
			}
			if (sporeCooldown > 0) {
				sporeCooldown--;
			}
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => Annotated(target, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => Annotated(target, ref modifiers);

		void Annotated(NPC target, ref NPC.HitModifiers modifiers) {
			if (Active(Line.Recorded) && target.HasBuff<Annotated>()) {
				modifiers.SourceDamage *= 1.08f;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) =>
			OnHit(item.type, target, hit, item.DamageType, Player.GetSource_ItemUse(item));

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			// Shockwaves, echoes and shards are effects, not attacks: they don't trigger more effects.
			if (Wave5Player.IsEffectProjectile(proj) || proj.type == ModContent.ProjectileType<SeekerShard>()) {
				return;
			}
			if (proj.TryGetGlobalProjectile(out FactionGlobalProjectile g)) {
				OnHit(g.sourceItem, target, hit, proj.DamageType, proj.GetSource_FromThis());
			}
		}

		void OnHit(int weapon, NPC target, NPC.HitInfo hit, DamageClass damageClass, IEntitySource source) {
			if (Player.whoAmI != Main.myPlayer || !ModWeapon(weapon)) {
				return;
			}
			if (Active(Line.Resonant) && ++rhythmCount % 4 == 0 && rhythmCooldown <= 0) {
				rhythmCooldown = 10;
				W5.Burst(source, target.Center, 80f, (int)(hit.Damage * 0.4f), 2f, Player.whoAmI, W5Style.Music, damageClass);
			}
			if (Active(Line.Recorded)) {
				target.AddBuff(ModContent.BuffType<Annotated>(), 300);
			}
			if (Active(Line.Wild) && target.life <= 0 && sporeCooldown <= 0) {
				sporeCooldown = 20;
				W5.Burst(source, target.Center, 100f, hit.Damage / 2, 1f, Player.whoAmI, W5Style.Spore, damageClass, target.whoAmI);
				Player.Heal(3);
			}
		}

		public override void SaveData(TagCompound tag) {
			List<string> on = new List<string>(), off = new List<string>();
			for (int i = 0; i < (int)Line.Count; i++) {
				if (unlocked[i]) {
					(enabled[i] ? on : off).Add(((Line)i).ToString());
				}
			}
			tag["attunedOn"] = on;
			tag["attunedOff"] = off;
		}

		public override void LoadData(TagCompound tag) {
			foreach (string name in tag.GetList<string>("attunedOn")) {
				if (Enum.TryParse(name, out Line line) && line < Line.Count) {
					unlocked[(int)line] = enabled[(int)line] = true;
				}
			}
			foreach (string name in tag.GetList<string>("attunedOff")) {
				if (Enum.TryParse(name, out Line line) && line < Line.Count) {
					unlocked[(int)line] = true;
				}
			}
		}
	}
}
