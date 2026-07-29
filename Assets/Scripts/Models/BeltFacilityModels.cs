// Copyright (c) 2026 Frederick William Haslam born 1962 in the USA.
// Licensed under "The MIT License" https://opensource.org/license/mit/

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using static Scripts.Models.MissionGlobals;

using FactoryModel.Models.Constants;

using static FactoryModel.Models.Constants.BeltDisplayType;
using static FactoryModel.Models.Constants.SiteType;

namespace Scripts.Models { 

    /// <summary>
    /// Construct Detailed Belt Row using the Display Belt Row.
    /// That is 11 models used to create 55 models using rotation and shader reversal.
    /// </summary>
    public class BeltFacilityModels : MonoBehaviour {

        static internal Dictionary<BeltDisplayType,GameObject> BeltMap = new Dictionary<BeltDisplayType,GameObject>();

        // public values
        [Header("Wrapper and Materials")]
        public GameObject BeltDetailHolderGO;
        public Material ForwardMaterial;
        public Material ReversedMaterial;

        [Header("Display Belts")]
        public GameObject OneInOutThruGO;
        public GameObject OneInOutRightGO;

        public GameObject OneInTwoOutTeeGO;
        public GameObject OneInTwoOutLeftGO;
        public GameObject OneInTwoOutRightGO;

        public GameObject OneInThreeOutGO;
        public GameObject TwoInOutThruGO;
        public GameObject TwoInOutBendGO;

        public GameObject CrossoverGO;

        // internal values
        internal Transform BeltDetailHolderTFM;

        void Awake() {
//Console.WriteLine("ADDING BELT SITES <<<<<<<<<<<<<<<<<");
            Initialize();
        }

        /// <summary>
        /// Create a map of FacilityTypeEnum to renderable templates.
        /// </summary>
        internal void Initialize() {

            BeltDetailHolderTFM = BeltDetailHolderGO.transform;

            // Belt Display Type Map
            BeltMap[ OneInOutThru ] = OneInOutThruGO;
            BeltMap[ OneInOutRight ] = OneInOutRightGO;
            BeltMap[ OneInTwoOutTee ] = OneInTwoOutTeeGO;
            BeltMap[ OneInTwoOutRight ] = OneInTwoOutLeftGO;
            BeltMap[ OneInTwoOutLeft ] = OneInTwoOutRightGO;
            BeltMap[ OneInThreeOut ] = OneInThreeOutGO;
            BeltMap[ TwoInOutThru ] = TwoInOutThruGO;
            BeltMap[ TwoInOutBend ] = TwoInOutBendGO;
            BeltMap[ Crossover ] = CrossoverGO;

            // default for non-belt sites
            //var defaultInfo = new BeltSiteInfo(None,OneInOutThru,0,false);

            // Site Detail Map
            foreach ( var info in BeltSiteInfo.BeltDisplayMap.Values ) {

                var type = info.Key;

                // build display GO
                var index = SiteTypeGORegistry.Count;
                var workGO = Instantiate( BeltMap[info.Base], BeltDetailHolderTFM );
                SiteTypeGORegistry[ type ] = workGO;

                workGO.name = type.ToString();
                workGO.transform.localPosition = new Vector3( index, 0f, 0f );
                workGO.transform.localRotation = Quaternion.Euler( 0f, 0f, -90f * info.Spin );

                // reverse the child material if necessary
                var child = workGO.transform.GetChild(0);
                var render = child.GetComponent<MeshRenderer>();
                render.material = ( info.Reverse ? ReversedMaterial : ForwardMaterial );
            }

        }
    }

}