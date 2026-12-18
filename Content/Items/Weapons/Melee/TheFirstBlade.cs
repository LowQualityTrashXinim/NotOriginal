using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using Terraria.GameContent;
using NotOriginal.Content.Projectiles;
using Terraria.GameContent.Drawing;

namespace NotOriginal.Content.Items.Weapons.Melee
{
    /// <summary>
    /// Every swing makes a rainbow Terra Blade style slash (it hits everything it sweeps through), and fires 2 to 5 of the
    /// signature attacks of the swords that came after it, each picked at random.
    /// </summary>
    public class TheFirstBlade : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 72;
            Item.height = 72;
            Item.damage = 330;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7f;
            Item.value = Item.sellPrice(gold: 30);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.useTurn = true;
            Item.scale = 1.3f;
            Item.shoot = ModContent.ProjectileType<FirstArc>();
            Item.shootSpeed = 12f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item60 with { Volume = 0.6f, Pitch = 0.2f }, player.Center);
            int part = (int)(damage * 0.4f);
            int count = Main.rand.Next(2, 6);
            for (int n = 0; n < count; n++)
            {
                Vector2 v = velocity.RotatedByRandom(0.25f);
                switch (Main.rand.Next(5))
                {
                    case 0:
                        for (int i = -1; i <= 1; i++)
                        {
                            SpawnMelee(source, player, position, v.RotatedBy(i * 0.15f) * 0.8f, ModContent.ProjectileType<ThornSeed>(), part / 2, knockback);
                        }
                        break;
                    case 1:
                        SpawnMelee(source, player, position, v, ModContent.ProjectileType<WaterWave>(), part, knockback);
                        break;
                    case 2:
                        SpawnMelee(source, player, position, v * 1.2f, ModContent.ProjectileType<MirrorbreakerBlade>(), part, knockback);
                        break;
                    case 3:
                        for (int i = -1; i <= 1; i++)
                        {
                            SpawnMelee(source, player, position, v.RotatedBy(i * 0.12f), ModContent.ProjectileType<SonicNote>(), part / 2, knockback);
                        }
                        break;
                    default:
                        FriendlyFallingStar.CallOn(source, Main.MouseWorld + new Vector2(Main.rand.NextFloat(-90f, 90f), 0f), part, player.whoAmI, DamageClass.Melee);
                        break;
                }
            }
            return false;
        }

        private static void SpawnMelee(IEntitySource source, Player player, Vector2 pos, Vector2 vel, int type, int damage, float kb)
        {
            Projectile p = Projectile.NewProjectileDirect(source, pos, vel, type, damage, kb, player.whoAmI);
            p.DamageType = DamageClass.Melee;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.RainbowMk2, 0, 0, 100, Main.hslToRgb(Main.rand.NextFloat(), 0.8f, 0.75f), 1.1f).noGravity = true;
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
    }

    /// <summary>
    /// The First Blade's slash: the shared Terra Blade style slash (<see cref="SwordSlash"/>), at True Excalibur size, in colours
    /// that slowly cycle through the rainbow like The Original's halo. Hits every enemy it sweeps through.
    /// </summary>
    public class FirstArc : SwordSlash
    {
        public override int Sword => ModContent.ItemType<TheFirstBlade>();

        private float Hue => (Main.GlobalTimeWrappedHourly * 0.35f + Projectile.whoAmI * 0.13f) % 1f;

        protected override Color BackColor => Main.hslToRgb(Hue, 0.75f, 0.35f);
        protected override Color MiddleColor => Main.hslToRgb((Hue + 0.08f) % 1f, 0.9f, 0.6f);
        protected override Color FrontColor => Main.hslToRgb((Hue + 0.16f) % 1f, 0.8f, 0.82f);
        protected override float ScaleMulti => 1f;
        protected override float ScaleAdder => 1.2f;
        protected override int MaxHits => -1;
        protected override ParticleOrchestraType? HitParticle => ParticleOrchestraType.RainbowRodHit;
    }
}
