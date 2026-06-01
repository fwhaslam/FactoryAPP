// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using FactoryModel.Models;
using FactoryModel.Models.Constants;

namespace Scripts.Models {

    /// <summary>
    /// Attached to Tile GameObject, also tracks the Facility GameObject.
    /// Grid access is stored in MissionGlobals.  
    /// Logic here is use to update the display by changing gameobjects.
    /// </summary>
    public class TileBoss : MonoBehaviour {

        public Tile Tile { get; set; }

        public GameObject Owner { get; set; }

        public GameObject Site { get; set; } = null;


        public bool HasFacility() {
            return (Tile.Site.Type!=SiteType.None);
        }

    }

}