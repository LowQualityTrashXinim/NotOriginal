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

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>While it rains and you are outdoors, lightning strikes an enemy near you every 3s, dealing X damage</summary>
	public class Thunderhead : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 50f };

		int timer;

		public override void PostUpdate(Player player) {
			if (!Main.raining || !player.ZoneOverworldHeight || player.whoAmI != Main.myPlayer || ++timer < 180) return;
			timer = 0;
			List<NPC> near = Near(player.Center, 30f);
			if (near.Count == 0) return;
			NPC n = near[Main.rand.Next(System.Math.Min(3, near.Count))];
			Beam(player, n.Center - new Vector2(Main.rand.NextFloat(-60f, 60f), 600f), n.Center, Scaled(50f), W5Style.Electric);
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Thunder, n.Center);
		}
	}
}
