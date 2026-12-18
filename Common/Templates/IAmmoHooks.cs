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
	/// <summary>
	/// Wave 7 ranged weapons that fire real ammo implement this: every projectile they fire remembers the weapon
	/// (<see cref="Common.GlobalProjectiles.Wave7AmmoProjectile"/>) and calls these on the owner's client.
	/// </summary>
	public interface IAmmoHooks
	{
		void AmmoAI(Projectile p) { }
		void AmmoModifyHit(Projectile p, NPC target, ref NPC.HitModifiers modifiers) { }
		void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) { }
		bool AmmoTileCollide(Projectile p, Vector2 oldVelocity) => true;
	}
}
