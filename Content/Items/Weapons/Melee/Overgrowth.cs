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
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Overgrowth : ModItem
	{
		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 56;
			Item.damage = 82;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Lime;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer || player.ownedProjectileCounts[ModContent.ProjectileType<VineEruption>()] >= 3) {
				return;
			}
			if (WorldHelper.TryFindGround(target.Center.X, target.Bottom.Y, out float groundY)) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), new Vector2(target.Center.X, groundY - 56f), Vector2.Zero,
					ModContent.ProjectileType<VineEruption>(), (int)(hit.SourceDamage * 0.6f), 6f, player.whoAmI);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Hunter's Snare: non-boss enemies are held in place.</summary>
	public class Snared : NPCDebuff { }

	/// <summary>Overgrowth's vine: erupts from the ground under its target.</summary>
	public class VineEruption : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/RootSpike";
		private const int Rise = 8;
		private const int Hold = 20;
		private const int Sink = 10;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 112;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Rise + Hold + Sink;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private float Extension {
			get {
				float t = Rise + Hold + Sink - Projectile.timeLeft;
				if (t < Rise) return t / Rise;
				if (t < Rise + Hold) return 1f;
				return MathHelper.Clamp(Projectile.timeLeft / (float)Sink, 0f, 1f);
			}
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			int visible = (int)(Projectile.height * Extension);
			return new Rectangle(projHitbox.X, projHitbox.Bottom - visible, projHitbox.Width, visible).Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			int visible = (int)(tex.Height * Extension);
			if (visible <= 0) {
				return false;
			}
			Main.EntitySpriteDraw(tex, Projectile.Bottom - Main.screenPosition, new Rectangle(0, 0, tex.Width, visible),
				Color.Lerp(lightColor, new Color(120, 220, 90), 0.5f), 0f, new Vector2(tex.Width / 2f, visible), 1f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			r.vineHits++;
			r.vineTime = 120;
			if (r.vineHits >= 3) {
				r.vineHits = 0;
				target.AddBuff(ModContent.BuffType<Snared>(), 60);
				for (int i = 0; i < 16; i++) {
					Dust.NewDustDirect(target.position, target.width, target.height, DustID.Grass, 0, -2f);
				}
			}
		}
	}

	/// <summary>Overgrowth's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class OvergrowthSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Overgrowth>();

		protected override Color BackColor => new Color(40, 90, 30);
		protected override Color MiddleColor => new Color(140, 210, 60);
		protected override Color FrontColor => new Color(220, 255, 170);
	}
}
