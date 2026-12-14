# ⚠️ IMPORTANT NOTE ⚠️
My mods will no longer be available on The Forge.
Under The Forge's rules, mods that aren't released there aren't supported.
This means that if you run into an issue that might be related to one of my mods, you may be denied support or advised to remove the mod.
If you experience any issues with my mods, please join my [Discord](https://discord.gg/PD5TPQFKpa) for support.

# REQUIREMENTS & COMPATIBILITY
**SPT version:** `~4.1.6`  
**Dependencies:** None  
**FIKA compatibility:** Read `COMPATIBILITY AND LIMITATIONS` below  
**Recommended mod:** [Bodycam](https://github.com/notSENZE/Bodycam)  
**Known incompatibilities:** None that I know of

# ABOUT GOING DARK
The power goes out. The streets go dark. Time to flip down your NVGs.

**Going Dark** brings nighttime power outages to Streets of Tarkov, Reserve, Ground Zero, Interchange, Factory (night), Customs and Lighthouse.  
Map lights and illuminated signs shut down, while extraction lights are preserved.  
In dark areas, bots have a harder time spotting you and may switch on their equipped NVGs or weapon lights.

# FEATURES
Press `F12` and pick a mode. Blackouts can begin between 20:00 and 06:00 in-game. Once the power goes out, it stays out for the rest of the raid.

- `Permanent` guarantees a blackout on supported maps. The lights go out at the start of a night raid or when a daytime raid reaches 20:00.
- `RaidStartEvent` rolls the configured chance once at the start of a night raid. If the roll succeeds, you start in the dark.
- `MidRaidEvent` rolls the configured chance once per raid. If selected, the countdown starts when you enter a night raid or when an ongoing raid reaches 20:00.  
On Interchange, the blackout also shuts down and locks the power station.  

The default is `MidRaidEvent` with a 30% chance and a delay of 7–15 real minutes. When the blackout hits, you’ll hear the Hideout generator shut down.  
Set `Mid-Raid Sound Volume` to 0 for a silent blackout.

# COMPATIBILITY AND LIMITATIONS
- Some signs and surfaces can still look bright after their glow is gone.
- Mods that change map lighting or post-processing can affect how dark the raid looks.
- **FIKA**: Co-op compatibility is untested. If you try Going Dark with FIKA, use the same mod version and blackout settings on all clients.  
Blackout timing may differ between players.

# BUG REPORTS
If you encounter a bug or experience any issues with my mods, please include the following information in your report:

- **Description:** What happened, and what were you doing when the issue occurred?
- **BepInEx logs**
- **Server logs**
- **Screenshots or video recordings**, if available

Please submit your bug reports in the dedicated channel [on my Discord server](https://discord.com/channels/1551226098354753576/1552432219102904441).
