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
	/// <summary>Bubble: a non-boss it touches is lifted (Wave7NPC.bubbled) for 2 s, taking +20% magic from you. Bosses: 150% burst.</summary>
	public class AbyssalConch : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(42, 10, 28, ModContent.ProjectileType<TrapBubble>(), 6f, ItemRarityID.Pink, Item.sellPrice(gold: 4), SoundID.Item85, false);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class TrapBubble : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Cantor/HostileBubble";

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.velocity *= 0.98f;
			Projectile.velocity.Y -= 0.03f;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (target.boss) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (!target.boss) {
				Wave7NPC.Of(target).bubbled = 120;
			}
			SoundEngine.PlaySound(SoundID.Item54, target.Center);
		}
	}
}
