using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Buffs.Elements
{
	public abstract class ArmMark : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
		}
	}

	/// <summary>Mendfrost: hitting it heals.</summary>
	public class FrostTalisman : ArmMark
	{
		public override void Update(NPC npc, ref int buffIndex) {
			if (Main.rand.NextBool(6)) Dust.NewDustPerfect(npc.Top - new Vector2(0f, 14f), DustID.IceTorch, Vector2.Zero).noGravity = true;
		}
	}

	/// <summary>Two-Faced Tide: its blades rip this open.</summary>
	public class Riptide : ArmMark
	{
		public override void Update(NPC npc, ref int buffIndex) {
			if (Main.rand.NextBool(5)) Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.DungeonWater).noGravity = true;
		}
	}

	/// <summary>Tidereader's Almanac: holds ordinary enemies until the next hit pops it.</summary>
	public class OmenBubble : ArmMark
	{
		public override void Update(NPC npc, ref int buffIndex) {
			if (!npc.boss) npc.GetGlobalNPC<Common.Systems.CardNPC>().root = 2;
			float r = Math.Max(npc.width, npc.height) * 0.7f + 6f;
			for (int i = 0; i < 2; i++) Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2CircularEdge(r, r), DustID.DungeonWater, Vector2.Zero, 100, default, 1.1f).noGravity = true;
		}
	}

	/// <summary>Longer marks of elemental weapons that keep the damage they were made with.</summary>
	public class ArmMarks : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		int flare, flarePower, flareArm, flareRest, omen;
		int blossom, blossomPower, blossomArm, owner;

		/// <summary>Midsummer Flare: hits burst.</summary>
		public void Light(Player p, int ticks, int power, int arm) {
			flare = ticks;
			flarePower = power;
			flareArm = arm;
			owner = p.whoAmI;
		}

		/// <summary>The Last Usher: burns every 2 seconds.</summary>
		public void Plant(Player p, int ticks, int power, int arm) {
			if (blossom <= 0) blossom = ticks + 1;
			else blossom = ticks + blossom % 120; // keeps its rhythm
			blossomPower = power;
			blossomArm = arm;
			owner = p.whoAmI;
		}

		/// <summary>A hit of any elemental weapon (reactions don't count).</summary>
		public void Struck(Player p, NPC npc, ElementShot shot) {
			if (flare > 0 && flareRest <= 0) {
				flareRest = 90;
				Arms.Blast(p, npc.Center, 5f, flarePower, flareArm, 1.3f, Element.Fire, Attack.Burst, 2f);
			}
			int bubble = npc.FindBuffIndex(ModContent.BuffType<OmenBubble>());
			// The burst that makes the bubble hits a moment after it, so only other hits pop it.
			if (bubble >= 0 && npc.buffTime[bubble] < 470) {
				npc.DelBuff(bubble);
				omen = 360;
				int arm = ModContent.ItemType<Items.Weapons.Elemental.TidereadersAlmanac>();
				Item tome = Array.Find(p.inventory, i => i.type == arm);
				Arms.Blast(p, npc.Center, 4f, tome != null ? p.GetWeaponDamage(tome) : shot.power, arm, 4f, Element.Water, Attack.Burst, 4f);
			}
		}

		public bool Omen => omen > 0;

		public override void PostAI(NPC npc) {
			if (flareRest > 0) flareRest--;
			if (omen > 0) omen--;
			if (flare > 0) {
				flare--;
				if (Main.rand.NextBool(3)) Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2CircularEdge(npc.width, npc.height) * 0.7f, DustID.GoldFlame, Vector2.Zero, 0, default, 1.2f).noGravity = true;
			}
			if (blossom <= 0) return;
			blossom--;
			if (Main.rand.NextBool(4)) Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.CrimsonTorch).noGravity = true;
			if (blossom % 120 == 0 && owner == Main.myPlayer) Arms.Blast(Main.player[owner], npc.Center, 2f, blossomPower, blossomArm, 0.6f, Element.Fire, Attack.Skill, 0f);
		}

		public override void OnKill(NPC npc) {
			if (flare <= 0) return;
			var near = SpellGearPlayer.Near(npc.Center, 30f, npc.whoAmI);
			if (near.Count > 0) near[0].GetGlobalNPC<ArmMarks>().Light(Main.player[owner], flare, flarePower, flareArm);
		}
	}
}
