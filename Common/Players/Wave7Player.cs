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
		public int tailwindTime;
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

		public override void ResetEffects() {
			if (diving && Player.HeldItem.ModItem is not Content.Items.Weapons.Melee.Cratermaker) {
				diving = false;
			}
			if (tailwindTime > 0 && --tailwindTime == 0) {
				tailwind = 0;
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

		public override void OnHurt(Player.HurtInfo info) {
			tailwind = 0;
		}

		public void AddTailwind() {
			tailwind = Math.Min(5, tailwind + 1);
			tailwindTime = 120;
		}
	}
}
