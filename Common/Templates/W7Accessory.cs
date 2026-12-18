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

namespace NotOriginal.Common.Templates
{
	/// <summary>Wave 7 accessory: sets its flag on <see cref="Common.Players.Wave7AccessoryPlayer"/> every tick it's worn.</summary>
	public abstract class W7Accessory : ModItem
	{
		protected abstract int Rarity { get; }
		protected virtual int Value => Item.sellPrice(gold: 1);
		protected virtual int Defense => 0;

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.value = Value;
			Item.defense = Defense;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) => Apply(player, player.GetModPlayer<Wave7AccessoryPlayer>());

		protected abstract void Apply(Player player, Wave7AccessoryPlayer a);
	}
}
