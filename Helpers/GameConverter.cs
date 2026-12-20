using System.Collections.Generic;
using System.Globalization;

namespace ArchipelaGalaxy.Helpers;
class GameConverter
{
    public static readonly string[] Galaxies = [
        "Sky Station Galaxy",
        "Yoshi Star Galaxy",
        "Spin-Dig Galaxy",
        "Fluffy Bluff Galaxy",
        "Rightside Down Galaxy",
        "Flip Swap Galaxy",
        "Bowser Jr.'s Fiery Flotilla",

        "Puzzle Plank Galaxy",
        "Hightail Falls Galaxy",
        "Boulder Bowl Galaxy",
        "Cosmic Cove Galaxy",
        "Wild Glide Galaxy",
        "Honeybloom Galaxy",
        "Bowser's Lava Lair",

        "Tall Trunk Galaxy",
        "Cloudy Court Galaxy",
        "Haunty Halls Galaxy",
        "Freezy Flake Galaxy",
        "Rolling Masterpiece Galaxy",
        "Beat Block Galaxy",
        "Bowser Jr.'s Fearsome Fleet",

        "Supermassive Galaxy",
        "Flipsville Galaxy",
        "Starshine Beach Galaxy",
        "Chompworks Galaxy",
        "Honeyhop Galaxy",
        "Sweet Mystery Galaxy",
        "Bowser's Gravity Gauntlet",

        "Space Storm Galaxy",
        "Slipsand Galaxy",
        "Shiverburn Galaxy",
        "Boo Moon Galaxy",
        "Upside Dizzy Galaxy",
        "Fleet Glide Galaxy",
        "Bowser Jr.'s Boom Bunker",

        "Melty Monster Galaxy",
        "Clockwork Ruins Galaxy",
        "Throwback Galaxy",
        "Battle Belt Galaxy",
        "Flash Black Galaxy",
        "Slimy Spring Galaxy",
        "Bowser's Galaxy Generator",

        "Mario Squared Galaxy",
        "Rolling Coaster Galaxy",
        "Twisty Trials Galaxy",
        "Stone Cyclone Galaxy",
        "Boss Blitz Galaxy",
        "Flip-Out Galaxy",
        "Grandmaster Galaxy"
    ];

    /*public const int[] NumStarBlocksPerWorld = [
        2,
        1,
        1,
        1,
        1,
        3,
        5
    ];*/

    public List<(byte galaxyId, byte typeId, byte i)> locIdNoScenario = [
        (0x03, 0x04, 0x03),
        (0x05, 0x04, 0x01),
        (0x05, 0x04, 0x05),
        (0x05, 0x04, 0x0A),
        (0x11, 0x0E, 0x08),
        (0x25, 0x0E, 0x01),
        (0x22, 0x0E, 0x04),
    ];
}