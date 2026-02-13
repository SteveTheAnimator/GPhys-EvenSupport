using Even;
using Even.Commands;
using Even.Utils;
using GPhys.Abstracts;
using GPhys.Types;
using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPhys.EvenSupport
{
    public class EvenSteven : IGPhysPlugin
    {
        public string PluginName => "GPhys Even Support";
        public string Version => "1.0.0";

        public List<Command> commands = new List<Command>() {
            new Command(
                name: "ping",
                category: "Miscellaneous",
                description: "Tests Even command registration",
                action: () => {
                    try {
                        Notification.Show(
                            message: "Pong!",
                            durationSeconds: 1,
                            playSound: true,
                            vibrate: true
                        );
                    } catch (Exception e) {
                        Debug.LogError("Command failed: " + e.Message);
                    }
                },
                keywords: new string[] { "ping pong", "test" }
            ),

new Command(
    name: "gphys cleanup",
    category: "GPhys",
    description: "Removes all spawned GPhys objects.",
    action: () => {
        GPhys.Plugin.Instance.Cleanup();
        Notification.Show("GPhys: Cleaned up all objects.", 1, true, true);
    },
    keywords: new string[] { "cleanup", "remove all", "clear objects" }
),

new Command(
    name: "gphys kill player",
    category: "GPhys",
    description: "Kills the player (sets health to zero).",
    action: () => {
        GTHealth.Instance?.Damage(1000f);
        Notification.Show("GPhys: Player killed.", 1, true, true);
    },
    keywords: new string[] { "kill player", "suicide", "die" }
),

new Command(
    name: "gphys heal player",
    category: "GPhys",
    description: "Restores player health to maximum.",
    action: () => {
        GTHealth.Instance?.SetHealth(GTHealth.Instance.maxHealth);
        Notification.Show("GPhys: Player healed.", 1, true, true);
    },
    keywords: new string[] { "heal player", "restore health" }
),

new Command(
    name: "gphys godmode",
    category: "GPhys",
    description: "Toggles player god mode.",
    action: () => {
        if (GTHealth.Instance != null) {
            GTHealth.Instance.godMode = !GTHealth.Instance.godMode;
            Notification.Show("GPhys: GodMode " + (GTHealth.Instance.godMode ? "Enabled" : "Disabled"), 1, true, true);
        }
    },
    keywords: new string[] { "godmode", "toggle god", "invincible" }
),

new Command(
    name: "gphys kill all npcs",
    category: "GPhys",
    description: "Kills all spawned GNPCs.",
    action: () => {
        foreach (var npc in GPhys.Plugin.EmulateFindGNPC())
            npc?.TakeDamage(float.MaxValue);
        Notification.Show("GPhys: All NPCs killed.", 1, true, true);
    },
    keywords: new string[] { "kill npcs", "kill all", "npcs die" }
),

new Command(
    name: "gphys heal all npcs",
    category: "GPhys",
    description: "Heals all spawned GNPCs to max health.",
    action: () => {
        foreach (var npc in GPhys.Plugin.EmulateFindGNPC())
            npc?.Heal(npc.maxHealth);
        Notification.Show("GPhys: All NPCs healed.", 1, true, true);
    },
    keywords: new string[] { "heal npcs", "heal all", "npcs heal" }
),

new Command(
    name: "gphys toggle npc thinking",
    category: "GPhys",
    description: "Toggles global GNPC thinking.",
    action: () => {
        GNPC.globalDisableThinking = !GNPC.globalDisableThinking;
        Notification.Show("GPhys: NPC Thinking " + (GNPC.globalDisableThinking ? "Disabled" : "Enabled"), 1, true, true);
    },
    keywords: new string[] { "npc thinking", "toggle thinking", "pause npcs" }
),

new Command(
    name: "gphys spawn toolgun",
    category: "GPhys",
    description: "Spawns a ToolGun in your right hand.",
    action: () => {
        GPhys.Plugin.Instance.SpawnToolGun(HEVSuit.Instance.rightHEVHand.handTransform.position, Quaternion.identity);
        Notification.Show("GPhys: ToolGun spawned.", 1, true, true);
    },
    keywords: new string[] { "toolgun", "spawn toolgun" }
),

new Command(
    name: "gphys spawn physgun",
    category: "GPhys",
    description: "Spawns a PhysGun in your right hand.",
    action: () => {
        GPhys.Plugin.Instance.SpawnPhysGun(HEVSuit.Instance.rightHEVHand.handTransform.position, Quaternion.identity);
        Notification.Show("GPhys: PhysGun spawned.", 1, true, true);
    },
    keywords: new string[] { "physgun", "spawn physgun" }
)
        };

        public void Cleanup()
        {
        }

        public void Initialize(Plugin instance)
        {
            Harmony inst = new Harmony("com.GPhys.EvenSupport");
            inst.PatchAll();

            commands.ForEach(cmd =>
            {
                if (!Register(cmd)) Debug.LogError($"Failed to register command: {cmd.Name}");
            });
        }

        public bool Register(Command cmd)
        {
            bool didWork = false;
            try
            {
                didWork = CommandAPI.Register(cmd);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to register command {cmd.Name}: {ex.Message}");
            }
            return didWork;
        }

        public void OnGUI()
        {
        }

        public void RegisterSpawnables()
        {
        }

        public void Update()
        {
        }

        [HarmonyPatch(typeof(Notification), "Show")]
        public class NotificationPatch
        {
            public static bool Prefix(string message, float durationSeconds = 0.6f, bool playSound = false, bool vibrate = false)
            {
                if (Settings.IsEnabled("even_notifications"))
                {
                    GPhys.Types.NotificationSystem.Instance.ShowNotification(NotificationSystem.NotificationType.Hint, message, durationSeconds);
                    if (playSound)
                    {
                        Audio.PlaySound("notification.wav", 1.3f);
                    }

                    if (vibrate)
                    {
                        GorillaTagger.Instance.StartVibration(forLeftController: true, 0.1f, 0.1f);
                        GorillaTagger.Instance.StartVibration(forLeftController: false, 0.1f, 0.1f);
                    }
                }
                return false;
            }
        }
    }
}