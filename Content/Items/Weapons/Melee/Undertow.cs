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
	/// <summary>Swings throw a wave that flies out, then reverses and drags non-bosses toward the player. Caught enemies take +25% from the blade.</summary>
	public class Undertow : W5Sword
	{
		public override void SetDefaults() {
			Sword(50, 24, 5f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 50);
			Item.shoot = ModContent.ProjectileType<UndertowWave>();
			Item.shootSpeed = 11f;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (Wave7NPC.Of(target).undertow > 0) {
				modifiers.SourceDamage *= 1.25f;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.CobaltBar, 12).AddIngredient(ItemID.SharkFin, 3).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.PalladiumBar, 12).AddIngredient(ItemID.SharkFin, 3).AddTile(TileID.Anvils).Register();
		}
	}

	public class UndertowWave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/WaterWave";

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 70;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (++Projectile.localAI[0] == 22) {
				Projectile.ai[0] = 1f;
			}
			if (Projectile.ai[0] == 1f) {
				Vector2 to = owner.Center - Projectile.Center;
				if (to.Length() < 30f) {
					Projectile.Kill();
					return;
				}
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.Zero) * 12f, 0.15f);
			}
			else {
				Projectile.velocity *= 0.96f;
			}
			Projectile.rotation = Projectile.velocity.ToRotation();
			Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonWater, 0, 0, 100, default, 1.2f).noGravity = true;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.5f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC.Of(target).undertow = 120;
			if (Projectile.ai[0] == 1f && !target.boss && target.knockBackResist > 0f) {
				target.velocity = (Main.player[Projectile.owner].Center - target.Center).SafeNormalize(Vector2.Zero) * 8f * target.knockBackResist;
				target.netUpdate = true;
			}
		}
	}

	/// <summary>Undertow's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class UndertowSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Undertow>();

		protected override Color BackColor => new Color(20, 80, 120);
		protected override Color MiddleColor => new Color(60, 170, 220);
		protected override Color FrontColor => new Color(180, 240, 255);
	}
}
