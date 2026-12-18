using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Right-click to parry: for a third of a second, a hit is negated entirely and answered with a crossing counter-slash,
	/// and your next blade hit ripostes for triple damage.
	/// </summary>
	public class Riposte : W5Sword
	{
		public override void SetDefaults() => Sword(48, 14, 3f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 40);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (player.altFunctionUse == 2) {
				if (w.parryCooldown > 0) {
					return false;
				}
				Item.useStyle = ItemUseStyleID.Thrust;
				Item.noMelee = true;
				return true;
			}
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = false;
			return true;
		}

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2 && player.ItemAnimationJustStarted) {
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				w.parryWindow = 20;
				w.parryCooldown = 60;
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.6f }, player.Center);
			}
			return null;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.riposteReady) {
				w.riposteReady = false;
				modifiers.SourceDamage *= 3f;
				modifiers.SetCrit();
				SoundEngine.PlaySound(SoundID.Item37, target.Center);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().riposteReady) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Silver, 0, 0, 100, default, 1.3f).noGravity = true;
			}
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.parryWindow > 0 && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 16f, Main.rand.NextFloat(-14f, 14f)), DustID.Silver, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Riposte: the crossing counter-slash after a successful parry. Hits everything in it once.</summary>
	public class RiposteSlash : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 110;
			Projectile.height = 110;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 14;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.3f }, Projectile.Center);
			}
			Projectile.Opacity = Projectile.timeLeft / 14f;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetCrit();

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float grow = 0.6f + (14 - Projectile.timeLeft) / 14f * 0.6f;
			Color c = new Color(230, 235, 255, 0) * Projectile.Opacity;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(tex, pos, null, c, MathHelper.PiOver4, tex.Size() / 2f, grow, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, c, -MathHelper.PiOver4, tex.Size() / 2f, grow, SpriteEffects.None, 0);
			return false;
		}
	}
}
