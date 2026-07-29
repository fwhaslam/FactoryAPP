// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System;
using System.Collections.Generic;

using UnityEditor;
using UnityEngine;

using Scripts.Models;
using Scripts.Tools;
using Scripts.UI;

using static Scripts.Scene.TerrainColors;
//using static Scripts.Models.MissionGlobals;

using FactoryModel.Builder;
using FactoryModel.Models;
using FactoryModel.Models.Constants;

using static FactoryModel.Models.Constants.TileType;
using static FactoryModel.Models.Constants.SiteType;
using FactoryModel.Models.Sites;

namespace Scripts.Scene {

    internal class TerrainColors {

        internal static readonly Color SEA = new( 0.5f, 0.9f, 1.0f );     // light cyan
        internal static readonly Color SWAMP = new( 0.2f, 0.6f, 0.5f );   // dark cyan
        internal static readonly Color FOREST = new( 0.3f, 0.8f, 0.3f );  // dark green
        internal static readonly Color WOODS = new( 0.6f, 0.9f, 0.6f );     // mid green
        internal static readonly Color PLAINS = new( 0.9f, 1f, 0.8f );    // light green/brown
        internal static readonly Color DUNES = new( 0.8f, 0.8f, 0.3f );   // sandy yellow
        internal static readonly Color HILLS = new( 0.6f, 0.3f, 0.1f );   // dark brown
        internal static readonly Color PEAKS = new( 0.5f, 0.5f, 0.5f );   // mid grey

        internal static readonly Dictionary<TileType,Color> TerrainTypeColorMap = new(){
            { Sea, SEA },
            { Swamp, SWAMP },
            { Dunes, DUNES },
            { Plains, PLAINS },
            { Woods, WOODS },
            { Forest, FOREST },
            { Hills, HILLS },
            { Peaks, PEAKS },
        };
    }

    public class DisplayMission : MonoBehaviour {

        internal static float HEIGHT_STEP = 0.06f;

        // public values
        public GameObject TileTemplate;
        public GameObject SeaTemplate;

        public int MapSize;

        // internal values
        internal Transform TileHolderTFM;
        internal Transform SiteHolderTFM;
        internal Material MaterialTemplate;
        //internal float wide2,tall2;

        // attach event listeners before anything else.
        public void Awake() {

            MissionGlobals.missionStart.AddListener( DrawMission );
            MissionGlobals.missionChange.AddListener( UpdateMission );

        }

        // Start is called before the first frame update
        public void Start() {
        
            // store world objects
            TileHolderTFM = new GameObject("TileHolder").transform;
            TileHolderTFM.parent = transform;
            
            SiteHolderTFM = new GameObject("SiteHolder").transform;
            SiteHolderTFM.parent = transform;

            // prepare global storage
            MissionGlobals.BuildMission( MapSize );

        }

        /// <summary>
        /// Settings to control the Camera.
        /// </summary>
        internal void MakeViewSettings(){

            var zmin = 3f;
            var zmax = Mathf.Clamp( MapSize, zmin, 100f );

            var wide2 = Map.Wide/2f;
            var tall2 = Map.Tall/2f;
            CameraHandler.viewSettingsRequest.Invoke( new ViewSettings(){
                Bounds = new Rect( -wide2, -tall2, Map.Wide, Map.Tall ),
                ZMin = zmin,
                ZMax = zmax,
                Tilt = (z) => { return Mathf.Lerp( 30f, 10, (z-zmin)/(zmax-zmin) ); }
            });
        }

        /// <summary>
        /// Access to global map representation.
        /// </summary>
        internal static FactoryModel.Models.Terrain Map { get { return MissionGlobals.Mgr.Map; } }

//======================================================================================================================

        /// <summary>
        /// Percentage of model height, plus 'half cube' height to match 'sea level'
        /// </summary>
        /// <param name="tile"></param>
        /// <returns></returns>
        static public Vector3 TilePosition( Tile tile ) {
            return new Vector3( tile.Loc.X-Map.Wide/2f, tile.Loc.Y-Map.Tall/2f, 0.5f - tile.Height * HEIGHT_STEP );
        }

        /// <summary>
        /// Same as tile position, minus half the height of a cube to be closer to camera
        /// </summary>
        /// <param name="tile"></param>
        /// <returns></returns>
        static public Vector3 SitePosition( Tile tile, Site site ) {
            var layout = SiteLayoutInfo.SiteLayoutMap[site.Type];
            var delta = SiteLayoutInfo.LayoutMap[layout].Center;
            return new Vector3( 
                delta.Item1 + tile.Loc.X-Map.Wide/2f, 
                delta.Item2 + tile.Loc.Y-Map.Tall/2f,  
                -tile.Height * HEIGHT_STEP );

        }
        static public string TileKey( Tile tile ) {
            return "Tile:"+tile.Loc.X+"/"+tile.Loc.Y;
        }

//======================================================================================================================

        internal void DrawMission() {

            MakeViewSettings();

            MaterialTemplate = TileTemplate.GetComponent<MeshRenderer>().materials[0];

            MakeSea();

            LayoutMissionObjects();
        }

