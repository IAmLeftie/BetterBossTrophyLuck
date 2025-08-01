using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace BetterTrophyChance
{
    public class DownedBossSystem : ModSystem
    {
        public static int KingSlimeKills = 0;
        public static int EyeOfCthulhuKills = 0;
        public static int EaterOfWorldsKills = 0;
        public static int BrainOfCthulhuKills = 0;
        public static int QueenBeeKills = 0;
        public static int SkeletronKills = 0;
        public static int DeerclopsKills = 0;
        public static int DarkMageKills = 0;
        public static int OgreKills = 0;
        public static int BetsyKills = 0;
        public static int WallOfFleshKills = 0;
        public static int FlyingDutchmanKills = 0;
        public static int QueenSlimeKills = 0;
        public static int RetinazerKills = 0;
        public static int SpazmatismKills = 0;
        public static int DestroyerKills = 0;
        public static int SkeletronPrimeKills = 0;
        public static int PlanteraKills = 0;
        public static int GolemKills = 0;
        public static int PumpkingKills = 0;
        public static int MourningWoodKills = 0;
        public static int SantaNK1Kills = 0;
        public static int IceQueenKills = 0;
        public static int EverscreamKills = 0;
        public static int MartianSaucerKills = 0;
        public static int DukeFishronKills = 0;
        public static int EmpressOfLightKills = 0;
        public static int LunaticCultistKills = 0;
        public static int MoonLordKills = 0;

        public override void OnWorldLoad()
        {
            KingSlimeKills = 0;
            EyeOfCthulhuKills = 0;
            EaterOfWorldsKills = 0;
            BrainOfCthulhuKills = 0;
            QueenBeeKills = 0;
            SkeletronKills = 0;
            DeerclopsKills = 0;
            DarkMageKills = 0;
            OgreKills = 0;
            BetsyKills = 0;
            WallOfFleshKills = 0;
            FlyingDutchmanKills = 0;
            QueenSlimeKills = 0;
            RetinazerKills = 0;
            SpazmatismKills = 0;
            DestroyerKills = 0;
            SkeletronPrimeKills = 0;
            PlanteraKills = 0;
            GolemKills = 0;
            PumpkingKills = 0;
            MourningWoodKills = 0;
            SantaNK1Kills = 0;
            IceQueenKills = 0;
            EverscreamKills = 0;
            MartianSaucerKills = 0;
            DukeFishronKills = 0;
            EmpressOfLightKills = 0;
            LunaticCultistKills = 0;
            MoonLordKills = 0;
        }

        public override void OnWorldUnload()
        {
            KingSlimeKills = 0;
            EyeOfCthulhuKills = 0;
            EaterOfWorldsKills = 0;
            BrainOfCthulhuKills = 0;
            QueenBeeKills = 0;
            SkeletronKills = 0;
            DeerclopsKills = 0;
            DarkMageKills = 0;
            OgreKills = 0;
            BetsyKills = 0;
            WallOfFleshKills = 0;
            FlyingDutchmanKills = 0;
            QueenSlimeKills = 0;
            RetinazerKills = 0;
            SpazmatismKills = 0;
            DestroyerKills = 0;
            SkeletronPrimeKills = 0;
            PlanteraKills = 0;
            GolemKills = 0;
            PumpkingKills = 0;
            MourningWoodKills = 0;
            SantaNK1Kills = 0;
            IceQueenKills = 0;
            EverscreamKills = 0;
            MartianSaucerKills = 0;
            DukeFishronKills = 0;
            EmpressOfLightKills = 0;
            LunaticCultistKills = 0;
            MoonLordKills = 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["KingSlimeKills"] = KingSlimeKills;
            tag["EyeOfCthulhuKills"] = EyeOfCthulhuKills;
            tag["EaterOfWorldsKills"] = EaterOfWorldsKills;
            tag["BrainOfCthulhuKills"] = BrainOfCthulhuKills;
            tag["QueenBeeKills"] = QueenBeeKills;
            tag["SkeletronKills"] = SkeletronKills;
            tag["DeerclopsKills"] = DeerclopsKills;
            tag["DarkMageKills"] = DarkMageKills;
            tag["OgreKills"] = OgreKills;
            tag["BetsyKills"] = BetsyKills;
            tag["WallOfFleshKills"] = WallOfFleshKills;
            tag["FlyingDutchmanKills"] = FlyingDutchmanKills;
            tag["QueenSlimeKills"] = QueenSlimeKills;
            tag["RetinazerKills"] = RetinazerKills;
            tag["SpazmatismKills"] = SpazmatismKills;
            tag["DestroyerKills"] = DestroyerKills;
            tag["SkeletronPrimeKills"] = SkeletronPrimeKills;
            tag["PlanteraKills"] = PlanteraKills;
            tag["GolemKills"] = GolemKills;
            tag["PumpkingKills"] = PumpkingKills;
            tag["MourningWoodKills"] = MourningWoodKills;
            tag["SantaNK1Kills"] = SantaNK1Kills;
            tag["IceQueenKills"] = IceQueenKills;
            tag["EverscreamKills"] = EverscreamKills;
            tag["MartianSaucerKills"] = MartianSaucerKills;
            tag["DukeFishronKills"] = DukeFishronKills;
            tag["EmpressOfLightKills"] = EmpressOfLightKills;
            tag["LunaticCultistKills"] = LunaticCultistKills;
            tag["MoonLordKills"] = MoonLordKills;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            KingSlimeKills = (int)(tag.ContainsKey("KingSlimeKills") ? tag["KingSlimeKills"] : 0);
            EyeOfCthulhuKills = (int)(tag.ContainsKey("EyeOfCthulhuKills") ? tag["EyeOfCthulhuKills"] : 0);
            EaterOfWorldsKills = (int)(tag.ContainsKey("EaterOfWorldsKills") ? tag["EaterOfWorldsKills"] : 0);
            BrainOfCthulhuKills = (int)(tag.ContainsKey("BrainOfCthulhuKills") ? tag["BrainOfCthulhuKills"] : 0);
            QueenBeeKills = (int)(tag.ContainsKey("QueenBeeKills") ? tag["QueenBeeKills"] : 0);
            SkeletronKills = (int)(tag.ContainsKey("SkeletronKills") ? tag["SkeletronKills"] : 0);
            DeerclopsKills = (int)(tag.ContainsKey("DeerclopsKills") ? tag["DeerclopsKills"] : 0);
            DarkMageKills = (int)(tag.ContainsKey("DarkMageKills") ? tag["DarkMageKills"] : 0);
            OgreKills = (int)(tag.ContainsKey("OgreKills") ? tag["OgreKills"] : 0);
            BetsyKills = (int)(tag.ContainsKey("BetsyKills") ? tag["BetsyKills"] : 0);
            WallOfFleshKills = (int)(tag.ContainsKey("WallOfFleshKills") ? tag["WallOfFleshKills"] : 0);
            FlyingDutchmanKills = (int)(tag.ContainsKey("FlyingDutchmanKills") ? tag["FlyingDutchmanKills"] : 0);
            QueenSlimeKills = (int)(tag.ContainsKey("QueenSlimeKills") ? tag["QueenSlimeKills"] : 0);
            RetinazerKills = (int)(tag.ContainsKey("RetinazerKills") ? tag["RetinazerKills"] : 0);
            SpazmatismKills = (int)(tag.ContainsKey("SpazmatismKills") ? tag["SpazmatismKills"] : 0);
            DestroyerKills = (int)(tag.ContainsKey("DestroyerKills") ? tag["DestroyerKills"] : 0);
            SkeletronPrimeKills = (int)(tag.ContainsKey("SkeletronPrimeKills") ? tag["SkeletronPrimeKills"] : 0);
            PlanteraKills = (int)(tag.ContainsKey("PlanteraKills") ? tag["PlanteraKills"] : 0);
            GolemKills = (int)(tag.ContainsKey("GolemKills") ? tag["GolemKills"] : 0);
            PumpkingKills = (int)(tag.ContainsKey("PumpkingKills") ? tag["PumpkingKills"] : 0);
            MourningWoodKills = (int)(tag.ContainsKey("MourningWoodKills") ? tag["MourningWoodKills"] : 0);
            SantaNK1Kills = (int)(tag.ContainsKey("SantaNK1Kills") ? tag["SantaNK1Kills"] : 0);
            IceQueenKills = (int)(tag.ContainsKey("IceQueenKills") ? tag["IceQueenKills"] : 0);
            EverscreamKills = (int)(tag.ContainsKey("EverscreamKills") ? tag["EverscreamKills"] : 0);
            MartianSaucerKills = (int)(tag.ContainsKey("MartianSaucerKills") ? tag["MartianSaucerKills"] : 0);
            DukeFishronKills = (int)(tag.ContainsKey("DukeFishronKills") ? tag["DukeFishronKills"] : 0);
            EmpressOfLightKills = (int)(tag.ContainsKey("EmpressOfLightKills") ? tag["EmpressOfLightKills"] : 0);
            LunaticCultistKills = (int)(tag.ContainsKey("LunaticCultistKills") ? tag["LunaticCultistKills"] : 0);
            MoonLordKills = (int)(tag.ContainsKey("MoonLordKills") ? tag["MoonLordKills"] : 0);
        }

        //public override void NetSend(BinaryWriter writer)
        //{
        //    // Order of operations is important and has to match that of NetReceive
        //    var flags = new BitsByte();
        //    flags[0] = KingSlimeKills;
        //    flags[1] = EyeOfCthulhuKills;
        //    flags[2] = EaterOfWorldsKills;
        //    flags[3] = BrainOfCthulhuKills;
        //    flags[4] = QueenBeeKills;
        //    flags[5] = SkeletronKills;
        //    flags[6] = DeerclopsKills;
        //    flags[7] = DarkMageKills;
        //    flags[8] = OgreKills;
        //    flags[9] = BetsyKills;
        //    flags[10] = WallOfFleshKills;
        //    flags[11] = FlyingDutchmanKills;
        //    flags[12] = QueenSlimeKills;
        //    flags[13] = RetinazerKills;
        //    flags[14] = SpazmatismKills;
        //    flags[15] = DestroyerKills;
        //    flags[0] = SkeletronPrimeKills;
        //    flags[0] = PlanteraKills;
        //    flags[0] = GolemKills;
        //    flags[0] = PumpkingKills;
        //    flags[0] = MourningWoodKills;
        //    flags[0] = SantaNK1Kills;
        //    flags[0] = IceQueenKills;
        //    flags[0] = EverscreamKills;
        //    flags[0] = MartianSaucerKills;
        //    flags[0] = DukeFishronKills;
        //    flags[0] = EmpressOfLightKills;
        //    flags[0] = LunaticCultistKills;
        //    flags[0] = MoonLordKills;
        //    writer.Write(flags);
        //}

        //public override void NetReceive(BinaryReader reader)
        //{
        //    // Order of operations is important and has to match that of NetSend
        //    BitsByte flags = reader.ReadByte();
        //    downedWallOfFlesh = flags[0];
        //    downedEaterOfWorlds = flags[1];
        //    downedBrainOfCthulu = flags[2];
        //}
    }
}