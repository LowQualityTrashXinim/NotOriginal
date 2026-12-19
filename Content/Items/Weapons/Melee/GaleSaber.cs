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
	/// <summary>Swings throw a short gust (pushes non-bosses). Hits stack Tailwind on the player (lost when hurt).</summary>
	public class GaleSaber : W5Sword
	{
		public override void SetDefaults() {
			Sword(15, 20, 4f, ItemRarityID.Blue, Item.sellPrice(silver: 40), 40);
			Item.shoot = ModContent.ProjectileType<GaleGust>();
			Item.shootSpeed = 9f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) => player.GetModPlayer<Wave7Player>().AddTailwind();

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Cloud, player.direction * 2f, 0, 150, default, 0.9f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 10).AddIngredient(ItemID.Feather, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 10).AddIngredient(ItemID.Feather, 4).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Gale Saber: a short-lived gust. Pierces, shoves non-boss enemies along its path, and gives Tailwind on hit.</summary>
	public class GaleGust : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 22;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.93f;
			Projectile.Opacity = Projectile.timeLeft / 22f;
			for (int i = 0; i < 2; i++) {
				Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Cloud, Projectile.velocity.X, Projectile.velocity.Y, 160, default, 1.1f);
				d.noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.6f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (!target.boss && target.knockBackResist > 0f) {
				target.velocity += Projectile.velocity.SafeNormalize(Vector2.UnitX) * 7f * target.knockBackResist;
				target.netUpdate = true;
			}
			Main.player[Projectile.owner].GetModPlayer<Wave7Player>().AddTailwind();
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>
	/// Gale Saber's Tailwind. Shows how many stacks you have and how long they last (each hit refreshes it to 2 s);
	/// the stacks themselves live on <see cref="Wave7Player.tailwind"/> and are lost when the buff ends or you're hurt.
	/// </summary>
	public class TailwindBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
		}

		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) {
			int stacks = Main.LocalPlayer.GetModPlayer<Wave7Player>().tailwind;
			tip = Description.Format(stacks, stacks * 5, stacks * 6);
		}
	}
}
