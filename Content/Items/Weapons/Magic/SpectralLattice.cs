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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Chain bolt: on hit jumps to the nearest other enemy (3 jumps, 85% each), cycling red/green/blue debuffs.</summary>
	public class SpectralLattice : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(72, 9, 20, ModContent.ProjectileType<LatticeBolt>(), 11f, ItemRarityID.Yellow, Item.sellPrice(gold: 4), SoundID.Item72);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RadiantWingscale>(6).AddIngredient<PrismShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Spectral Lattice bolt. ai[0] = jump number (0-3), ai[1] = NPC it came from.</summary>
	public class LatticeBolt : ModProjectile
	{
		private static readonly Color[] tints = { new Color(255, 90, 90), new Color(110, 255, 130), new Color(110, 160, 255) };

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 1;
		}

		private Color Tint => tints[(int)Projectile.ai[0] % 3];

		public override void AI() => Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Vector2.Zero, 100, Tint, 1f).noGravity = true;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			switch ((int)Projectile.ai[0] % 3) {
				case 0:
					target.AddBuff(BuffID.OnFire3, 180);
					break;
				case 1:
					target.AddBuff(BuffID.Poisoned, 240);
					break;
				default:
					target.AddBuff(BuffID.Frostburn2, 180);
					break;
			}
			if (Projectile.ai[0] < 3 && Projectile.owner == Main.myPlayer) {
				NPC next = W5.ClosestExcept(target.Center, 400f, target.whoAmI);
				if (next != null) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, (next.Center - target.Center).SafeNormalize(Vector2.UnitX) * 11f, Type,
						Projectile.damage * 85 / 100, 0f, Projectile.owner, Projectile.ai[0] + 1, target.whoAmI);
				}
			}
		}

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[1] && Projectile.ai[0] > 0 ? false : null;

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, Tint);
			return false;
		}
	}
}
