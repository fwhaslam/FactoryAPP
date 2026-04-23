// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using FactoryModel.Builder;
using FactoryModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Scripts.Models {

    /// <summary>
    /// Shared static values related to running a mission.
    /// </summary>
    public class MissionGlobals {

        // flat surface used to calculate click to map locations.
        internal static readonly Plane WORLD_PLANE = new Plane( Vector3.back, 0 );

        // globally accessable game map.
        public static TerrainManager Mgr;

        public static void BuildMission( int mapSize ) {

            var builder = new TerrainBuilder() { Size = mapSize };
            builder.Build();
            
            Mgr = new TerrainManager() { Map = builder.Map };
        }


        public static Where ScreenToMapLoc( Vector3 screenLoc ) {

    //Debug.Log("ScreenToWorldLoc Screen="+screenLoc );
            var world = Where.NOWHERE;

            Ray ray = Camera.main.ScreenPointToRay(screenLoc);
            float distance;

            if (WORLD_PLANE.Raycast(ray, out distance)) {
                var loc = ray.GetPoint(distance);
                world = new Where() {  
                    X = Mathf.FloorToInt( loc.x + Mgr.Map.Wide/2f ), 
                    Y = Mathf.FloorToInt( loc.y + Mgr.Map.Tall/2f  )
                };
            }
    //Debug.Log("ScreenToWorldLoc World="+world.ToDisplay() );
            return world;

        }

    }
}
