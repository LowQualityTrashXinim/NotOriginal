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
	/// <summary>Heat (0-100): +8 per hit, cools after 2 s. Full heat: swings fire crescents. Right-click (40+): vent a burst scaled by heat.</summary>
	public class CoronalEdge : W5Sword
	{
		public override void SetDefaults() {
			Sword(190, 18, 6f, ItemRarityID.Red, Item.sellPrice(gold: 12), 58);
			Item.shoot = ModContent.ProjectileType<SolarCrescent>();
			Item.shootSpeed = 14f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			return player.altFunctionUse != 2 || player.GetModPlayer<Wave7Player>().heat >= 40;
		}

		public override bool CanShoot(Player player) => player.altFunctionUse != 2 && player.GetModPlayer<Wave7Player>().heat >= 100;

		public override bool? UseItem(Player player) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (player.altFunctionUse == 2 && player.ItemAnimationJustStarted && w.heat >= 40) {
				SoundEngine.PlaySound(SoundID.Item74, player.Center);
				if (player.whoAmI == Main.myPlayer) {
					float heat = w.heat;
					W5.Burst(player.GetSource_ItemUse(Item), player.Center, 120f + heat * 1.2f, (int)(player.GetWeaponDamage(Item) * (1f + heat / 40f)), 9f, player.whoAmI, W5Style.Fire, DamageClass.Melee);
				}
				w.heat = 0;
			}
			return null;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			w.heat = Math.Min(100, w.heat + 8);
			w.heatIdle = 120;
			target.AddBuff(BuffID.Daybreak, 120);
		}

		public override void HoldItem(Player player) {
			int heat = player.GetModPlayer<Wave7Player>().heat;
			if (Main.rand.Next(100) < heat / 2) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.SolarFlare, 0, -2f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentSolar, 18).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class SolarCrescent : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/CrescentMoon";

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.SolarFlare, 0, 0, 100, default, 1f).noGravity = true;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.7f;

		public override Color? GetAlpha(Color lightColor) => new Color(255, 170, 70, 120);
	}

	/// <summary>CoronalEdge's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class CoronalEdgeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<CoronalEdge>();

		private float Heat => Main.player[Projectile.owner].GetModPlayer<Wave7Player>().heat / 100f;

		protected override Color BackColor => new Color(160, 50, 10);
		protected override Color MiddleColor => Color.Lerp(new Color(255, 120, 30), new Color(255, 230, 150), Heat);
		protected override Color FrontColor => Color.Lerp(new Color(255, 200, 120), Color.White, Heat);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => 6;
	}
}
