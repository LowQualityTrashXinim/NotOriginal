using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>Per-player state for wave 7 weapons and accessories.</summary>
	public class Wave7Player : ModPlayer
	{
		// ---- melee
		public int tailwind;
		public int bark;
		public int barkTime;
		public bool diving;
		public int overwind;
		public bool tockNext;
		public bool currentTock;
		public int tickTime;
		public int heat;
		public int heatIdle;
		public int spectrum;
		public bool eclipseLight;
		public int verdictWord;
		public int quakeCooldown;

		// ---- ranged
		public int spin;
		public int spinIdle;
		public int overheat;
		public int nightShots;
		public int revolverShots;
		public int reload;
		public int pressure;
		public int gelShots;
		public readonly List<Vector2> longitudePoints = new();
		public uint longitudeTime;

		// ---- magic
		public bool duality;
		public readonly List<Vector2> hymn = new();

		public override void ResetEffects() {
			if (diving && Player.HeldItem.ModItem is not Content.Items.Weapons.Melee.Cratermaker) {
				diving = false;
			}
			if (barkTime > 0 && --barkTime == 0) {
				bark = 0;
			}
			if (tickTime > 0) {
				tickTime--;
			}
			if (quakeCooldown > 0) {
				quakeCooldown--;
			}
			if (reload > 0) {
				reload--;
			}
			if (overheat > 0) {
				overheat--;
			}
			if (spinIdle > 0) {
				spinIdle--;
			}
			else {
				spin = 0;
			}
			if (heatIdle > 0) {
				heatIdle--;
			}
			else if (heat > 0) {
				heat--;
			}
		}

		public override void PostUpdateEquips() {
			if (tailwind > 0) {
				Player.GetAttackSpeed(DamageClass.Melee) += 0.05f * tailwind;
				Player.moveSpeed += 0.06f * tailwind;
			}
			Player.statDefense += bark * 2;
			Player.GetAttackSpeed(DamageClass.Melee) += 0.06f * overwind;
		}

		public override void PostUpdateBuffs() {
			if (tailwind > 0 && !Player.HasBuff<Content.Items.Weapons.Melee.TailwindBuff>()) {
				tailwind = 0;
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			tailwind = 0;
			Player.ClearBuff(ModContent.BuffType<Content.Items.Weapons.Melee.TailwindBuff>());
		}

		/// <summary>Gale Saber: one more Tailwind stack (max 5), refreshing the buff to 2 s.</summary>
		public void AddTailwind() {
			tailwind = Math.Min(5, tailwind + 1);
			Player.AddBuff(ModContent.BuffType<Content.Items.Weapons.Melee.TailwindBuff>(), 120);
		}
	}
}
