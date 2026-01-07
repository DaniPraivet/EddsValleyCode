using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley.GameData.WorldMaps;
using StardewValley.WorldMaps;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace EddsValleyCode;

public class ModEntry : Mod
{
    internal static IMonitor ModMonitor;
    private static bool areaAdded = false;
    public override void Entry(IModHelper helper)
    {
        ModMonitor = Monitor;
        
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        helper.Events.GameLoop.ReturnedToTitle += this.OnReturnedToTitle;
    }

    private void OnSaveLoaded(object sender, SaveLoadedEventArgs e)
    {
        this.AddCustomMapArea();
    }

    private void OnReturnedToTitle(object sender, ReturnedToTitleEventArgs e)
    {
        areaAdded = false;
    }

    private void AddCustomMapArea()
    {
        if (areaAdded)
            return;

        try
        {
            var mapRegions = WorldMapManager.GetMapRegions().ToList();
            var valleyRegion = mapRegions.FirstOrDefault(r => r.Id == "Valley");

            if (valleyRegion == null)
            {
                ModMonitor.Log("No se pudo encontrar la región del mapa 'Valley'",  LogLevel.Error);
                
                ModMonitor.Log($"Regiones disponibles: {string.Join(", ", mapRegions.Select(r => r.Id))}", LogLevel.Debug);
                return;
            }

            if (valleyRegion.Data?.MapAreas == null)
            {
                ModMonitor.Log("valleyRegion.Data.MapAreas es null", LogLevel.Error);
            }

            if (valleyRegion.Data.MapAreas.Any(r => r.Id == "EddsValleyVillage"))
            {
                ModMonitor.Log("El MapArea 'EddsValleyVillage' ya existe en Data.MapAreas", LogLevel.Debug);
                areaAdded = true;
                return;
            }

            var areaData = new WorldMapAreaData
            {
                Id = "EddsValleyVillage",
                PixelArea = new Rectangle(124, 82, 10, 9),
                ScrollText = "Casa de Edd, Tom, Matt y Tord",
                Condition = null,
                Tooltips = new List<WorldMapTooltipData>
                {
                    new WorldMapTooltipData
                    {
                        Id = "EddsValleyVillageTooltip",
                        Text = "Casa de Edd, Tom, Matt y Tord",
                        PixelArea = new Rectangle(124, 82, 10, 9),
                        Condition = null,
                        KnownCondition = null
                    }
                },
                WorldPositions = new List<WorldMapAreaPositionData>
                {
                    new WorldMapAreaPositionData
                    {
                        Id = "EddsValleyVillagePosition",
                        LocationName = "EddsWorld_Eddsworld_Village",
                        TileArea = Rectangle.Empty,
                        Condition = null
                    }
                },
                Textures = new List<WorldMapTextureData>(),
                CustomFields = null
            };
            
            
            valleyRegion.Data.MapAreas.Add(areaData);
            
            
            var cachedAreasField = AccessTools.Field(typeof(MapRegion), "CachedMapAreas");
            if (cachedAreasField != null)
            {
                cachedAreasField.SetValue(valleyRegion, null);
            }
            
            var cachedPixelBoundsField = AccessTools.Field(typeof(MapArea), "CachedPixelBounds");
            if (cachedPixelBoundsField != null)
            {
                cachedPixelBoundsField.SetValue(valleyRegion, null);
            }
            areaAdded = true;
            
            ModMonitor.Log($"MapArea 'EddsValleyVillage' añadido", LogLevel.Info);
            
            var areas = valleyRegion.GetAreas();
            ModMonitor.Log($"Total de areas actuales: {areas.Length}", LogLevel.Info);
        }
        catch (System.Exception e)
        {
            ModMonitor.Log(e.Message, LogLevel.Error);
            throw;
        }
    }
}

