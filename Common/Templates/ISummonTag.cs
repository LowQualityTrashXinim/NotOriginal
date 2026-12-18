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

namespace NotOriginal.Common.Templates
{
	/// <summary>Wave 7 whip tags implement this; <see cref="Common.GlobalNPCs.Wave7NPC"/> calls it for every minion or sentry hit on a tagged enemy.</summary>
	public interface ISummonTag
	{
		/// <summary>Flat tag damage, scaled by the projectile's tag multiplier.</summary>
		int TagDamage { get; }

		void ModifyMinionHit(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			modifiers.FlatBonusDamage += TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
		}

		void OnMinionHit(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) { }
	}
}
