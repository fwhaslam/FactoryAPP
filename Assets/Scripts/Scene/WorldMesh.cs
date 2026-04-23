// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System;
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using Scripts.Models;
using Scripts.Tools;
using Scripts.UI;

using FactoryModel.Builder;
using FactoryModel.Models;
using FactoryModel.Models.Enums;

using static FactoryModel.Models.Enums.TileTypeEnum;


public class WorldMesh : MonoBehaviour {

    // flat surface used to calculate click to map locations.
    //internal static readonly Plane WORLD_PLANE = new Plane( Vector3.back, 0 );

    // globally accessable game map.
    //static public FactoryModel.Models.Terrain Map;

    // public values
    public GameObject TileTemplate;
    public GameObject SeaTemplate;
    public GameObject WalkTemplate;
    public GameObject MineTemplate;
    public int MapSize;

    internal Transform TileHolderTFM;
    internal Material MaterialTemplate;

    internal GameObject[,] Tiles;
    internal float wide2,tall2;

    // Colors:
    internal static readonly Color SEA = new( 0.5f, 0.9f, 1.0f );     // light cyan
    internal static readonly Color SWAMP = new( 0.2f, 0.6f, 0.5f );   // dark cyan
    internal static readonly Color FOREST = new( 0.3f, 0.8f, 0.3f );  // dark green
    internal static readonly Color WOODS = new( 0.6f, 0.9f, 0.6f );     // mid green
    internal static readonly Color PLAINS = new( 0.9f, 1f, 0.8f );    // light green/brown
    internal static readonly Color DUNES = new( 0.8f, 0.8f, 0.3f );   // sandy yellow
    internal static readonly Color HILLS = new( 0.6f, 0.3f, 0.1f );   // dark brown
    internal static readonly Color PEAKS = new( 0.5f, 0.5f, 0.5f );   // mid grey


    internal static FactoryModel.Models.Terrain Map;

    // Start is called before the first frame update
    public void Start() {

        MissionGlobals.BuildMission( MapSize );
        Map = MissionGlobals.Mgr.Map;

        // common values
        wide2 = Map.Wide/2f;
        tall2 = Map.Tall/2f;

        // draw stuff
        MakeViewSettings();
        BuildWorld();
    }

    internal void MakeViewSettings(){

        var zmin = 3f;
        var zmax = Mathf.Clamp( MapSize, zmin, 100f );

        CameraHandler.viewSettingsRequest.Invoke( new ViewSettings(){
            Bounds = new Rect( -wide2, -tall2, Map.Wide, Map.Tall ),
            ZMin = zmin,
            ZMax = zmax,
            Tilt = (z) => { return Mathf.Lerp( 30f, 10, (z-zmin)/(zmax-zmin) ); }
        });
    }

//======================================================================================================================

    /// <summary>
    /// Percentage of model height, plus 'half cube' height to match 'sea level'
    /// </summary>
    /// <param name="tile"></param>
    /// <returns></returns>
    static public Vector3 TilePosition( Tile tile ) {
        return new Vector3( tile.Loc.X-Map.Wide/2f, tile.Loc.Y-Map.Tall/2f, 0.5f - tile.Height * 0.1f );
    }

    /// <summary>
    /// Same as tile position, minus half the height of a cube to be closer to camera
    /// </summary>
    /// <param name="tile"></param>
    /// <returns></returns>
    static public Vector3 FaciliityPosition( Tile tile ) {
        return new Vector3( tile.Loc.X-Map.Wide/2f, tile.Loc.Y-Map.Tall/2f,  -tile.Height * 0.1f);

    }
    static public string TileKey( Tile tile ) {
        return "Tile:"+tile.Loc.X+"/"+tile.Loc.Y;
    }

//======================================================================================================================

    internal Dictionary<TileTypeEnum,(Color,float)> TerrainInfo = new(){
        { Sea, ( SEA, 0.5f ) },
        { Swamp, ( SWAMP, 0.4f ) },
        { Dunes, ( DUNES, 0.3f ) },
        { Plains, ( PLAINS, 0.2f ) },
        { Woods, ( WOODS, 0.1f ) },
        { Forest, ( FOREST, 0.0f ) },
        { Hills, ( HILLS, -0.1f ) },
        { Peaks, ( PEAKS, -0.2f ) },
    };

    /// <summary>
    /// Translate terrain map tiles to game objects.
    /// </summary>
    internal void BuildWorld(){
        
        TileHolderTFM = new GameObject("TileHolder").transform;
        TileHolderTFM.parent = transform;
        MaterialTemplate = TileTemplate.GetComponent<MeshRenderer>().materials[0];

        MakeSea();

        Tiles = new GameObject[Map.Wide,Map.Tall];

        var midx = Map.Wide / 2f;
        var midy = Map.Tall / 2f;

        for (int ix=0;ix<Map.Wide;ix++) {
            for (int iy=0;iy<Map.Tall;iy++) {

                var guide = Map.Grid[ix,iy];
                var color = TerrainInfo[guide.Type].Item1;
                //var height = TileHeight(guide);

                var tile = Instantiate( TileTemplate, TileHolderTFM );
                Tiles[ix,iy] = tile;

                tile.name = TileKey(guide);
                tile.transform.localPosition = TilePosition(guide); //new Vector3( ix-midx, iy-midy, height );

                var tileMTL = Instantiate( MaterialTemplate );
                tile.GetComponent<MeshRenderer>().materials[0] = tileMTL;

                SetColor( tile, color );
                // hide water tiles
                if (guide.Type==TileTypeEnum.Sea) {
                    tile.SetActive(false);
                }
            }
        }
    }

    /// <summary>
    /// Use 'SeaTemplate' to make wide, flat surface that defines the 'ocean' under and surrounding the island.
    /// </summary>
    internal void MakeSea(){
        var work = Instantiate( SeaTemplate, transform );
        work.transform.localPosition = Vector3.zero;
        work.transform.localScale *= ( MapSize + 201 );     // NOTE: This QUAD is scale(-1) to flip the texture. 
        SetColor( work, SEA );
    }


    /// <summary>
    /// TODO: replace with a list of predefined materials with colors, and re-use those.
    /// </summary>
    /// <param name="tile"></param>
    /// <param name="color"></param>
    internal void SetColor( GameObject tile, Color color ) {
        tile.GetComponent<MeshRenderer>().material.SetColor( "_Color", color );
    }

}
