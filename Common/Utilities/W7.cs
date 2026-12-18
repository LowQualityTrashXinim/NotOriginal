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

namespace NotOriginal.Common.Utilities
{
	/// <summary>Small shared helpers for wave 7 weapons.</summary>
	public static class W7
	{
		/// <summary>
		/// For held (channelled) projectiles: keeps the owner using the item and the projectile alive, and spends the item's mana
		/// every <paramref name="manaEvery"/> ticks. Returns false (and kills the projectile) when the channel ends.
		/// </summary>
		public static bool Channel(Projectile p, int manaEvery) {
			Player owner = Main.player[p.owner];
			if (!owner.channel || owner.dead || owner.noItems || owner.CCed) {
				p.Kill();
				return false;
			}
			if (manaEvery > 0 && ++p.localAI[1] % manaEvery == 0 && p.owner == Main.myPlayer && !owner.CheckMana(owner.HeldItem, -1, true)) {
				p.Kill();
				return false;
			}
			owner.itemTime = owner.itemAnimation = 2;
			p.timeLeft = 2;
			owner.ChangeDir(Main.MouseWorld.X > owner.Center.X ? 1 : -1);
			owner.itemRotation = (Main.MouseWorld - owner.Center).ToRotation() * owner.direction + (owner.direction == -1 ? MathHelper.Pi : 0f);
			return true;
		}

		/// <summary>Mouse position, synced from the owner (only the owner's client knows the real cursor).</summary>
		public static Vector2 Cursor(Projectile p) {
			if (p.owner == Main.myPlayer) {
				Vector2 m = Main.MouseWorld;
				if (Vector2.DistanceSquared(m, new Vector2(p.ai[1], p.ai[2])) > 4f) {
					p.ai[1] = m.X;
					p.ai[2] = m.Y;
					p.netUpdate = true;
				}
			}
			return new Vector2(p.ai[1], p.ai[2]);
		}
	}
}
