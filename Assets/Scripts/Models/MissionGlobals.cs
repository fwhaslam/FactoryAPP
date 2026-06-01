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

namespace Scripts.Models {

    /// <summary>
    /// Shared static values related to running a mission.
    /// </summary>
    public class MissionGlobals {

        // called when a new mission has been created and all globals are available
        static public UnityEvent missionStart = new UnityEvent();

        // called when the facilities on the map have been altered and need to be displayed.
        static public UnityEvent<List<Where>> missionChange = new UnityEvent<List<Where>>();


//======================================================================================================================
//          Tools and Logic for managing displayed GameObjects.
//======================================================================================================================

        // grid to access tiles gameobjects and site gameobjects
        public static TileBoss[,] TileBossGrid;

        // globally accessable game map.
        public static Mission Mission;
        public static BeltSiteManager Mgr;

        public static void BuildMission( int mapSize ) {

            var builder = new MissionBuilder();
            builder.Build( new MissionConfig() { Size = mapSize } );
            
            Mission = builder.Mission;
            Mgr = new BeltSiteManager() { Map = Mission.Terrain };

            TileBossGrid = new TileBoss[ Mgr.Map.Wide, Mgr.Map.Tall ];

            // cleanup
            missionStart.Invoke();
        }

        public static void StashBoss( TileBoss boss ) {
            var loc = boss.Tile.Loc;
            TileBossGrid[loc.X,loc.Y] = boss;
        }

        public static TileBoss FindBoss( Where loc ) {
            return TileBossGrid[ loc.X, loc.Y ];
        }

//======================================================================================================================
//          GameObject templates mapped by model FacilityType.
//======================================================================================================================

        // map of gameobjects used to represent facilities from the model.
        static internal Dictionary<SiteType,GameObject> SiteGOMap = new Dictionary<SiteType,GameObject>();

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
