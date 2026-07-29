// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;

using FactoryModel.Builder;
using FactoryModel.Models;
using FactoryModel.Models.Constants;
using UnityEngine.Events;
using FactoryModel.Models.Sites;

namespace Scripts.Models {

    /// <summary>
    /// Shared static values related to running a mission.
    /// </summary>
    public class MissionGlobals : MonoBehaviour {

        // called when a new mission has been created and all globals are available
        static public UnityEvent missionStart = new UnityEvent();

        // called when the facilities on the map have been altered and need to be displayed.
        static public UnityEvent<List<Where>> missionChange = new UnityEvent<List<Where>>();

//======================================================================================================================
//          GameObject templates mapped by model SiteType, related to SiteTypeInfo and SiteLayoutInfo.
//======================================================================================================================

        // map of gameobjects used to represent facilities from the model.
        static internal Dictionary<SiteType,GameObject> SiteTypeGORegistry = new Dictionary<SiteType,GameObject>();

//======================================================================================================================
//          Tools and Logic for managing displayed GameObjects.
//======================================================================================================================

        // grid to record displayed tiles and sites, updated from model tiles and sites.
        public static Tile[,] TileGrid;
        public static Dictionary<Tile,GameObject> TileGOMap;
        public static Dictionary<Site,GameObject> SiteGOMap;

        // globally accessable game map.
        public static Mission Mission;
        public static BeltSiteManager Mgr;

        public static void BuildMission( int mapSize ) {

            var builder = new MissionBuilder();
            builder.Build( new MissionConfig() { Size = mapSize } );
            
            Mission = builder.Mission;
            Mgr = new BeltSiteManager() { Map = Mission.Terrain };

            // objects used for display, copy of tiles which are updated from model
            TileGrid = new Tile[ Mgr.Map.Wide, Mgr.Map.Tall ];
            TileGOMap = new Dictionary<Tile, GameObject>();
            SiteGOMap = new Dictionary<Site, GameObject>();

            // cleanup
            missionStart.Invoke();
        }

        public static Tile FindTile( Where loc ) {
            return Mgr.Map.Grid[loc.X,loc.Y];
        }

        public static Tile FindDisplayTile( Where loc ) {
            return TileGrid[loc.X,loc.Y];
        }

        public static GameObject FindTileGO( Where loc ) {
            return TileGOMap[ TileGrid[loc.X,loc.Y] ];
        }
        
        public static GameObject PullSiteGO( Site site ) {
            var found = SiteGOMap[site];
            if (found!=null) SiteGOMap.Remove(site);
            return found;
        }
       
        public static bool IsSiteDisplayed( Site site) {
            return SiteGOMap.ContainsKey(site);
        }

        public static void PushSiteGO( Site site, GameObject siteGO ) {
            SiteGOMap[site] = siteGO;
        }

        public static void RegisterTemplateForSiteType( SiteType type, GameObject go ) {
            SiteTypeGORegistry[type] = go;
        }

        public static GameObject GetTemplateForSiteType( SiteType type ) {
            return SiteTypeGORegistry[type];
        }

//======================================================================================================================
//          Logic for Screen Clicks to map into world Grid.
//======================================================================================================================

        // flat surface used to calculate click to map locations at 'sea level'
        internal static readonly Plane WORLD_PLANE = new Plane( Vector3.back, 0 );

        /// <summary>
        /// Transform a screen click ( mouse or touch ) into a grid tile location,
        /// or use the world plane to find a grid location.
        /// </summary>
        /// <param name="screenLoc"></param>
        /// <returns></returns>
        public static Where ScreenToMapLoc( Vector3 screenLoc ) {

Debug.Log("ScreenToWorldLoc Screen="+screenLoc );
            var world = Where.NOWHERE;

// TODO: make sure camera is properly located beffore performing this method
            // find tile collider, ask tile handler for location
            Ray ray = Camera.main.ScreenPointToRay(screenLoc);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit)) { 
                var found = hit.transform.gameObject;
                var boss = found.GetComponent<TileBoss>();
                if (boss!=null) {
                    world = boss.Tile.Loc;
                }
            }

            // otherwise use world plane to find location
            if (world==Where.NOWHERE) {
                float distance;
                if (WORLD_PLANE.Raycast(ray, out distance)) {
                    var loc = ray.GetPoint(distance);
                    world = new Where() {  
                        X = Mathf.FloorToInt( loc.x + Mgr.Map.Wide/2f ), 
                        Y = Mathf.FloorToInt( loc.y + Mgr.Map.Tall/2f  )
                    };
                }
            }

            // cleanup for failure to connect
Debug.Log("ScreenToWorldLoc World="+world.ToDisplay() );
            return world;

        }

    }
}
