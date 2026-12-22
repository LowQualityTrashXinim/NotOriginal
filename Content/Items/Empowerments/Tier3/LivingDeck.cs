using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;
using M = NotOriginal.Content.Items.Weapons.Melee;
using R = NotOriginal.Content.Items.Weapons.Ranged;

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>Each spell card you use leaves a spectral copy that circles you (up to 3) Your weapon hits spend one to cast its card again at 40% damage (CD: 1s) Utility cards and cards that cost life aren't copied</summary>
	public class LivingDeck : Empowerment
	{
		public override int Cost => 3;

		readonly List<CardDef> copies = new List<CardDef>();
		int cooldown;

		public override void OnCardCast(Player player, CardDef card) {
			if (card.Types.HasFlag(CardType.Utility) || card.Name is "Overload" or "BloodPact" or "FinalGambit" or "WildCard" or "CopyCard" or "Quickdraw" or "DoubleCast" or "Amplify") return;
			if (copies.Count >= 3) copies.RemoveAt(0);
			copies.Add(card);
		}

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
			for (int i = 0; i < copies.Count; i++) {
				float a = Main.GameUpdateCount * 0.05f + MathHelper.TwoPi * i / copies.Count;
				if (Main.rand.NextBool(3)) Dust.NewDustPerfect(player.Center + a.ToRotationVector2() * 40f, DustID.GoldFlame, Vector2.Zero).noGravity = true;
			}
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (cooldown > 0 || copies.Count == 0 || !WeaponHit(item, proj)) return;
			cooldown = 60;
			CardDef card = copies[0];
			copies.RemoveAt(0);
			player.GetModPlayer<SpellGearPlayer>().FreeCast(card, 0.4f);
		}
	}
}
