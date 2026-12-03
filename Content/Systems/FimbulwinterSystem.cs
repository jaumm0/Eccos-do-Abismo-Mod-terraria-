using System;
using System.IO;
using EcosDoAbismo.Content.Items.Fimbulwinter;
using EcosDoAbismo.Content.NPCs.Fimbulwinter;
using EcosDoAbismo.Content.Projectiles.Fimbulwinter;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EcosDoAbismo.Content.Systems
{
	public class FimbulwinterSystem : ModSystem
	{
		internal const string TextPrefix = "Mods.EcosDoAbismo.Fimbulwinter.";
		internal const int FinalWave = 8;
		private const int ArenaRadius = 1840;
		private const int PortalCharge = 42;
		private static readonly int[] Goals = { 12, 10, 9, 7, 5, 3, 1, 1 };

		internal static bool HasStarted { get; private set; }
		internal static bool Completed { get; private set; }
		internal static int Wave { get; private set; }
		internal static int Kills { get; private set; }
		internal static Vector2 Anchor { get; private set; }
		internal static bool Active => Wave > 0;
		internal static int WaveGoal => Active ? Goals[Wave - 1] : 0;

		private int spawnDelay;
		private bool wasDay;
		private Vector2 pendingSpawn;
		private int charge;

		public override void OnWorldLoad() {
			HasStarted = Completed = false;
			Wave = Kills = 0;
			Anchor = Vector2.Zero;
			wasDay = Main.dayTime;
			spawnDelay = charge = 0;
		}
		public override void OnWorldUnload() => OnWorldLoad();

		internal static string Text(string key, params object[] args) => Language.GetTextValue(TextPrefix + key, args);
		internal static bool InArena(Player player) => Active && IsSurfacePlayer(player) &&
			Math.Abs(player.Center.X - Anchor.X) <= ArenaRadius &&
			Math.Abs(player.Center.Y - Anchor.Y) <= 800f;

		private static bool IsSurfacePlayer(Player player) =>
			player.active && !player.dead && player.Center.Y <= (Main.worldSurface + 12) * 16.0;

		internal static bool MaySummon(Player player) =>
			IsSurfacePlayer(player) && DownedBossSystem.downedFenrir && !Main.dayTime &&
			!Active && !SubworldSystem.AnyActive() && !VoidNightSystem.voidNightActive &&
			Main.invasionType == 0 && !Main.pumpkinMoon && !Main.snowMoon && !Main.bloodMoon;

		internal bool Start(Player player) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !MaySummon(player))
				return false;
			HasStarted = true;
			Wave = 1;
			Kills = 0;
			Anchor = player.Center;
			charge = 0;
			spawnDelay = 100;
			Announce("Start");
			Sync();
			return true;
		}

		internal static void ReceiveSummon(int sender) {
			if (Main.netMode != NetmodeID.Server || sender < 0 || sender >= Main.maxPlayers)
				return;
			Player player = Main.player[sender];
			Item horn = player.HeldItem;
			if (horn.ModItem is not ChifreDeNiflheim || horn.stack <= 0 ||
				!player.GetModPlayer<FimbulwinterPlayer>().EventQuestAccepted ||
				!ModContent.GetInstance<FimbulwinterSystem>().Start(player))
				return;
			if (--horn.stack <= 0)
				horn.TurnToAir();
			NetMessage.SendData(MessageID.SyncEquipment, number: sender, number2: player.selectedItem);
		}

		public override void PostUpdateWorld() {
			if (Main.netMode == NetmodeID.MultiplayerClient || SubworldSystem.AnyActive())
				return;
			bool nightfall = wasDay && !Main.dayTime;
			wasDay = Main.dayTime;
			if (!Active) {
				if (nightfall && HasStarted && Main.rand.NextBool(20)) {
					foreach (Player player in Main.ActivePlayers) {
						if (Start(player))
							break;
					}
				}
				return;
			}
			if (Main.dayTime) {
				Finish(false);
				return;
			}
			if (charge > 0) {
				if (--charge == 0)
					ReleaseSpawn();
				return;
			}
			if (spawnDelay > 0) {
				spawnDelay--;
				return;
			}

			int type = TypeForWave(Wave);
			int alive = NPC.CountNPCS(type);
			int limit = Wave >= 7 ? 1 : Wave <= 3 ? 5 : 3;
			if (alive >= limit || Kills + alive >= WaveGoal)
				return;
			foreach (Player player in Main.ActivePlayers) {
				if (!InArena(player) || !FindSpawn(player, type, out pendingSpawn))
					continue;
				charge = PortalCharge;
				Projectile.NewProjectile(new EntitySource_WorldEvent(), pendingSpawn, Vector2.Zero,
					ModContent.ProjectileType<FendaDeNiflheim>(), 0, 0f, Main.myPlayer);
				break;
			}
			spawnDelay = 32;
		}

		private static bool FindSpawn(Player player, int type, out Vector2 place) {
			NPC sample = ContentSamples.NpcsByNetId[type];
			Point origin = player.Center.ToTileCoordinates();
			for (int attempt = 0; attempt < 24; attempt++) {
				int tx = origin.X + (Main.rand.NextBool() ? 1 : -1) * Main.rand.Next(30, 56);
				if (Math.Abs(tx * 16f - Anchor.X) > ArenaRadius - 64)
					continue;
				if (sample.noGravity) {
					int ty = origin.Y - Main.rand.Next(7, 20);
					if (WorldGen.InWorld(tx, ty, 22)) {
						place = new Point(tx, ty).ToWorldCoordinates();
						if (SpaceFor(sample, place))
							return true;
					}
					continue;
				}
				for (int ty = origin.Y - 16; ty < origin.Y + 20; ty++) {
					if (!WorldGen.InWorld(tx, ty, 22))
						continue;
					Tile ground = Main.tile[tx, ty];
					if (!WorldGen.SolidTile(tx, ty) && !(ground.HasTile && Main.tileSolidTop[ground.TileType]))
						continue;
					place = new Vector2(tx * 16f + 8f, ty * 16f - sample.height / 2f - 1f);
					if (SpaceFor(sample, place))
						return true;
				}
			}
			place = default;
			return false;
		}

		private static bool SpaceFor(NPC sample, Vector2 center) {
			Vector2 top = center - new Vector2(sample.width, sample.height) / 2f;
			return !Collision.SolidCollision(top, sample.width, sample.height) &&
				!Collision.LavaCollision(top, sample.width, sample.height);
		}

		private void ReleaseSpawn() {
			int type = TypeForWave(Wave);
			NPC sample = ContentSamples.NpcsByNetId[type];
			if (!SpaceFor(sample, pendingSpawn))
				return;
			foreach (Player player in Main.ActivePlayers) {
				if (!InArena(player))
					continue;
				int index = NPC.NewNPC(new EntitySource_WorldEvent(), (int)pendingSpawn.X,
					(int)(pendingSpawn.Y + sample.height / 2f), type, Target: player.whoAmI);
				if (index < Main.maxNPCs)
					Main.npc[index].netUpdate = true;
				return;
			}
		}

		internal static int TypeForWave(int wave) => wave switch {
			1 => ModContent.NPCType<Draugr>(),
			2 => ModContent.NPCType<LoboDeNiflheim>(),
			3 => ModContent.NPCType<ArqueiroDoInverno>(),
			4 => ModContent.NPCType<FeiticeiraDoInverno>(),
			5 => ModContent.NPCType<BerserkerDoInverno>(),
			6 => ModContent.NPCType<WyvernCongelada>(),
			7 => ModContent.NPCType<JotunnAncestral>(),
			8 => ModContent.NPCType<Hrodgar>(),
			_ => 0
		};

		internal void ReportKill(int type) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !Active || type != TypeForWave(Wave))
				return;
			Kills++;
			if (Kills < WaveGoal) {
				Sync();
				return;
			}
			if (Wave == FinalWave) {
				Finish(true);
				return;
			}
			Wave++;
			Kills = 0;
			charge = 0;
			spawnDelay = 85;
			Announce("WaveStarted", Wave);
			Sync();
		}

		private static void Finish(bool won) {
			if (won)
				Completed = true;
			Wave = Kills = 0;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.ModNPC is not FimbulwinterEnemy || npc.life <= 0)
					continue;
				npc.active = false;
				if (Main.netMode == NetmodeID.Server)
					NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
			}
			foreach (Projectile projectile in Main.ActiveProjectiles) {
				if (projectile.ModProjectile is FimbulwinterHazard)
					projectile.Kill();
			}
			Announce(won ? "Victory" : "Dawn");
			Sync();
		}

		private static void Announce(string key, params object[] args) {
			Color color = new(133, 220, 249);
			if (Main.netMode == NetmodeID.Server)
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(TextPrefix + key, args), color);
			else
				Main.NewText(Text(key, args), color);
		}

		private static void Sync() {
			if (Main.netMode == NetmodeID.Server)
				NetMessage.SendData(MessageID.WorldData);
		}

		public override void SaveWorldData(TagCompound tag) {
			tag["fimbulStarted"] = HasStarted;
			tag["fimbulCompleted"] = Completed;
			if (!Active)
				return;
			tag["fimbulWave"] = Wave;
			tag["fimbulKills"] = Kills;
			tag["fimbulX"] = Anchor.X;
			tag["fimbulY"] = Anchor.Y;
		}
		public override void LoadWorldData(TagCompound tag) {
			HasStarted = tag.GetBool("fimbulStarted");
			Completed = tag.GetBool("fimbulCompleted");
			RestoreProgress(tag.GetInt("fimbulWave"), tag.GetInt("fimbulKills"),
				new Vector2(tag.GetFloat("fimbulX"), tag.GetFloat("fimbulY")));
		}

		public override void NetSend(BinaryWriter writer) {
			writer.Write(HasStarted);
			writer.Write(Completed);
			writer.Write((byte)Wave);
			writer.Write((byte)Kills);
			writer.Write(Anchor.X);
			writer.Write(Anchor.Y);
		}
		public override void NetReceive(BinaryReader reader) {
			HasStarted = reader.ReadBoolean();
			Completed = reader.ReadBoolean();
			RestoreProgress(reader.ReadByte(), reader.ReadByte(), new Vector2(reader.ReadSingle(), reader.ReadSingle()));
		}
		private static void RestoreProgress(int wave, int kills, Vector2 anchor) {
			Wave = Math.Clamp(wave, 0, FinalWave);
			Kills = Active ? Math.Clamp(kills, 0, WaveGoal - 1) : 0;
			Anchor = anchor;
		}
	}
}
