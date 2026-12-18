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

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hammer. Hits (at most twice a second) drop three bouncing spike balls around the target.</summary>
	public class LihzahrdCrusher : W5Sword
	{
		public override void SetDefaults() => Sword(105, 36, 9f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), 56);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (w.quakeCooldown > 0) {
				return;
			}
			w.quakeCooldown = 30;
			for (int i = -1; i <= 1; i++) {
				Vector2 at = target.Center + new Vector2(i * 70f, -220f);
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), at, new Vector2(i * 1.5f, 6f), ModContent.ProjectileType<TempleSpikeBall>(), player.GetWeaponDamage(Item) / 2, 3f, player.whoAmI);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LihzahrdBrick, 40).AddIngredient(ItemID.BeetleHusk, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class TempleSpikeBall : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SpikyBallTrap;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.06f;
			if (Projectile.localAI[0]++ < 12) {
				Projectile.tileCollide = false;
			}
			else {
				Projectile.tileCollide = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
				Projectile.velocity.X += Main.rand.NextFloat(-2f, 2f);
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			return false;
		}
	}
}
