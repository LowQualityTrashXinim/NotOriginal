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
	/// <summary>Club. Every hit adds a crack (3 s); the third shatters the target: a burst for 150% damage and five bouncing pebbles.</summary>
	public class Pebblebreaker : W5Sword
	{
		public override void SetDefaults() => Sword(13, 26, 6f, ItemRarityID.White, Item.sellPrice(silver: 20), 34);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			m.fractureTime = 180;
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(target.position, target.width, target.height, DustID.Stone).velocity *= 1.5f;
			}
			if (++m.fracture < 3) {
				return;
			}
			m.fracture = 0;
			SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.7f }, target.Center);
			int dmg = player.GetWeaponDamage(Item);
			W5.Burst(player.GetSource_ItemUse(Item), target.Center, 56f, (int)(dmg * 1.5f), 6f, player.whoAmI, W5Style.Sand, DamageClass.Melee);
			for (int i = 0; i < 5; i++) {
				Vector2 v = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-8f, -4f));
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, v, ModContent.ProjectileType<PebbleChip>(), dmg / 2, 2f, player.whoAmI);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.StoneBlock, 40).AddRecipeGroup(RecipeGroupID.Wood, 12).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Pebblebreaker: a pebble from a shattered crack. Falls, bounces twice.</summary>
	public class PebbleChip : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/ClawPebble";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.HitDirectionOverride = target.Center.X >= Main.player[Projectile.owner].Center.X ? 1 : -1;

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 12f);
			Projectile.rotation += Projectile.velocity.X * 0.05f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 2) {
				return true;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X * 0.7f;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
			}
			return false;
		}
	}
}
