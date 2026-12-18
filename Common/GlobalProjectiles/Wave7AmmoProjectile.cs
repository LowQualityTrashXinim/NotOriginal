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

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>Links projectiles to the wave 7 weapon that fired them (see <see cref="IAmmoHooks"/>).</summary>
	public class Wave7AmmoProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public IAmmoHooks hooks;
		public int generation;
		public Vector2 spawnPos;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			spawnPos = projectile.Center;
			if (source is EntitySource_ItemUse use && use.Item?.ModItem is IAmmoHooks h && projectile.friendly) {
				hooks = h;
			}
		}

		public override void PostAI(Projectile projectile) => hooks?.AmmoAI(projectile);

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) => hooks?.AmmoModifyHit(projectile, target, ref modifiers);

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) => hooks?.AmmoHit(projectile, target, hit, damageDone);

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) => hooks?.AmmoTileCollide(projectile, oldVelocity) ?? true;

		public static Wave7AmmoProjectile Of(Projectile p) => p.GetGlobalProjectile<Wave7AmmoProjectile>();
	}
}