        /// <summary>
        /// This is called AFTER the plan has been merged into the Map.
        /// The goal here is to update the TileBoss.Site and SiteGOs.
        /// If a Site was removed, the Plan should contain an EmptySite.
        /// </summary>
        /// <param name="plan"></param>
        internal void UpdateMission( List<Where> changedLocs ) {

            foreach ( var loc in changedLocs ) {

                var view = MissionGlobals.FindDisplayTile( loc );
                var viewSite = view.Site;
                var tile = MissionGlobals.FindTile( loc );
                var tileSite = tile.Site;

                // check for revised 'site' display
                if (viewSite!=tileSite) { ;

                    // destroy current site gameobject, remove from map
                    if (viewSite.IsOccupied()) {
                        var siteGO = MissionGlobals.PullSiteGO( viewSite );
                        Destroy( siteGO );
                    }

                    // draw revised tile site display, add to map
                    if ( tileSite.IsOccupied() ) { 
                        TryToAddSiteGO( tile );
                    }

                }

                // for now, assume tile 'view' has not changed

            }
        }

//======================================================================================================================

        /// <summary>
        /// Translate terrain map tiles to game objects.
        /// Used for initial map display.  UpdateMission() applies plan changes.
        /// </summary>
        internal void LayoutMissionObjects(){

            //var midx = Map.Wide / 2f;
            //var midy = Map.Tall / 2f;

            for (int ix=0;ix<Map.Wide;ix++) {
                for (int iy=0;iy<Map.Tall;iy++) {

                    // tile 'guide' from the model.
                    var guide = Map.Grid[ix,iy];

                    // create a view of the tile, with 'sea' being hidden.
                    MakeTileBoss( guide );

                    // does the tile contain a Site ?
                    TryToAddSiteGO( guide );
                }
            }
        }

        /// <summary>
        /// Build usable tile GameObject, with Site GameObject if needed.
        /// Note that 'sea' tiles are hidden so the underlying sea-plane shows through;
        /// </summary>
        /// <param name="guide"></param>
        /// <returns></returns>
        internal TileBoss MakeTileBoss( Tile guide ) {

            bool isLandTile = (guide.Type!=Sea);

            GameObject tileGO;
            if (isLandTile) {
                tileGO = Instantiate( TileTemplate, TileHolderTFM ); 
            }
            else {
                tileGO = new GameObject();
                tileGO.transform.parent = TileHolderTFM;
                tileGO.AddComponent<TileBoss>();
            }

            // link tile to gameobject via boss
            var boss = tileGO.GetComponent<TileBoss>();
            boss.Tile = guide;
            boss.Owner = tileGO;

            tileGO.name = TileKey(guide);
            tileGO.transform.localPosition = TilePosition(guide);

            // change material to match terrain type
            if (isLandTile) {
                var tileMTL = Instantiate( MaterialTemplate );
                tileGO.GetComponent<MeshRenderer>().materials[0] = tileMTL;
                SetMaterialColor( tileGO, TerrainTypeColorMap[guide.Type] );
            }

            return boss;
        }
        
        /// <summary>
        /// Build usable tile GameObject, with Site GameObject if needed.
        /// </summary>
        /// <param name="guide"></param>
        /// <returns></returns>
        //internal TileBoss MakeSeaTileBoss( Tile guide ) {

        //    var tileGO = new GameObject();
        //    tileGO.transform.parent = TileHolderTFM;

        //    // link tile to gameobject via boss
        //    var boss = tileGO.AddComponent<TileBoss>();
        //    boss.Tile = guide;
        //    boss.Owner = tileGO;

        //    tileGO.name = TileKey(guide);
        //    tileGO.transform.localPosition = TilePosition(guide); //new Vector3( ix-midx, iy-midy, height );

        //    return boss;
        //}

        internal void TryToAddSiteGO( Tile tile ) {

            var site = tile.Site;
            if (site.Type==None) return;
            if (MissionGlobals.IsSiteDisplayed(site)) return;

            var siteGO = Instantiate( MissionGlobals.SiteTypeGORegistry[site.Type], SiteHolderTFM );
            siteGO.transform.localPosition = SitePosition( tile, site );
            
            MissionGlobals.PushSiteGO( site, siteGO );
        }

        /// <summary>
        /// Use 'SeaTemplate' to make wide, flat surface that defines the 'ocean' under and surrounding the island.
        /// </summary>
        internal void MakeSea(){
            var work = Instantiate( SeaTemplate, transform );
            work.transform.localPosition = Vector3.zero;
            work.transform.localScale *= ( MapSize + 201 );     // NOTE: This QUAD is scale(-1) to flip the texture. 
            SetMaterialColor( work, SEA );
        }


        /// <summary>
        /// TODO: replace with a list of predefined materials with colors, and re-use those.
        /// </summary>
        /// <param name="tile"></param>
        /// <param name="color"></param>
        internal void SetMaterialColor( GameObject tile, Color color ) {
            tile.GetComponent<MeshRenderer>().material.SetColor( "_Color", color );
        }

    }

}
